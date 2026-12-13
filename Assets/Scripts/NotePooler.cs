using System.Collections.Generic;
using UnityEngine;

public class NotePooler : MonoBehaviour
{
    public static NotePooler Instance { get; private set; }

    [Header("Pool Notas Normales")]
    public GameObject[] notePrefabs;
    public int poolSizePerPrefab = 40;

    [Header("Pool Notas Largas (Hold)")]
    public GameObject[] longNotePrefabs;
    public int longPoolSizePerPrefab = 20;

    [Header("Opciones de Pool")]
    public bool allowDynamicExpansion = true;
    public Transform poolContainer;

    private readonly List<List<GameObject>> pooledNotesLists = new List<List<GameObject>>();
    private readonly List<List<GameObject>> pooledLongNotesLists = new List<List<GameObject>>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (poolContainer == null)
        {
            poolContainer = transform;
        }

        BuildPool(notePrefabs, poolSizePerPrefab, pooledNotesLists);
        BuildPool(longNotePrefabs, longPoolSizePerPrefab, pooledLongNotesLists);
    }

    void BuildPool(GameObject[] prefabs, int sizePerPrefab, List<List<GameObject>> targetLists)
    {
        targetLists.Clear();
        if (prefabs == null) return;

        int safeSize = Mathf.Max(0, sizePerPrefab);

        for (int i = 0; i < prefabs.Length; i++)
        {
            List<GameObject> pool = new List<GameObject>(safeSize);

            if (prefabs[i] != null)
            {
                for (int j = 0; j < safeSize; j++)
                {
                    pool.Add(CreatePooledInstance(prefabs[i], i));
                }
            }

            targetLists.Add(pool);
        }
    }

    GameObject CreatePooledInstance(GameObject prefab, int laneIndex)
    {
        GameObject obj = Instantiate(prefab, poolContainer);
        obj.name = $"{prefab.name}_Pool_L{laneIndex}";
        obj.SetActive(false);
        return obj;
    }

    public GameObject GetPooledNote(int prefabIndex)
    {
        return GetFromPool(prefabIndex, notePrefabs, pooledNotesLists);
    }

    public GameObject GetPooledLongNote(int prefabIndex)
    {
        return GetFromPool(prefabIndex, longNotePrefabs, pooledLongNotesLists);
    }

    public void ReturnToPool(GameObject noteObj)
    {
        if (noteObj == null) return;

        PreparePooledNote(noteObj);
        noteObj.SetActive(false);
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

        if (!allowDynamicExpansion || sourcePrefabs[prefabIndex] == null)
            return null;

        GameObject extraObj = CreatePooledInstance(sourcePrefabs[prefabIndex], prefabIndex);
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