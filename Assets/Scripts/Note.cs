using UnityEngine;

public class Note : MonoBehaviour
{
    [Tooltip("Velocidad de caída en unidades por segundo (asignada por NoteSpawner o usada por defecto).")]
    public float speed = 5f;

    private HoldNote holdNote;

    void Awake()
    {
        holdNote = GetComponent<HoldNote>();
    }

    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;

        if (transform.position.y < -7f)
        {
            // Si es nota larga y ya se está sosteniendo, LaneController controla el cierre/liberación
            if (holdNote != null && holdNote.isHolding)
            {
                return;
            }

            NoteSpawner spawner = Object.FindFirstObjectByType<NoteSpawner>();
            if (spawner != null)
            {
                spawner.PlayFailSound();
            }

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.RegisterMiss();
            }

            gameObject.SetActive(false);
        }
    }
}