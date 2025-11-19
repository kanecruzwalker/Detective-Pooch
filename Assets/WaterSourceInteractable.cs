using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterSourceInteractable : MonoBehaviour, IInteractable
{
    [Header("SFX")]
    public AudioSource audioSource;
    public AudioClip sfxFillBucket;


    public string GetPrompt(PlayerController p) => "Fill (E)";
    public void OnFocus(PlayerController p) { }
    public void OnDefocus(PlayerController p) { }

    public void Interact(PlayerController player)
    {
        var container = player.GetComponentInChildren<GrabbableContainer>();
        if (!container) return;

        bool wasFull = container.hasWater;

        container.SetWater(true);

        if (!wasFull && audioSource && sfxFillBucket)
            audioSource.PlayOneShot(sfxFillBucket);

        //Play sfx/vfx later
    }
}
