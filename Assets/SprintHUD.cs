using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SprintHUD : MonoBehaviour
{
    public PlayerController player;
    public TextMeshProUGUI timeLabel;
    public Slider bar;
    public bool hideWhenEmpty = true;

    //If you want a nice bar proportion, set this to a typical max
    public float referenceMaxSeconds = 180f;//3 minutes

    void Awake()
    {
        if (player) player.OnSprintEnergyChanged += _ => Refresh();
    }

    void OnDestroy()
    {
        if (player) player.OnSprintEnergyChanged -= _ => Refresh();
    }

    void Update() => Refresh();

    void Refresh()
    {
        if (!player || !timeLabel) return;

        float s = Mathf.Max(0f, player.SprintSecondsRemaining);
        bool show = s > 0.05f;

        //Label as mm:ss
        //int m = Mathf.FloorToInt(s % 60f);
        timeLabel.text = show ? $"Sprint: {s:00}" : "Sprint 00:00";

        if (bar)
        {
            float denom = player.sprintEnergyCap > 0f ? player.sprintEnergyCap : Mathf.Max(1f, referenceMaxSeconds);
            bar.normalizedValue = Mathf.Clamp01(s / denom);
        }

        if (hideWhenEmpty)
        {
            timeLabel.enabled = show;
            if (bar) bar.gameObject.SetActive(show);
        }
    }
}
