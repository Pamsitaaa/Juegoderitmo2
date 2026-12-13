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
    public float completionThreshold = 0.65f;

    [HideInInspector] public float duration = 0f;
    [HideInInspector] public float elapsedHold = 0f;
    [HideInInspector] public bool isHolding = false;
    [HideInInspector] public bool startedHit = false;

    private Vector3 initialTailScale;
    private Vector3 initialTailLocalPos;
    private float initialTailLength = 1f;
    private Note noteMovement;

    void Awake()
    {
        noteMovement = GetComponent<Note>();
        if (tailTransform != null)
        {
            initialTailScale = tailTransform.localScale;
            initialTailLocalPos = tailTransform.localPosition;

            float axisLen = tailScaleAxis.magnitude;
            if (axisLen > 0.0001f)
            {
                Vector3 normAxis = tailScaleAxis / axisLen;
                float currentAlongAxis = Mathf.Abs(Vector3.Dot(initialTailScale, normAxis));
                initialTailLength = currentAlongAxis > 0.0001f ? currentAlongAxis : 1f;
            }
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
            float targetLength = Mathf.Max(0.01f, duration * GetEffectiveSpeed());
            initialTailLength = targetLength;
            tailTransform.localPosition = initialTailLocalPos;
            ApplyTailScale(1f);
            tailTransform.gameObject.SetActive(duration > 0.01f);
        }
    }

    public void UpdateTailVisual()
    {
        if (tailTransform == null || duration <= 0.0001f) return;

        float remainingRatio = Mathf.Clamp01(1f - (elapsedHold / duration));
        tailTransform.localPosition = initialTailLocalPos;
        ApplyTailScale(remainingRatio);
        tailTransform.gameObject.SetActive(remainingRatio > 0.001f);
    }

    private void ApplyTailScale(float ratio)
    {
        if (tailTransform == null) return;

        Vector3 scale = initialTailScale;
        float newLength = initialTailLength * ratio;

        if (Mathf.Abs(tailScaleAxis.x) > 0.0001f)
            scale.x = newLength * Mathf.Sign(tailScaleAxis.x);

        if (Mathf.Abs(tailScaleAxis.y) > 0.0001f)
            scale.y = newLength * Mathf.Sign(tailScaleAxis.y);

        if (Mathf.Abs(tailScaleAxis.z) > 0.0001f)
            scale.z = newLength * Mathf.Sign(tailScaleAxis.z);

        tailTransform.localScale = scale;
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
            tailTransform.localPosition = initialTailLocalPos;
            tailTransform.gameObject.SetActive(true);
        }
    }
}