using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntryCodeDoorController : MonoBehaviour
{

    //Adding code asset scriptable 
    public BirdCodeConfig codeConfig;
    public bool seedFromCodeConfigOnAwake = true;
    
    [Header("Buttons (Jump-to-Increment)")]
    public JumpIncrementButton greenButton;
    public JumpIncrementButton redButton;
    public JumpIncrementButton yellowButton;

    //Reset to zero buttons
    [Header("Reset Buttons (optional)")]
    public ResetToZeroButton[] resetButtons;

    [Header("Targets (0-9)")]
    [Range(0, 9)] public int targetGreen = 1;
    [Range(0, 9)] public int targetRed = 2;
    [Range(0, 9)] public int targetYellow = 3;

    [Header("Optional: Auto-seed from bird baths")]
    public BirdFlockController greenBath;
    public BirdFlockController redBath;
    public BirdFlockController yellowBath;
    public bool seedFromBathsOnStart = true;

    [Header("Door")]
    public DoorSwing door;
    public bool disableButtonOnUnlock = true;

    bool _unlocked;

    private void Awake()
    {
        //1 Preferred: Scriptable Object sourse of truth
        if(seedFromCodeConfigOnAwake && codeConfig)
        {
            targetGreen = codeConfig.green;
            targetRed = codeConfig.red;
            targetYellow = codeConfig.yellow;
        }
        
        //Auto-seed targets from flock counts (digits 0..9)
        else if (seedFromBathsOnStart)
        {
            if (greenBath) targetGreen = Mathf.Clamp(greenBath.birdsToSpawn, 0, 9);
            if (redBath) targetRed = Mathf.Clamp(redBath.birdsToSpawn, 0, 9);
            if (yellowBath) targetYellow = Mathf.Clamp(yellowBath.birdsToSpawn, 0, 9);
        }

        //Subscribe once
        if (greenButton) greenButton.OnDigitChanged += OnAnyDigitChanged;
        if (redButton) redButton.OnDigitChanged += OnAnyDigitChanged;
        if (yellowButton) yellowButton.OnDigitChanged += OnAnyDigitChanged;

        //Optional: set slot indices for clarity 
        if (greenButton) greenButton.slotIndex = 0;
        if(redButton) redButton.slotIndex = 1;
        if (yellowButton) yellowButton.slotIndex = 2;

        Check();
    }

    private void OnDestroy()
    {
        if (greenButton) greenButton.OnDigitChanged -= OnAnyDigitChanged;
        if (redButton) redButton.OnDigitChanged -= OnAnyDigitChanged;
        if (yellowButton) yellowButton.OnDigitChanged -= OnAnyDigitChanged;
    }

    void OnAnyDigitChanged(int _, int __) => Check();

    void Check()
    {
        if (_unlocked) return;
        if(!greenButton || !redButton || !yellowButton) return;

        bool ok = greenButton.digit == targetGreen && redButton.digit == targetRed && yellowButton.digit == targetYellow;

        if (ok) Unlock();
    }

    void Unlock()
    {
        _unlocked = true;

        if (door && !door.IsOpen) door.Open();

        if (disableButtonOnUnlock)
        {
            DisableButton(greenButton);
            DisableButton(redButton);
            DisableButton(yellowButton);

            //disable reset buttons too
            if(resetButtons != null)
            {
                foreach(var r in resetButtons)
                {
                    if (!r) continue;
                    var col = r.GetComponent<Collider>();
                    if (col) col.enabled = false;
                    r.enabled = false;
                }
            }
        }



        //Can play SFX /VFX here
    }

    void DisableButton(JumpIncrementButton b)
    {
        if (!b) return;
        var col = b.GetComponent<Collider>();
        if (col) col.enabled = false;
        b.enabled = false;
    }
}
