using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class LaneController : MonoBehaviour
{
    [Header("Efectos de Acierto")]
    public GameObject hitParticlesPrefab;

    [Header("Configuración de Carril")]
    public int laneIndex = 0;
    public KeyCode pcKey = KeyCode.A;

    [Header("Margen de Hold")]
    public float releaseGraceTime = 0.06f;

    [Header("Efecto Neón al Presionar")]
    public SpriteRenderer targetSpriteRenderer;
    [Tooltip("Sprite opcional cuando se presiona la tecla (si se deja vacío, usa el sprite actual).")]
    public Sprite neonPressedSprite;
    [Tooltip("Color HDR/neón al presionar (subir valores > 1 funciona de maravilla con URP 2D Bloom).")]
    public Color neonColor = new Color(1.9f, 1.9f, 2.4f, 1f);
    public float pressedScaleMultiplier = 1.12f;

    private Sprite normalSprite;
    private Color normalColor;
    private Vector3 normalScale;
    private bool isPressed = false;

    private readonly List<Note> notesInZone = new List<Note>();
    private HoldNote activeHoldNote = null;
    private float holdReleaseTimer = 0f;

    void Awake()
    {
        if (targetSpriteRenderer == null)
        {
            targetSpriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (targetSpriteRenderer != null)
        {
            normalSprite = targetSpriteRenderer.sprite;
            normalColor = targetSpriteRenderer.color;
        }

        normalScale = transform.localScale;
    }

    void Update()
    {
        if (WasLaneKeyPressed())
        {
            SetNeonState(true);
            PressLane();
        }

        if (IsLaneKeyHeld())
        {
            HandleActiveHold();
        }
        else if (WasLaneKeyReleased())
        {
            SetNeonState(false);
            ReleaseHold();
        }
    }

    void SetNeonState(bool active)
    {
        isPressed = active;

        if (targetSpriteRenderer != null)
        {
            if (active)
            {
                if (neonPressedSprite != null)
                {
                    targetSpriteRenderer.sprite = neonPressedSprite;
                }
                targetSpriteRenderer.color = neonColor;
            }
            else
            {
                if (normalSprite != null)
                {
                    targetSpriteRenderer.sprite = normalSprite;
                }
                targetSpriteRenderer.color = normalColor;
            }
        }

        transform.localScale = active ? normalScale * pressedScaleMultiplier : normalScale;
    }

    void PressLane()
    {
        // Limpia referencias nulas o inactivas antes de buscar nota
        for (int i = notesInZone.Count - 1; i >= 0; i--)
        {
            if (notesInZone[i] == null || !notesInZone[i].gameObject.activeInHierarchy)
            {
                notesInZone.RemoveAt(i);
            }
        }

        if (notesInZone.Count == 0) return;

        Note noteToHit = notesInZone[0];
        notesInZone.RemoveAt(0);

        SpawnHitParticles();

        HoldNote hold = noteToHit.GetComponent<HoldNote>();
        if (hold != null && hold.duration > 0.01f)
        {
            activeHoldNote = hold;
            activeHoldNote.isHolding = true;
            activeHoldNote.startedHit = true;
            activeHoldNote.elapsedHold = 0f;
            holdReleaseTimer = 0f;
            activeHoldNote.UpdateTailVisual();
            Debug.Log($"[HOLD START] Carril {laneIndex} | Duración total: {hold.duration:F2}s | Umbral: {hold.completionThreshold:F2}");
            return;
        }

        // Nota normal golpeada // <-- AJUSTA A TU LÓGICA DE SCORE SI LO NECESITAS
        noteToHit.gameObject.SetActive(false);
    }

    void HandleActiveHold()
    {
        if (activeHoldNote == null || !activeHoldNote.gameObject.activeInHierarchy)
        {
            activeHoldNote = null;
            return;
        }

        if (IsLaneKeyHeld())
        {
            activeHoldNote.isHolding = true;
            holdReleaseTimer = 0f;
            activeHoldNote.elapsedHold += Time.deltaTime;
            activeHoldNote.UpdateTailVisual();

            if (activeHoldNote.elapsedHold >= activeHoldNote.duration)
            {
                CompleteHoldNote(activeHoldNote);
                activeHoldNote = null;
            }
        }
        else if (activeHoldNote.isHolding)
        {
            holdReleaseTimer += Time.deltaTime;
            if (holdReleaseTimer > releaseGraceTime)
            {
                float requiredTime = activeHoldNote.duration * activeHoldNote.completionThreshold;
                if (activeHoldNote.elapsedHold + releaseGraceTime >= requiredTime)
                {
                    CompleteHoldNote(activeHoldNote);
                }
                else
                {
                    Debug.LogWarning($"[HOLD MISS] Carril {laneIndex} | Soltaste en {activeHoldNote.elapsedHold:F2}s y necesitaba {requiredTime:F2}s (Duración: {activeHoldNote.duration:F2}s)");
                    activeHoldNote.gameObject.SetActive(false);
                }

                activeHoldNote = null;
                holdReleaseTimer = 0f;
            }
        }
    }

    void ReleaseHold()
    {
        if (activeHoldNote == null) return;

        float requiredTime = activeHoldNote.duration * activeHoldNote.completionThreshold;
        float heldWithGrace = activeHoldNote.elapsedHold + releaseGraceTime;

        if (heldWithGrace >= requiredTime)
        {
            Debug.Log($"[HOLD RELEASE OK] Carril {laneIndex} | Sostenido: {activeHoldNote.elapsedHold:F2}s (+{releaseGraceTime:F2}s gracia) >= Requerido: {requiredTime:F2}s");
            CompleteHoldNote(activeHoldNote);
        }
        else
        {
            Debug.LogWarning($"[HOLD MISS] Carril {laneIndex} | Soltaste en {activeHoldNote.elapsedHold:F2}s y necesitaba {requiredTime:F2}s (Duración: {activeHoldNote.duration:F2}s)");
            activeHoldNote.gameObject.SetActive(false);
        }

        activeHoldNote = null;
        holdReleaseTimer = 0f;
    }

    void CompleteHoldNote(HoldNote hold)
    {
        if (hold == null) return;
        hold.isHolding = false;
        hold.gameObject.SetActive(false);
    }

    void SpawnHitParticles()
    {
        if (hitParticlesPrefab != null)
        {
            Instantiate(hitParticlesPrefab, transform.position, Quaternion.identity);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Note note = other.GetComponent<Note>();
        if (note != null && !notesInZone.Contains(note))
        {
            notesInZone.Add(note);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Note note = other.GetComponent<Note>();
        if (note != null)
        {
            notesInZone.Remove(note);
        }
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
}