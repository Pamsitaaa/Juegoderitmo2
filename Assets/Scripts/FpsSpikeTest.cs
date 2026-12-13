using UnityEngine;

public class FpsSpikeTest : MonoBehaviour
{
    [Header("Objetos a probar en vivo")]
    public GameObject videoObject;
    public GameObject notesParentOrPooler;
    public GameObject uiCanvasObject;

    [Header("Umbral de alerta")]
    [Tooltip("Si un frame tarda más de este tiempo en ms (ej. 33ms = <30 FPS), avisa en consola.")]
    public float spikeThresholdMs = 33f;

    [Header("Teclas rápidas de prueba")]
    public KeyCode toggleVideoKey = KeyCode.F1;
    public KeyCode toggleNotesKey = KeyCode.F2;
    public KeyCode toggleUiKey = KeyCode.F4;

    void Update()
    {
        if (Input.GetKeyDown(toggleVideoKey) && videoObject != null)
        {
            videoObject.SetActive(!videoObject.activeSelf);
            Debug.Log($"[TEST] Video activo: {videoObject.activeSelf}");
        }

        if (Input.GetKeyDown(toggleNotesKey) && notesParentOrPooler != null)
        {
            notesParentOrPooler.SetActive(!notesParentOrPooler.activeSelf);
            Debug.Log($"[TEST] Notas/Pooler activo: {notesParentOrPooler.activeSelf}");
        }

        if (Input.GetKeyDown(toggleUiKey) && uiCanvasObject != null)
        {
            uiCanvasObject.SetActive(!uiCanvasObject.activeSelf);
            Debug.Log($"[TEST] UI Canvas activo: {uiCanvasObject.activeSelf}");
        }

        float frameMs = Time.unscaledDeltaTime * 1000f;
        if (frameMs >= spikeThresholdMs)
        {
            float approxFps = frameMs > 0f ? 1000f / frameMs : 0f;
            Debug.LogWarning($"[SPIKE] Frame: {frameMs:F1} ms (~{approxFps:0} FPS) | Time.time: {Time.time:F2}s");
        }
    }
}