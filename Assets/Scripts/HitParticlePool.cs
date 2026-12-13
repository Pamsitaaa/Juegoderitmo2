using System.Collections.Generic;
using UnityEngine;

public class HitParticlePool : MonoBehaviour
{
    public GameObject particlePrefab;
    public int poolSize = 12;

    private readonly Queue<ParticleSystem> pool = new Queue<ParticleSystem>();

    void Awake()
    {
        if (particlePrefab == null) return;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(particlePrefab, transform);
            obj.SetActive(false);
            ParticleSystem ps = obj.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                pool.Enqueue(ps);
            }
        }
    }

    public void PlayAt(Vector3 position)
    {
        if (pool.Count == 0) return;

        ParticleSystem ps = pool.Dequeue();
        ps.transform.position = position;
        ps.gameObject.SetActive(true);
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.Play(true);
        pool.Enqueue(ps);
    }
}