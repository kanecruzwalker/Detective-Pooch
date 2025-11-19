
using UnityEngine;
using UnityEngine.Events;

public class HintInteractable : MonoBehaviour, IInteractable
{

    [Header("Hint")]
    [TextArea(2, 5)] public string hintText = "Type your hint here...";
    public float autoHideSeconds = 3f;
    public bool oneShot = false;
    public float cooldown = 0f;
    float lastShownTime = -999f;
    bool consumed = false;

    [Header("SFX (optional)")]
    public AudioSource audioSource;
    public AudioClip sfxShowHint;

    [Header("Events")]
    public UnityEvent OnShown;

    void Awake()
    {
        if (!audioSource) audioSource = GetComponent<AudioSource>();
    }

    public string GetPrompt(PlayerController p) => "Press E for hint";

    public void OnFocus(PlayerController p) { /* highlight / outline optional*/}

    public void OnDefocus(PlayerController p) { /*unhighlight optional*/}

    public void Interact(PlayerController player)
    {
        if (oneShot && consumed) return;
        if (Time.time < lastShownTime + cooldown) return;

        if (HintUI.Instance) HintUI.Instance.ShowHint(hintText, autoHideSeconds);

        if(audioSource && sfxShowHint)
        {
            audioSource.PlayOneShot(sfxShowHint);
        }

        lastShownTime = Time.time;
        consumed = true;
        OnShown?.Invoke();
    }                                               
}
