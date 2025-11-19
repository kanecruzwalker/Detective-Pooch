using TMPro;
using UnityEngine;

public class PromptUI : MonoBehaviour
{
    [Header("Refs")]
    public InteractScanner interactScanner;
    public MouthGrabber mouthGrabber;
    public TextMeshProUGUI label;
    [Tooltip("Optional: fade/enable this CanvasGroup instead of toggling text directly.")]
    public CanvasGroup canvasGroup;

    [Header("Behavior")]
    public bool hideWhenEmpty = true;

    private void Reset()
    {
        label = GetComponentInChildren<TextMeshProUGUI>(true);
        canvasGroup = GetComponent<CanvasGroup>();
    }


    // Update is called once per frame
    void Update()
    {
        if (!label) return;

        //1 Interactable prompt (E) takes priority
        string prompt = interactScanner ? interactScanner.CurrentPrompt : "";


        //2 Otherwise show bite / drop (Q)
        if (string.IsNullOrEmpty(prompt) && mouthGrabber)
            prompt = mouthGrabber.GetBitePrompt();

        bool show = !string.IsNullOrEmpty(prompt);

        label.text = prompt;

        if (canvasGroup)
        {
            canvasGroup.alpha = show ? 1f : 0f;
            canvasGroup.interactable = show;
            canvasGroup.blocksRaycasts = show;
        }else if (hideWhenEmpty)
        {
            label.enabled = show;
        }
    }
}
