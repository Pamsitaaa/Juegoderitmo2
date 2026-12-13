using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

[Serializable]
public class NoteTiming
{
    public float timeInSeconds;
    public int laneIndex;
    public float duration;

    public NoteTiming(float time, int lane, float holdDuration = 0f)
    {
        timeInSeconds = time;
        laneIndex = lane;
        duration = holdDuration;
    }
}

public class NoteSpawner : MonoBehaviour
{
    [Header("Calibración de Ritmo (Estilo FNF)")]
    [Tooltip("Segundos que tarda una nota en viajar desde el spawn hasta el receptor.")]
    public float approachTime = 1.2f;

    [Tooltip("Si está activo, usa una velocidad uniforme en todos los carriles.")]
    public bool uniformScrollSpeed = true;

    [Tooltip("Offset global en segundos (+ retrasa la llegada / - adelanta la llegada).")]
    public float globalOffset = 0.0f;

    [Header("Referencias")]
    public AudioSource musicSource;
    public GameObject[] notePrefabs;
    public Transform[] spawnPoints;
    public Transform[] receptorPoints;

    [Header("Teclas / Carriles Configurables")]
    public LaneController[] lanes;
    public KeyCode[] fallbackKeys = new KeyCode[]
    {
        KeyCode.A,
        KeyCode.S,
        KeyCode.Space,
        KeyCode.K,
        KeyCode.L
    };

    [Header("Referencias de Audio (SFX)")]
    public AudioSource sfxSource;
    public AudioClip failSound;

    [Header("Modo Editor / Grabación")]
    public bool isRecording = false;

    [Tooltip("Tiempo mínimo (en segundos) de sujeción para grabar como nota larga.")]
    public float minHoldDuration = 0.25f;

    [Header("Patrón de la Canción (Chart)")]
    public List<NoteTiming> songNotes = new List<NoteTiming>();

    private int nextIndex = 0;
    private float cachedReferenceDistance = -1f;
    private readonly Dictionary<int, float> activeHoldStartTimes = new Dictionary<int, float>();

    void Start()
    {
        PrepareChart();
    }

    void OnEnable()
    {
        nextIndex = 0;
        cachedReferenceDistance = -1f;
        activeHoldStartTimes.Clear();
        PrepareChart();
    }

    public void PrepareChart()
    {
        if (songNotes != null && songNotes.Count > 1)
        {
            songNotes.Sort((a, b) => a.timeInSeconds.CompareTo(b.timeInSeconds));
        }
        nextIndex = 0;
    }

    void Update()
    {
        if (musicSource == null || !musicSource.isPlaying) return;

        if (isRecording)
        {
            DetectRecordingInputs();
        }
        else
        {
            SpawnUpcomingNotes();
        }
    }

    void SpawnUpcomingNotes()
    {
        if (songNotes == null || songNotes.Count == 0) return;

        float currentSongTime = musicSource.time;
        float safeApproach = Mathf.Max(0.05f, approachTime);
        float maxDist = uniformScrollSpeed ? GetReferenceDistance() : 0f;

        while (nextIndex < songNotes.Count)
        {
            NoteTiming currentNote = songNotes[nextIndex];
            float spawnTime = (currentNote.timeInSeconds + globalOffset) - safeApproach;

            if (currentSongTime >= spawnTime)
            {
                SpawnSpecificNote(currentNote.laneIndex, currentNote.duration, safeApproach, maxDist);
                nextIndex++;
            }
            else
            {
                break;
            }
        }
    }

    void DetectRecordingInputs()
    {
        int laneCount = GetConfiguredLaneCount();
        for (int i = 0; i < laneCount; i++)
        {
            int lane = GetLaneIndexAt(i);
            if (lane < 0) continue;

            if (WasLanePressedAt(i))
            {
                activeHoldStartTimes[lane] = musicSource.time;
                SpawnSpecificNote(lane, 0f, Mathf.Max(0.05f, approachTime), GetReferenceDistance());
            }

            if (WasLaneReleasedAt(i) && activeHoldStartTimes.TryGetValue(lane, out float startTime))
            {
                float endTime = musicSource.time;
                float held = Mathf.Max(0f, endTime - startTime);
                float finalDuration = held >= minHoldDuration ? held : 0f;

                songNotes.Add(new NoteTiming(startTime, lane, finalDuration));
                activeHoldStartTimes.Remove(lane);
            }
        }
    }

    int GetConfiguredLaneCount()
    {
        if (lanes != null && lanes.Length > 0) return lanes.Length;
        return fallbackKeys != null ? fallbackKeys.Length : 0;
    }

    int GetLaneIndexAt(int slot)
    {
        if (lanes != null && lanes.Length > 0)
        {
            return lanes[slot] != null ? lanes[slot].laneIndex : -1;
        }
        return slot;
    }

    KeyCode GetKeyCodeAt(int slot)
    {
        if (lanes != null && lanes.Length > 0)
        {
            return lanes[slot] != null ? lanes[slot].pcKey : KeyCode.None;
        }
        return (fallbackKeys != null && slot < fallbackKeys.Length) ? fallbackKeys[slot] : KeyCode.None;
    }

    bool WasLanePressedAt(int slot)
    {
        if (lanes != null && lanes.Length > 0)
        {
            return lanes[slot] != null && lanes[slot].WasLaneKeyPressed();
        }
        return IsKeyPressedThisFrame(GetKeyCodeAt(slot));
    }

    bool WasLaneReleasedAt(int slot)
    {
        if (lanes != null && lanes.Length > 0)
        {
            return lanes[slot] != null && lanes[slot].WasLaneKeyReleased();
        }
        return IsKeyReleasedThisFrame(GetKeyCodeAt(slot));
    }

    public static bool IsKeyPressedThisFrame(KeyCode keyCode)
    {
        if (keyCode == KeyCode.None) return false;
        if (Input.GetKeyDown(keyCode)) return true;
        if (Keyboard.current == null) return false;

        KeyControl control = GetKeyboardControl(keyCode);
        return control != null && control.wasPressedThisFrame;
    }

    public static bool IsKeyHeld(KeyCode keyCode)
    {
        if (keyCode == KeyCode.None) return false;
        if (Input.GetKey(keyCode)) return true;
        if (Keyboard.current == null) return false;

        KeyControl control = GetKeyboardControl(keyCode);
        return control != null && control.isPressed;
    }

    public static bool IsKeyReleasedThisFrame(KeyCode keyCode)
    {
        if (keyCode == KeyCode.None) return false;
        if (Input.GetKeyUp(keyCode)) return true;
        if (Keyboard.current == null) return false;

        KeyControl control = GetKeyboardControl(keyCode);
        return control != null && control.wasReleasedThisFrame;
    }

    static KeyControl GetKeyboardControl(KeyCode keyCode)
    {
        if (Keyboard.current == null) return null;

        string keyName = keyCode.ToString();
        if (keyCode == KeyCode.Space) keyName = "space";
        else if (keyCode == KeyCode.Return || keyCode == KeyCode.KeypadEnter) keyName = "enter";

        if (Enum.TryParse<Key>(keyName, true, out Key systemKey))
        {
            return Keyboard.current[systemKey];
        }

        return null;
    }

    float GetReferenceDistance()
    {
        if (cachedReferenceDistance >= 0f) return cachedReferenceDistance;
        if (spawnPoints == null || receptorPoints == null) return 0f;

        int count = Mathf.Min(spawnPoints.Length, receptorPoints.Length);
        float maxDist = 0f;

        for (int i = 0; i < count; i++)
        {
            if (spawnPoints[i] != null && receptorPoints[i] != null)
            {
                float dist = Mathf.Abs(spawnPoints[i].position.y - receptorPoints[i].position.y);
                if (dist > maxDist) maxDist = dist;
            }
        }

        cachedReferenceDistance = maxDist;
        return cachedReferenceDistance;
    }

    void SpawnSpecificNote(int lane, float duration, float effectiveApproachTime, float referenceMaxDist)
    {
        if (spawnPoints == null || NotePooler.Instance == null) return;
        if (lane < 0 || lane >= spawnPoints.Length) return;

        bool isLong = duration > 0.05f;
        GameObject referencePrefab = isLong
            ? ((NotePooler.Instance.longNotePrefabs != null && lane < NotePooler.Instance.longNotePrefabs.Length)
                ? NotePooler.Instance.longNotePrefabs[lane]
                : null)
            : ((notePrefabs != null && lane < notePrefabs.Length)
                ? notePrefabs[lane]
                : null);

        GameObject newNote = isLong
            ? NotePooler.Instance.GetPooledLongNote(lane)
            : NotePooler.Instance.GetPooledNote(lane);

        Transform targetSpawn = spawnPoints[lane];

        if (newNote != null && targetSpawn != null && referencePrefab != null)
        {
            newNote.transform.position = targetSpawn.position;
            newNote.transform.rotation = referencePrefab.transform.rotation;

            Note noteComp = newNote.GetComponent<Note>();
            if (noteComp != null && receptorPoints != null && lane < receptorPoints.Length && receptorPoints[lane] != null)
            {
                float laneDistance = Mathf.Abs(targetSpawn.position.y - receptorPoints[lane].position.y);
                float distanceToUse = uniformScrollSpeed ? Mathf.Max(laneDistance, referenceMaxDist) : laneDistance;
                noteComp.speed = distanceToUse / effectiveApproachTime;
            }

            HoldNote hold = newNote.GetComponent<HoldNote>();
            if (hold != null)
            {
                if (isLong) hold.SetupHold(duration);
                else hold.ResetHoldState();
            }

            newNote.SetActive(true);
        }
    }

    public void PlayFailSound()
    {
        if (sfxSource != null && failSound != null)
        {
            sfxSource.PlayOneShot(failSound);
        }
    }

    [Header("Generador Automático por BPM")]
    public float songStartTime = 0f;
    public float songEndTime = 294f;

    [ContextMenu("Generar Patrón Base 135-180 BPM")]
    public void GenerateBpmTestPattern()
    {
        songNotes.Clear();
        float currentTime = songStartTime;
        float currentBpm = 135f;
        int laneCycle = 0;

        while (currentTime < songEndTime)
        {
            float beatInterval = 60f / currentBpm;
            songNotes.Add(new NoteTiming(currentTime, laneCycle, 0f));

            laneCycle = (laneCycle + 1) % 5;
            currentTime += beatInterval;

            float progress = currentTime / songEndTime;

            if (progress > 0.15f && currentBpm < 155f) currentBpm = 155f;
            if (progress > 0.35f && currentBpm < 170f) currentBpm = 170f;
            if (progress > 0.55f && currentBpm < 180f) currentBpm = 180f;
            if (progress > 0.70f && currentBpm > 170f) currentBpm = 170f;
            if (progress > 0.85f && currentBpm < 180f) currentBpm = 180f;
        }

        PrepareChart();
    }
}