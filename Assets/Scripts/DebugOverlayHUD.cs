using UnityEngine;

public class DebugOverlayHUD : MonoBehaviour
{
    public static DebugOverlayHUD Instance { get; private set; }

    [Header("Visibilidad")]
    public bool showOverlay = true;
    public KeyCode toggleKey = KeyCode.F3;

    private float deltaTimeAccum = 0f;
    private int frameCountAccum = 0;
    private float currentFps = 0f;
    private GUIStyle labelStyle;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            showOverlay = !showOverlay;
        }

        deltaTimeAccum += Time.unscaledDeltaTime;
        frameCountAccum++;

        if (deltaTimeAccum >= 0.25f)
        {
            currentFps = frameCountAccum / deltaTimeAccum;
            deltaTimeAccum = 0f;
            frameCountAccum = 0;
        }
    }

    void OnGUI()
    {
        if (!showOverlay) return;

        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };
        }

        GUI.color = Color.black;
        GUI.Label(new Rect(14, 14, 220, 40), $"FPS: {currentFps:0}", labelStyle);

        GUI.color = currentFps < 45f ? Color.red : Color.green;
        GUI.Label(new Rect(12, 12, 220, 40), $"FPS: {currentFps:0}", labelStyle);
        GUI.color = Color.white;
    }
}