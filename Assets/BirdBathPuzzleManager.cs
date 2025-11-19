using UnityEngine;

public class BirdBathPuzzleManager : MonoBehaviour
{
    [Header("Baths (3)")]
    public BirdBathInteractable redBath;
    public BirdBathInteractable blueBath;
    public BirdBathInteractable greenBath;

    [Header("Reward (Optional)")]
    public GameObject rewardToReveal; //ex opens next are? as each bird bath fills, queue prompt for birtds to arrive
    public GameObject coverToHide; //optional cover to disable on complete

    bool _complete;

    private void Awake()
    {
        if (redBath) redBath.OnFilled += OnBathFilled;
        if (blueBath) blueBath.OnFilled += OnBathFilled;
        if (greenBath) greenBath.OnFilled += OnBathFilled;

        SetComplete(false, init: true);
    }

    private void OnDestroy()
    {
        if (redBath) redBath.OnFilled -= OnBathFilled;
        if (blueBath) blueBath.OnFilled -= OnBathFilled;
        if (greenBath) greenBath.OnFilled -= OnBathFilled;
    }

    void OnBathFilled(BirdBathInteractable _)
    {
        if (_complete) return;
        if (AllComplete()) SetComplete(true);
    }

    bool AllComplete()
    {
        return redBath && redBath.IsComplete &&
            blueBath && blueBath.IsComplete &&
            greenBath && greenBath.IsComplete;
    }

    void SetComplete(bool value, bool init = false)
    {
        _complete = value;
        if (rewardToReveal) rewardToReveal.SetActive(value);
        if (coverToHide) coverToHide.SetActive(!value);

        if(!init && value)
        {
            //play celebration SFX VFX here later 
        }
    }
}
 