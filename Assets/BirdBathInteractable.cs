using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BirdBathInteractable : MonoBehaviour, IInteractable
{
    [Header("SFX")]
    public AudioSource audioSource;
    public AudioClip sfxPout;
    public AudioClip sfxComplete;




    //Making # Birds Per Bath Modular
    [Header("Code Config")]
    public BirdCodeConfig codeConfig;
    public BirdCodeColor bathColor = BirdCodeColor.Green;
    
    
    [Header("Fill Requirements")]
    public int requiredUnits = 2;
    int currentUnits = 0;

    [Header("Visual (optional but recommended)")]
    public BirdBathVisual visual;

    //Adding birds per bath
    [Header("Birds")]
    public BirdFlockController flock;
    [Tooltip("How many bird should come to this specific bath when it's full")]
    public int birdsOnComplete = 3;

    [Header("UI (optional)")]
    public TextMeshPro text3D;

    public System.Action<BirdBathInteractable> OnFilled;

    void Start() 
    {
        UpdateLabel();
        if (visual) visual.SetFill01(requiredUnits > 0 ? (float)currentUnits / requiredUnits : 0f);

        //Source of truth : Scritable Object
        if (codeConfig)
        {
            birdsOnComplete = codeConfig.Get(bathColor);
        }

        //Keep flock in sync so everything agrees
        if (flock)
        {
            flock.birdsToSpawn = Mathf.Clamp(birdsOnComplete, 0, flock.perches != null ? flock.perches.Length : 50);
        }
    } 

    public string GetPrompt(PlayerController p) => currentUnits >= requiredUnits ? "" : "Pour (E)";

    public void OnFocus(PlayerController p) { }
    public void OnDefocus(PlayerController p) { }

    //public BirdFlockController flock;
    public void Interact(PlayerController player)
    {
        if (currentUnits >= requiredUnits) return;

        var container = player.GetComponentInChildren<GrabbableContainer>();
        if (!container || !container.hasWater) return;

        bool willComplete = (currentUnits + 1) >= requiredUnits;

        //consume one unit
        container.SetWater(false);
        currentUnits++;
        UpdateLabel();

        //sfx pour each time
        if (audioSource && sfxPout)
            audioSource.PlayOneShot(sfxPout);

        //update water height
        if (visual) visual.SetFill01((float)currentUnits / requiredUnits);

        if (currentUnits >= requiredUnits)
        {
            if (flock) flock.BeginSpawn(birdsOnComplete);

            //sfx completion only once
            if (audioSource && sfxComplete)
                audioSource.PlayOneShot(sfxComplete);
            OnFilled?.Invoke(this);
        }
    }

    void UpdateLabel()
    {
        if (text3D) text3D.text = $"{currentUnits}/{requiredUnits}";
    }

    public bool IsComplete => currentUnits >= requiredUnits;
}
