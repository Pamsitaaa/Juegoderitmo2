using System.Collections.Generic;
using UnityEngine;

public class LaneController : MonoBehaviour
{
    [Header("Efectos de Acierto")]
    public GameObject hitParticlesPrefab;

    [Header("Configuración de Carril")]
    public int laneIndex;
    public KeyCode pcKey;

    [Header("Margen de Hold")]
    [Tooltip("Margen extra en segundos por delay al soltar cerca del final")]
    public float releaseGraceTime = 0.06f;

    private readonly List<GameObject> notesInZone = new List<GameObject>();
    private HoldNote currentHeldNote;
    private Vector3 originalScale;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    void Start()
    {
        originalScale = transform.localScale;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        notesInZone.RemoveAll(item => item == null || !item.activeInHierarchy);

        if (collision.CompareTag("Note") || collision.gameObject.name.Contains("arrows") || collision.gameObject.name.Contains("Square"))
        {
            if (!notesInZone.Contains(collision.gameObject))
            {
                notesInZone.Add(collision.gameObject);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (notesInZone.Contains(collision.gameObject))
        {
            notesInZone.Remove(collision.gameObject);
        }
    }

    void Update()
    {
        if (WasLaneKeyPressed())
        {
            PressLane();
        }

        HandleActiveHold();
    }

    public bool WasLaneKeyPressed()
    {
        return NoteSpawner.IsKeyPressedThisFrame(pcKey);
    }

    public bool IsLaneKeyHeld()
    {
        return NoteSpawner.IsKeyHeld(pcKey);
    }

    public bool WasLaneKeyReleased()
    {
        return NoteSpawner.IsKeyReleasedThisFrame(pcKey);
    }

    void PressLane()
    {
        transform.localScale = originalScale * 1.15f;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.white;
        }

        notesInZone.RemoveAll(item => item == null || !item.activeInHierarchy);

        if (notesInZone.Count > 0)
        {
            GameObject noteToHit = notesInZone[0];
            HoldNote hold = noteToHit.GetComponent<HoldNote>();

            // Nota larga activa
            if (hold != null && hold.duration > 0.05f)
            {
                notesInZone.RemoveAt(0);

                float distance = Vector3.Distance(noteToHit.transform.position, transform.position);
                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.EvaluateHit(distance);
                }

                SpawnHitParticles();

                currentHeldNote = hold;
                currentHeldNote.isHolding = true;
                currentHeldNote.startedHit = true;
                currentHeldNote.elapsedHold = 0f;

                Debug.Log($"[HOLD START] Carril {laneIndex} | Duración total: {hold.duration:F2}s | Umbral: {hold.completionThreshold:F2}");
                return;
            }

            // Nota normal
            notesInZone.RemoveAt(0);

            float normalDistance = Vector3.Distance(noteToHit.transform.position, transform.position);
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.EvaluateHit(normalDistance);
            }

            SpawnHitParticles();
            noteToHit.SetActive(false);
        }
    }

    void HandleActiveHold()
    {
        if (currentHeldNote == null) return;

        if (!currentHeldNote.gameObject.activeInHierarchy)
        {
            Debug.Log($"[HOLD CANCEL] Carril {laneIndex} | El objeto de la nota se desactivó antes de terminar.");
            currentHeldNote = null;
            return;
        }

        if (IsLaneKeyHeld())
        {
            currentHeldNote.elapsedHold += Time.deltaTime;
            transform.localScale = originalScale * 1.08f;

            if (currentHeldNote.elapsedHold >= currentHeldNote.duration)
            {
                Debug.Log($"[HOLD COMPLETE] Carril {laneIndex} | Sostenido: {currentHeldNote.elapsedHold:F2}s / {currentHeldNote.duration:F2}s");
                CompleteHoldNote(currentHeldNote);
            }
        }
        else
        {
            float requiredTime = currentHeldNote.duration * currentHeldNote.completionThreshold;
            float effectiveHeldTime = currentHeldNote.elapsedHold + releaseGraceTime;

            if (effectiveHeldTime >= requiredTime)
            {
                Debug.Log($"[HOLD RELEASE OK] Carril {laneIndex} | Sostenido: {currentHeldNote.elapsedHold:F2}s (+{releaseGraceTime:F2}s gracia) >= Requerido: {requiredTime:F2}s");
                CompleteHoldNote(currentHeldNote);
            }
            else
            {
                Debug.LogWarning($"[HOLD MISS] Carril {laneIndex} | Soltaste en {currentHeldNote.elapsedHold:F2}s y necesitaba {requiredTime:F2}s (Duración: {currentHeldNote.duration:F2}s)");

                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.RegisterMiss();
                }

                GameObject obj = currentHeldNote.gameObject;
                currentHeldNote.ResetHoldState();
                currentHeldNote = null;
                obj.SetActive(false);
            }
        }
    }

    void CompleteHoldNote(HoldNote hold)
    {
        SpawnHitParticles();

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.EvaluateHit(0f);
        }

        GameObject obj = hold.gameObject;
        hold.ResetHoldState();
        currentHeldNote = null;
        obj.SetActive(false);
    }

    void SpawnHitParticles()
    {
        if (hitParticlesPrefab != null)
        {
            GameObject particles = Instantiate(hitParticlesPrefab, transform.position, Quaternion.identity);
            Destroy(particles, 0.2f);
        }
    }

    void LateUpdate()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * 10f);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.Lerp(spriteRenderer.color, originalColor, Time.deltaTime * 10f);
        }
    }
}