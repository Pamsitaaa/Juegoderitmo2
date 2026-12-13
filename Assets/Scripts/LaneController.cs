using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class LaneController : MonoBehaviour
{
    [Header("Efectos de Acierto")]
    public GameObject hitParticlesPrefab;

    [Header("Configuración de Carril")]
    public int laneIndex = 0;
    public KeyCode pcKey = KeyCode.A;

    [Header("Margen de Hold")]
    public float releaseGraceTime = 0.08f;

    [Header("Puntuación / Ghost Tap")]
    public bool penalizeGhostTap = false;

    [Header("Efecto Neón Ligero (Color + Escala)")]
    public SpriteRenderer targetSpriteRenderer;
    public float hitFlashDuration = 0.09f;
    public Color neonColor = Color.white;
    public float pressedScaleMultiplier = 1.12f;

    private Color normalColor;
    private Vector3 normalScale;
    private float neonFlashTimer = 0f;
    private bool isNeonActive = false;

    private readonly List<Note> notesInZone = new List<Note>();
    private HoldNote activeHoldNote = null;
    private float holdReleaseTimer = 0f;

    void Awake()
    {
        if (targetSpriteRenderer == null)
        {
            targetSpriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
        }

        if (targetSpriteRenderer != null)
        {
            normalColor = targetSpriteRenderer.color;
        }

        normalScale = transform.localScale;
    }

    void Update()
    {
        if (WasLaneKeyPressed())
        {
            ClearSelectedUiObject();
            PressLane();
        }

        if (IsLaneKeyHeld())
        {
            HandleActiveHold();
        }
        else if (WasLaneKeyReleased())
        {
            ReleaseHold();
        }

        UpdateNeonVisuals();
    }

    void ClearSelectedUiObject()
    {
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    void UpdateNeonVisuals()
    {
        bool holdingNote = activeHoldNote != null &&
                           activeHoldNote.isHolding &&
                           activeHoldNote.gameObject.activeInHierarchy;

        if (!holdingNote && neonFlashTimer > 0f)
        {
            neonFlashTimer -= Time.deltaTime;
        }

        bool shouldBeNeon = holdingNote || neonFlashTimer > 0f;

        if (shouldBeNeon == isNeonActive) return;

        isNeonActive = shouldBeNeon;

        if (targetSpriteRenderer != null)
        {
            targetSpriteRenderer.color = isNeonActive ? neonColor : normalColor;
        }

        transform.localScale = isNeonActive
            ? normalScale * pressedScaleMultiplier
            : normalScale;
    }

    void PressLane()
    {
        for (int i = notesInZone.Count - 1; i >= 0; i--)
        {
            if (notesInZone[i] == null || !notesInZone[i].gameObject.activeInHierarchy)
            {
                notesInZone.RemoveAt(i);
            }
        }

        if (notesInZone.Count == 0)
        {
            if (penalizeGhostTap && ScoreManager.Instance != null)
            {
                ScoreManager.Instance.RegisterGhostMiss();
            }
            return;
        }

        Note noteToHit = notesInZone[0];
        notesInZone.RemoveAt(0);

        float distanceToTarget = Vector2.Distance(
            noteToHit.transform.position,
            transform.position
        );

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.EvaluateHit(distanceToTarget);
        }

        SpawnHitParticles();

        HoldNote hold = noteToHit.GetComponent<HoldNote>();

        if (hold != null && hold.duration > 0.01f)
        {
            Vector3 pos = noteToHit.transform.position;
            pos.y = transform.position.y;
            noteToHit.transform.position = pos;

            activeHoldNote = hold;
            activeHoldNote.isHolding = true;
            activeHoldNote.startedHit = true;
            activeHoldNote.elapsedHold = 0f;

            holdReleaseTimer = 0f;
            activeHoldNote.UpdateTailVisual();

            neonFlashTimer = hitFlashDuration;
            UpdateNeonVisuals();
            return;
        }

        neonFlashTimer = hitFlashDuration;
        UpdateNeonVisuals();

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
                    FailHoldNote(activeHoldNote);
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
            CompleteHoldNote(activeHoldNote);
        }
        else
        {
            FailHoldNote(activeHoldNote);
        }

        activeHoldNote = null;
        holdReleaseTimer = 0f;
    }

    void CompleteHoldNote(HoldNote hold)
    {
        if (hold == null) return;

        hold.isHolding = false;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.EvaluateHit(0f);
        }

        hold.ResetHoldState();
        hold.gameObject.SetActive(false);
    }

    void FailHoldNote(HoldNote hold)
    {
        if (hold == null) return;

        hold.isHolding = false;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.RegisterMiss();
        }

        hold.ResetHoldState();
        hold.gameObject.SetActive(false);
    }

    void SpawnHitParticles()
    {
        if (hitParticlesPrefab != null)
        {
            Instantiate(
                hitParticlesPrefab,
                transform.position,
                Quaternion.identity
            );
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