using System.Collections.Generic;
using UnityEngine;

public class NotePooler : MonoBehaviour
{
    public static NotePooler Instance;

    [Header("Pool Notas Normales")]
    public GameObject[] notePrefabs;       // Tus 5 prefabs normales por carril
    public int poolSizePerPrefab = 15;

    [Header("Pool Notas Largas (Hold)")]
    public GameObject[] longNotePrefabs;   // Tus 5 prefabs de nota larga por carril
    public int longPoolSizePerPrefab = 8;

    private readonly List<List<GameObject>> pooledNotesLists = new List<List<GameObject>>();
    private readonly List<List<GameObject>> pooledLongNotesLists = new List<List<GameObject>>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        BuildPool(notePrefabs, poolSizePerPrefab, pooledNotesLists);
        BuildPool(longNotePrefabs, longPoolSizePerPrefab, pooledLongNotesLists);
    }

    void BuildPool(GameObject[] prefabs, int sizePerPrefab, List<List<GameObject>> targetLists)
    {
        targetLists.Clear();
        if (prefabs == null) return;

        for (int i = 0; i < prefabs.Length; i++)
        {
            List<GameObject> pool = new List<GameObject>();

            if (prefabs[i] != null)
            {
                for (int j = 0; j < sizePerPrefab; j++)
                {
                    GameObject obj = Instantiate(prefabs[i]);
                    obj.SetActive(false);
                    pool.Add(obj);
                }
            }

            targetLists.Add(pool);
        }
    }

    public GameObject GetPooledNote(int prefabIndex)
    {
        return GetFromPool(prefabIndex, notePrefabs, pooledNotesLists);
    }

    public GameObject GetPooledLongNote(int prefabIndex)
    {
        return GetFromPool(prefabIndex, longNotePrefabs, pooledLongNotesLists);
    }

    GameObject GetFromPool(
        int prefabIndex,
        GameObject[] sourcePrefabs,
        List<List<GameObject>> targetLists)
    {
        if (sourcePrefabs == null || prefabIndex < 0 || prefabIndex >= sourcePrefabs.Length || prefabIndex >= targetLists.Count)
            return null;

        List<GameObject> pool = targetLists[prefabIndex];

        for (int i = 0; i < pool.Count; i++)
        {
            if (pool[i] != null && !pool[i].activeInHierarchy)
            {
                PreparePooledNote(pool[i]);
                return pool[i];
            }
        }

        if (sourcePrefabs[prefabIndex] == null) return null;

        GameObject extraObj = Instantiate(sourcePrefabs[prefabIndex]);
        extraObj.SetActive(false);
        PreparePooledNote(extraObj);
        pool.Add(extraObj);
        return extraObj;
    }

    void PreparePooledNote(GameObject noteObj)
    {
        HoldNote hold = noteObj.GetComponent<HoldNote>();
        if (hold != null)
        {
            hold.ResetHoldState();
        }
    }
}