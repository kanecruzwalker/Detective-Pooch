using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//depricated. using BirdFlockController now
//did not implmenet reveal but did fly in
//got it working and then using it to adjust animations 
//this code is a good starting point for understanding the problem beign solved though
public class BirdBathBirds : MonoBehaviour
{

    public enum Mode { RevealChildren, FlyIn}

    [Header("General")]
    public BirdBathInteractable bath;
    [Range(0, 9)] public int birdsOnComplete = 3;

    [Header("Perch Points")]
    [Tooltip("Assign transforms where each bird will sit (size >= birdsOnComplete).")]
    public List<Transform> perches = new List<Transform>();

    [Header("Mode")]
    public Mode mode = Mode.RevealChildren;

    [Header("RevealChildren mode")]
    [Tooltip("Bird objects already placed as children; will be enabled up to birdsOnComplete.")]
    public List<GameObject> preplacedBirds = new List<GameObject>();

    [Header("FlyIn mode")]
    public BirdAgent birdPrefab;
    [Tooltip("Where birds spawn from (off-screen / edges). Choose one randomly per bird.")]
    public List<Transform> spawnPoints = new List<Transform>();

    [Tooltip("Optional parent for spawned birds.")]
    public Transform birdsParent;

    bool _done;

     void Awake()
    {
        if(!bath) bath = GetComponent<BirdBathInteractable>();
        if (bath) bath.OnFilled += OnBathFilled;

        //Ensure inital hidden in reveal mode
        if(mode == Mode.RevealChildren)
        {
            foreach (var b in preplacedBirds)
                if (b) b.SetActive(false);
        }
    }

     void OnDestroy()
    {
        if (bath) bath.OnFilled -= OnBathFilled;
    }

    void OnBathFilled(BirdBathInteractable _)
    {
        if (_done) return;
        _done = true;

        if (mode == Mode.RevealChildren) 
        {
            DoReveal();
        }
        else
        {
            DoFlyIn();
        }
    }

    void DoReveal()
    {
        //enable up to birdsOnComple
        int count = Mathf.Min(birdsOnComplete, preplacedBirds.Count);
        for (int i = 0; i < count; i++)
        {
            if (preplacedBirds[i]) preplacedBirds[i].SetActive(true);
        }
    }

    void DoFlyIn()
    {
        if (!birdPrefab || perches.Count == 0 || spawnPoints.Count == 0)
        {
            Debug.LogWarning($"[BirdBathBirds] FlyIn requires birdPrefab, perches and spawnPoints on {name}.");
            return;
        }

        StartCoroutine(FlyInRoutine());

        //for (int i = 0; i < birdsOnComplete; i++)
        //{
        //    Transform perch = perches[Mathf.Min(i, perches.Count - 1)];
        //    Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Count)];

        //    var bird = Instantiate(birdPrefab, spawn.position, spawn.rotation, birdsParent);
        //    bird.FlyToPerch(spawn.position, perch);

        //}
    }

    System.Collections.IEnumerator FlyInRoutine()
    {
        //shallow copy to allow random selection without repeats (if fewer bird than perches, its fine)
        var availablePerches = new List<Transform>(perches);
        int count = Mathf.Min(birdsOnComplete, availablePerches.Count);

        for (int i = 0; i < count; i++)
        {
            Transform perch = availablePerches[Random.Range(0, availablePerches.Count)];
            availablePerches.Remove(perch);

            Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Count)];
            var bird = Instantiate(birdPrefab, spawn.position, spawn.rotation, birdsParent);
            bird.FlyToPerch(spawn.position, perch);

            yield return new WaitForSeconds(Random.Range(0.15f, 0.35f));
        }
    }
}
