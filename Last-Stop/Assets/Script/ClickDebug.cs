using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Skrip diagnosa sementara (v3). Timpa file ClickDebug.cs yang lama.
public class ClickDebug : MonoBehaviour
{
    float nextBeat;
    Vector2 lastPos = new Vector2(-1, -1);
    bool moved;

    void Start()
    {
        Debug.Log($"[ClickDebug v3] Mouse: {Mouse.current != null} | Touchscreen: {Touchscreen.current != null}");
        foreach (var d in InputSystem.devices)
            Debug.Log($"[ClickDebug v3] DEVICE: {d.displayName} ({d.layout}) enabled={d.enabled}");
    }

    void Update()
    {
        var m = Mouse.current;
        if (m != null)
        {
            Vector2 p = m.position.ReadValue();
            if (p != lastPos) { moved = true; lastPos = p; }
            if (m.leftButton.wasPressedThisFrame) Report("MOUSE", p);
        }

        var t = Touchscreen.current;
        if (t != null && t.primaryTouch.press.wasPressedThisFrame)
            Report("TOUCH", t.primaryTouch.position.ReadValue());

        if (Time.unscaledTime >= nextBeat)
        {
            nextBeat = Time.unscaledTime + 1f;

            // Kalau mouse mati, coba nyalakan paksa lalu catat.
            if (m != null && !m.enabled)
            {
                InputSystem.EnableDevice(m);
                Debug.Log($"[ClickDebug v3] Mouse MATI -> dicoba dinyalakan. enabled sekarang={m.enabled}");
            }

            Debug.Log($"[ClickDebug v3] fokus={Application.isFocused} | mouse.enabled={(m != null && m.enabled)} | " +
                      $"mouse bergerak={moved} | pos={lastPos}");
            moved = false;
        }
    }

    void Report(string source, Vector2 pos)
    {
        if (EventSystem.current == null) { Debug.LogError("[ClickDebug v3] EventSystem.current = NULL"); return; }
        var data = new PointerEventData(EventSystem.current) { position = pos };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, hits);
        string names = hits.Count == 0 ? "TIDAK ADA" : "";
        foreach (var h in hits) names += h.gameObject.name + " > ";
        Debug.Log($"[ClickDebug v3] {source} klik di {pos} | kena: {names}");
    }
}
