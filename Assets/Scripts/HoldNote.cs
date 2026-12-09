using UnityEngine;

public class HoldNote : MonoBehaviour
{
    [Header("Visual de Cola")]
    public Transform tailTransform;
    [Tooltip("Eje local en el que se estira la cola: (0, 1, 0) para estirar hacia arriba mientras baja en -Y.")]
    public Vector3 tailScaleAxis = new Vector3(0f, 1f, 0f);

    [Header("Reglas de Hold")]
    [Tooltip("Porcentaje mínimo de duración que debe sostenerse para contar como completada.")]
    [Range(0.1f, 1f)]
    public float completionThreshold = 0.85f;

    [HideInInspector] public float duration = 0f;
    [HideInInspector] public float elapsedHold = 0f;
    [HideInInspector] public bool isHolding = false;
    [HideInInspector] public bool startedHit = false;

    private Vector3 initialTailScale;
    private Note noteMovement;

    void Awake()
    {
        noteMovement = GetComponent<Note>();
        if (tailTransform != null)
        {
            initialTailScale = tailTransform.localScale;
        }
    }

    public float GetEffectiveSpeed()
    {
        if (noteMovement == null) noteMovement = GetComponent<Note>();
        float baseSpeed = noteMovement != null ? noteMovement.speed : 5f;
        return gameObject.name.Contains("arrows_4") ? baseSpeed * 2f : baseSpeed;
    }

    public void SetupHold(float holdDuration)
    {
        duration = Mathf.Max(0f, holdDuration);
        elapsedHold = 0f;
        isHolding = false;
        startedHit = false;

        if (tailTransform != null)
        {
            float length = duration * GetEffectiveSpeed();
            tailTransform.localScale = initialTailScale + (tailScaleAxis * length);
            tailTransform.gameObject.SetActive(duration > 0.01f);
        }
    }

    public void UpdateTailVisual()
    {
        if (tailTransform == null || duration <= 0.0001f) return;

        float remainingRatio = Mathf.Clamp01(1f - (elapsedHold / duration));
        float currentLength = (duration * GetEffectiveSpeed()) * remainingRatio;

        tailTransform.localScale = initialTailScale + (tailScaleAxis * currentLength);
        tailTransform.gameObject.SetActive(remainingRatio > 0.001f);
    }

    public void ResetHoldState()
    {
        duration = 0f;
        elapsedHold = 0f;
        isHolding = false;
        startedHit = false;

        if (tailTransform != null)
        {
            tailTransform.localScale = initialTailScale;
            tailTransform.gameObject.SetActive(true);
        }
    }
}