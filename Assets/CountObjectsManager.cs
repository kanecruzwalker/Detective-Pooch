using UnityEngine;
using TMPro;
using System.Net;

public class CountObjectsManager : MonoBehaviour
{
    [Header("Buttons(3)")]
    public JumpIncrementButton[] buttons = new JumpIncrementButton[3];

    //Reset to zero buttons
    [Header("Reset Buttons (optional)")]
    public ResetToZeroButton[] resetButtons;

    [Header("Target Code")]
    [Range(0, 9)] public int target0 = 1;
    [Range(0, 9)] public int target1 = 2;
    [Range(0, 9)] public int target2 = 3;

    //Reveal Bowls 
    [Header("Reveal Targets")]
    [Tooltip("Parent object that contains WaterBowl + Food Bowl (hiddne until unlocked)")]
    public GameObject foodAndWater;
    [Tooltip("Cover object that hides the bowls (shown until unlocked)")]
    public GameObject foodAndWaterCover;

    [Tooltip("Start with cover visible and bowl hidden")]
    public bool startLocked = true;

    bool unlocked;

    //We may want to disable this puzzles buttons once puzzle complete
    [Tooltip("Diable buttons after unlock so they can't be changed.")]
    public bool disableButtonsOnUnlock = true;


    [Header("UI (optional)")]
    public TextMeshProUGUI codeDisplay; // Canvas UI text (optional)

    //[Header("Door / Unlockable (optional)")]
    //public Door door;

    private void Awake()
    {
        //Subscribe to button change events 
        for (int i = 0; i < buttons.Length; i++)
        {
            if (!buttons[i]) continue;
            buttons[i].slotIndex = i;
            buttons[i].OnDigitChanged += OnDigitChanged;
        }
        SetLocked(startLocked);
        UpdateDisplay();
    }

     void OnDestroy()
    {
        foreach (var b in buttons)
            if (b) b.OnDigitChanged -= OnDigitChanged;
    }

    void OnDigitChanged(int index, int digit)
    {
        UpdateDisplay();
        if(!unlocked && IsCorrect())
        {
            Unlock();
        }
    }

    //void UpdateDisplay()
    //{
    //    if (!codeDisplay || buttons.Length < 3) return;
    //    codeDisplay.text = $"{buttons[0].digit}{buttons[1].digit}{buttons[2].digit}";
    //}

    bool IsCorrect()
    {
        if (buttons.Length < 3 || !buttons[0] || !buttons[1] || !buttons[2]) return false;
        return buttons[0].digit == target0 &&
            buttons[1].digit == target1 &&
            buttons[2].digit == target2;
    }

    void Unlock()
    {
        SetLocked(false);
        if (disableButtonsOnUnlock)
        {
            foreach(var b in buttons)
            {
                if (!b) continue;
                var col = b.GetComponent<Collider>();
                if (col) col.enabled = false;
                b.enabled = false;
            }

            if(resetButtons != null)
            {
                foreach(var r in resetButtons)
                {
                    var col = r.GetComponent<Collider>();
                    if (col) col.enabled = false;
                    r.enabled = false;
                }

            }
        }
        //PLay sfx/animation here if we want
    }

    void SetLocked(bool locked)
    {
        unlocked = !locked;
        if (foodAndWater) foodAndWater.SetActive(!locked);
        if(foodAndWaterCover) foodAndWaterCover.SetActive(locked);
    }

    void UpdateDisplay()
    {
        if (!codeDisplay || buttons.Length < 3 || !buttons[0] || !buttons[1] || !buttons[2]) return;
        codeDisplay.text = $"{buttons[0].digit}{buttons[1].digit}{buttons[2].digit}";
    }
}
