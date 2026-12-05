
using UnityEngine;

public class InputTest : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("MOUSE BERHASIL TERDETEKSI!");
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("KEYBOARD BERHASIL TERDETEKSI!");
        }
    }
}
