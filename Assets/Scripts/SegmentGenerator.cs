using System.Collections.Generic;
using UnityEngine;

public class SegmentPoolEndless : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject[] segmentPrefabs;

    [Header("Pool")]
    [SerializeField] private int poolSize = 20;

    [Header("Active segments on track")]
    [SerializeField] private int activeCount = 6;

    [Header("Movement")]
    [SerializeField] private int segmentLength = 50;
    [SerializeField] private int startZ = 50;
    [SerializeField] private float recycleDistanceBehind = 50f; // cat de mult in spate fata de player

    [Header("Player")]
    [SerializeField] private Transform player; // pune din Inspector sau auto-find

    private GameObject[] pool;
    private readonly Queue<GameObject> activeSegments = new();

    private int nextZ;

    void Start()
    {
        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        // 1) Create pool (instantiate once)
        pool = new GameObject[poolSize];
        int prefabIndex = 0;

        for (int i = 0; i < poolSize; i++)
        {
            pool[i] = Instantiate(segmentPrefabs[prefabIndex]);
            pool[i].SetActive(false);

            prefabIndex++;
            if (prefabIndex > segmentPrefabs.Length - 1)
                prefabIndex = 0;
        }

        // 2) Spawn initial active segments
        nextZ = startZ;
        for (int i = 0; i < activeCount; i++)
        {
            SpawnNextSegment();
        }
    }

    void Update()
    {
        if (player == null || activeSegments.Count == 0) return;

        // verificam DOAR cel mai din spate segment (cel mai vechi din queue)
        GameObject oldest = activeSegments.Peek();

        // daca a ramas prea departe in spatele player-ului -> recycle
        if (oldest.transform.position.z < player.position.z - recycleDistanceBehind)
        {
            // dezactiveaza cel vechi (intoarce-l in pool)
            activeSegments.Dequeue().SetActive(false);

            // pune unul nou in fata
            SpawnNextSegment();
        }
    }

    private void SpawnNextSegment()
    {
        GameObject seg = GetRandomInactiveFromPool();

        seg.transform.SetPositionAndRotation(new Vector3(0, 0, nextZ), Quaternion.identity);
        seg.SetActive(true);

        activeSegments.Enqueue(seg);
        nextZ += segmentLength;
    }

    private GameObject GetRandomInactiveFromPool()
    {
        int start = Random.Range(0, pool.Length);

        // cauta un inactiv (ca in exemplul tau)
        for (int i = 0; i < pool.Length; i++)
        {
            int idx = (start + i) % pool.Length;
            if (!pool[idx].activeInHierarchy)
                return pool[idx];
        }

        // fallback: daca pool-ul e prea mic si toate sunt active,
        // refolosim unul (nu blocam jocul)
        GameObject forced = activeSegments.Dequeue();
        forced.SetActive(false);
        return forced;
    }
}
