using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class LaneController : MonoBehaviour
{
    [Header("Efectos de Acierto")]
    public GameObject hitParticlesPrefab;

    [Header("Configuración de Carril")]
    public int laneIndex;
    public KeyCode pcKey;

    private readonly List<GameObject> notesInZone = new List<GameObject>();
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
            HitNote();
        }
    }

    public bool WasLaneKeyPressed()
    {
        return Input.GetKeyDown(pcKey) || CheckNewInputSystemKey();
    }

    bool CheckNewInputSystemKey()
    {
        if (Keyboard.current == null) return false;

        string keyName = pcKey.ToString();

        if (pcKey == KeyCode.Space) keyName = "space";
        else if (pcKey == KeyCode.Return || pcKey == KeyCode.KeypadEnter) keyName = "enter";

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

    void HitNote()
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
            notesInZone.RemoveAt(0);

            float distance = Vector3.Distance(noteToHit.transform.position, transform.position);

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.EvaluateHit(distance);
            }

            if (hitParticlesPrefab != null)
            {
                GameObject particles = Instantiate(hitParticlesPrefab, transform.position, Quaternion.identity);
                Destroy(particles, 0.2f);
            }

            noteToHit.SetActive(false);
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