using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

[System.Serializable]
public class NoteTiming
{
    public float timeInSeconds;
    public int laneIndex;

    public NoteTiming(float time, int lane)
    {
        timeInSeconds = time;
        laneIndex = lane;
    }
}

public class NoteSpawner : MonoBehaviour
{
    [Header("Calibración de Ritmo (Offset)")]
    [Tooltip("Súbele o bájale aquí para adelantar o atrasar las notas sin tocar la grabación.")]
    public float globalOffset = 0.0f;

    [Header("Referencias")]
    public AudioSource musicSource;
    public GameObject[] notePrefabs;
    public Transform[] spawnPoints;

    [Header("Teclas / Carriles Configurables")]
    [Tooltip("Arrastra aquí tus LaneController. Si lo dejas vacío, se usarán Fallback Keys.")]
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
    public bool isRecording = true;

    [Header("Patrón de la Canción (Chart)")]
    public List<NoteTiming> songNotes = new List<NoteTiming>();

    private int nextIndex = 0;
    private bool songStarted = false;

    void Update()
    {
        if (isRecording)
        {
            if (!songStarted && musicSource != null && musicSource.isPlaying)
            {
                songStarted = true;
                Debug.Log("--- ¡GRABACIÓN INICIADA AL RITMO DE LA MÚSICA! ---");
            }

            if (musicSource != null && musicSource.isPlaying)
            {
                DetectRecordingInputs();
            }
        }
        else
        {
            if (musicSource != null && musicSource.isPlaying && nextIndex < songNotes.Count)
            {
                float currentSongTime = musicSource.time;
                float approachTime = 2.0f;
                float targetTimeWithOffset = songNotes[nextIndex].timeInSeconds + globalOffset;

                if (currentSongTime >= (targetTimeWithOffset - approachTime))
                {
                    SpawnSpecificNote(songNotes[nextIndex].laneIndex);
                    nextIndex++;
                }
            }
        }
    }

    void DetectRecordingInputs()
    {
        int recordedLane = GetPressedRecordingLane();

        if (recordedLane != -1 && musicSource != null)
        {
            float hitTime = musicSource.time;
            songNotes.Add(new NoteTiming(hitTime, recordedLane));

            SpawnSpecificNote(recordedLane);

            Debug.Log($"Nota grabada -> Tiempo: {hitTime:F2}s | Carril: {recordedLane}");
        }
    }

    int GetPressedRecordingLane()
    {
        if (lanes != null && lanes.Length > 0)
        {
            for (int i = 0; i < lanes.Length; i++)
            {
                if (lanes[i] != null && lanes[i].WasLaneKeyPressed())
                {
                    return lanes[i].laneIndex;
                }
            }
            return -1;
        }

        if (fallbackKeys != null)
        {
            for (int i = 0; i < fallbackKeys.Length; i++)
            {
                if (IsKeyDown(fallbackKeys[i]))
                {
                    return i;
                }
            }
        }

        return -1;
    }

    bool IsKeyDown(KeyCode keyCode)
    {
        if (Input.GetKeyDown(keyCode)) return true;
        if (Keyboard.current == null) return false;

        string keyName = keyCode.ToString();
        if (keyCode == KeyCode.Space) keyName = "space";
        else if (keyCode == KeyCode.Return || keyCode == KeyCode.KeypadEnter) keyName = "enter";

        if (Enum.TryParse<Key>(keyName, true, out Key systemKey))
        {
            KeyControl control = Keyboard.current[systemKey];
            if (control != null && control.wasPressedThisFrame)
            {
                return true;
            }
        }

        return false;
    }

    void SpawnSpecificNote(int lane)
    {
        if (spawnPoints == null || notePrefabs == null || NotePooler.Instance == null) return;
        if (lane < 0 || lane >= spawnPoints.Length || lane >= notePrefabs.Length) return;

        Transform targetSpawn = spawnPoints[lane];
        GameObject selectedNotePrefab = notePrefabs[lane];

        GameObject newNote = NotePooler.Instance.GetPooledNote(lane);

        if (newNote != null && targetSpawn != null && selectedNotePrefab != null)
        {
            newNote.transform.position = targetSpawn.position;
            newNote.transform.rotation = selectedNotePrefab.transform.rotation;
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

    // ==========================================
    // GENERADOR AUTOMÁTICO PARA PRAY 2.0 (4:54 min / 294 segundos)
    // ==========================================
    [Header("Generador Automático por BPM (Pray 2.0)")]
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
            songNotes.Add(new NoteTiming(currentTime, laneCycle));

            laneCycle = (laneCycle + 1) % 5;
            currentTime += beatInterval;

            float progress = currentTime / songEndTime;

            if (progress > 0.15f && currentBpm < 155f) currentBpm = 155f;
            if (progress > 0.35f && currentBpm < 170f) currentBpm = 170f;
            if (progress > 0.55f && currentBpm < 180f) currentBpm = 180f;
            if (progress > 0.70f && currentBpm > 170f) currentBpm = 170f;
            if (progress > 0.85f && currentBpm < 180f) currentBpm = 180f;
        }

        Debug.Log($"¡Patrón épico para Pray 2.0 generado con éxito! Total de notas: {songNotes.Count}");
    }
}