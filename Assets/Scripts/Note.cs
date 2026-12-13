using UnityEngine;

public class Note : MonoBehaviour
{
    [Tooltip("Velocidad de caída en unidades por segundo.")]
    public float speed = 5f;
    public float missYThreshold = -7f;

    private HoldNote holdNote;
    private NoteSpawner cachedSpawner;
    private bool alreadyMissed = false;

    void Awake()
    {
        holdNote = GetComponent<HoldNote>();
        cachedSpawner = Object.FindFirstObjectByType<NoteSpawner>();
    }

    void OnEnable()
    {
        alreadyMissed = false;
    }

    void Update()
    {
        if (holdNote != null && holdNote.isHolding)
        {
            return;
        }

        transform.position += Vector3.down * speed * Time.deltaTime;

        if (!alreadyMissed && transform.position.y < missYThreshold)
        {
            alreadyMissed = true;

            if (cachedSpawner == null)
            {
                cachedSpawner = Object.FindFirstObjectByType<NoteSpawner>();
            }

            if (cachedSpawner != null)
            {
                cachedSpawner.PlayFailSound();
            }

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.RegisterMiss();
            }

            gameObject.SetActive(false);
        }
    }
}