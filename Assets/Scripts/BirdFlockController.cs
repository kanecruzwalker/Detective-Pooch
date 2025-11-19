using System.Collections.Generic;
using UnityEngine;

public class BirdFlockController : MonoBehaviour
{
    [Header("Spawn")]
    public BirdAgent birdPrefab;
    public Transform[] spawnPoints;     //where birds appear from
    public Transform[] perches;         //final perch points on/around the bath
    public Transform birdsParent;       //optional: to keep hierarchy tidy


    //# of bird and selection
    [Header("Count / Selection")]
    [Range(0, 50)] public int birdsToSpawn = 3;
    public bool randomizePerchOrder = true;
    public bool randomizeSpawnOrder = true;

    [Header("Behavior")]
    public bool sitWhenAllArrive = true; //when last bird lands, everyoen sits

    readonly List<BirdAgent> _birds = new List<BirdAgent>();
    int _arrivedCount = 0;
    bool _started = false;

    /// <summary>
    /// Call this exactly when you want bird to begin flying in
    /// </summary>
    /// 
    public void BeginSpawn()
    {
        BeginSpawn(birdsToSpawn);
        

    }

    /// <summary>
    /// Call when you want birds to begin flying in with an override count.
    /// </summary>

    public void BeginSpawn(int overrideCount)
    {
        if (_started) return;
        _started = true;

        int perchCount = perches != null ? perches.Length : 0;
        int count = Mathf.Clamp(overrideCount, 0, perchCount);

        Debug.Log($"[Flock] BeginSpawn on {name} (perches = {perches?.Length ?? 0}, spawns={spawnPoints?.Length ?? 0})");
        SpawnAll(count);
    }

    void SpawnAll(int count)
    {
        if (perches == null || perches.Length == 0 || birdPrefab == null || count <= 0) return;


        //1 build a working list of perches (optionally shuffled)
        var perchList = new List<Transform>(perches);
        if (randomizePerchOrder) Shuffle(perchList);

        //2 optional shuffle spawns too
        List<Transform> spawnList = null;
        if(spawnPoints != null && spawnPoints.Length > 0)
        {
            spawnList = new List<Transform>(spawnPoints);
            if (randomizeSpawnOrder) Shuffle(spawnList);
        }

        //3 instantiate birds for the first 'count' perches in perchList
        for (int i = 0; i < count; i++)
        {
            Transform perch = perchList[i];

            Transform spawn = null;
            if(spawnList != null && spawnList.Count > 0)
            {
                spawn = spawnList[i % spawnList.Count];

            }
            else
            {
                spawn = perch;
            }

            var b = Instantiate(birdPrefab, spawn.position, spawn.rotation, birdsParent ? birdsParent : null);
            b.perch = perch;
            b.OnArrived += HandleBirdArrived;
            _birds.Add(b);
        }
        //int count = Mathf.Min(perches.Length, spawnPoints != null && spawnPoints.Length > 0 ? spawnPoints.Length : perches.Length);

        //for (int i = 0; i < perches.Length; i++)
        //{
        //    Transform spawn = spawnPoints != null && spawnPoints.Length > 0
        //        ? spawnPoints[i % spawnPoints.Length] : perches[i];

        //    var b = Instantiate(birdPrefab, spawn.position, spawn.rotation, birdsParent ? birdsParent : null);
        //    b.perch = perches[i];
        //    b.OnArrived += HandleBirdArrived;
        //    _birds.Add(b);
        //}
    }

    void HandleBirdArrived(BirdAgent b)
    {
        _arrivedCount++;
        if(sitWhenAllArrive && _arrivedCount >= _birds.Count)
        {
            //Everyone has arrived -> tell all to Sit
            foreach (var agent in _birds)
            {
                agent.SitNow();
            }
        }
    }

    //Fisher-Yates shuffle
    void Shuffle<T>(List<T> list)
    {
        for(int i = list.Count -1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

}
