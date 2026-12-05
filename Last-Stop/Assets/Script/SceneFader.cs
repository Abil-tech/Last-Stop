using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneFader : MonoBehaviour
{
    [Header("Fade Settings")]
    public Image fadeImage;
    public float fadeSpeed = 1f;

    [Header("Dopamine & Damage (UI/Audio)")]
    public Text feedbackText;          // Drag your Canvas UI Text component here
    public AudioSource audioSource;    // Drag your AudioSource component here
    public AudioClip correctSound;     // SFX for making the right choice
    public AudioClip wrongSound;       // SFX for getting completely jiped
    public float resultDisplayTime = 1.5f; // How many seconds to wait in pitch black

    [Header("Ending (setelah lolos semua lantai)")]
    public string endingSceneName = "MainMenu"; // nama scene tujuan setelah ending
    public float endingFadeSpeed = 0.5f;        // makin kecil = fade putih makin lambat
    public float endingHoldTime = 2f;           // lama layar putih ditahan (detik)
    public AudioClip endingSound;               // opsional, boleh dikosongkan

    private bool isFading = false;

    void Start()
    {
        // Clear out any old text when a fresh loop boots up
        if (feedbackText != null) feedbackText.text = "";
        StartCoroutine(FadeIn());
    }

    public void FadeToNextScene()
    {
        if (isFading) return;

        StartCoroutine(FadeOut());
    }

    IEnumerator FadeIn()
    {
        float t = 1f;
        while (t > 0f)
        {
            t -= Time.deltaTime * fadeSpeed;
            if (fadeImage != null)
                fadeImage.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t));
            yield return null;
        }
    }

    // Fade layar ke warna tertentu (hitam / putih)
    IEnumerator FadeTo(Color color, float speed)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * speed;
            if (fadeImage != null)
                fadeImage.color = new Color(color.r, color.g, color.b, Mathf.Clamp01(t));
            yield return null;
        }
    }

    IEnumerator FadeOut()
    {
        isFading = true;

        AnomalyManager manager = Object.FindAnyObjectByType<AnomalyManager>();
        if (manager == null)
        {
            Debug.LogError("[System Error] SceneFader couldn't find the AnomalyManager in this scene layout!");
            yield return FadeTo(Color.black, fadeSpeed);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        // Cek dulu benar/salah SEBELUM fade, supaya kita tahu warna fade-nya
        bool choseRight = DoorInteraction.lastChoseRightDoor;
        bool anomalyPresent = AnomalyManager.isAnomalyActive;
        bool isCorrect = (choseRight && !anomalyPresent) || (!choseRight && anomalyPresent);

        // Pilihan benar yang terakhir -> ending layar putih
        bool willEscape = isCorrect && AnomalyManager.currentFloor + 1 >= manager.escapeFloorTarget;

        if (willEscape)
        {
            Debug.Log("[Ending] Player escaped! White fade -> " + endingSceneName);

            yield return FadeTo(Color.white, endingFadeSpeed);

            manager.AdvanceFloor(); // menyimpan HasEscaped & reset lantai ke 0

            if (audioSource != null && endingSound != null)
                audioSource.PlayOneShot(endingSound);

            yield return new WaitForSeconds(endingHoldTime);

            SceneManager.LoadScene(endingSceneName);
            yield break;
        }

        // --- Alur biasa: fade hitam, benar/salah ---
        yield return FadeTo(Color.black, fadeSpeed);

        string dynamicMessage;
        AudioClip clipToPlay;

        if (isCorrect)
        {
            Debug.Log("[System] Choice Validated: Correct path taken!");
            manager.AdvanceFloor();
            dynamicMessage = $"FLOOR {AnomalyManager.currentFloor}";
            clipToPlay = correctSound;
        }
        else
        {
            Debug.Log("[System] Choice Validated: WRONG path taken!");
            manager.ResetToBeginning();
            dynamicMessage = "FLOOR 0";
            clipToPlay = wrongSound;
        }

        if (feedbackText != null) feedbackText.text = dynamicMessage;

        if (audioSource == null) Debug.LogWarning("[SceneFader] Audio Source KOSONG, isi di Inspector!");
        else if (clipToPlay == null) Debug.LogWarning("[SceneFader] Clip benar/salah KOSONG, isi di Inspector!");
        else audioSource.PlayOneShot(clipToPlay);

        // Pause sebentar supaya suara selesai dan teks terbaca
        yield return new WaitForSeconds(resultDisplayTime);

        // Re-roll the corridor assets right before the new scene opens
        manager.GenerateLevelState();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
