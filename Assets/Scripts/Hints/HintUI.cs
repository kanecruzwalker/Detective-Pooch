
using UnityEngine;
using TMPro;
using System.Collections;
using TreeEditor;
using UnityEngine.Timeline;

public class HintUI : MonoBehaviour
{
    public static HintUI Instance { get; private set; }

    [Header("UI")]
    public CanvasGroup group;
    public TMP_Text text;
    public float fadeInDuration = 0.15f;
    public float fadeOutDuration = 0.20f;

    [Tooltip("If true, the panel will block clicks while visible.")]
    public bool blockRaycastsWhenVisible = false;

    Coroutine fadeCo;
    Coroutine autoHideCo;


    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if(!group) group = GetComponent<CanvasGroup>();
        if (group) { group.alpha = 0f; group.interactable = false; group.blocksRaycasts = false; }

    }

    //void Update()
    //{
    //    if (!group) return;
    //    group.alpha = Mathf.MoveTowards(group.alpha, targetAlpha, fadeSpeed * Time.unscaledDeltaTime);
    //    group.interactable = group.alpha > 0.98f;
    //    group.blocksRaycasts = group.interactable;

    //}
    

    public void ShowHint(string message, float autoHideSeconds = 0f)
    {
        if(!group || !text) return;
        text.text = message;


        if(fadeCo != null) StopCoroutine(fadeCo);
        if(autoHideCo != null) StopCoroutine(autoHideCo);

        fadeCo = StartCoroutine(FadeTo(1f, fadeInDuration));

        if(autoHideSeconds > 0f)
        {
            autoHideCo = StartCoroutine(AutoHideAfter(autoHideSeconds));
        }
    }

    public void HideHint()
    {
        if (!group) return;

        if (fadeCo != null) StopCoroutine(fadeCo);
        if(autoHideCo != null) StopCoroutine(autoHideCo);

        fadeCo = StartCoroutine(FadeTo(0f, fadeOutDuration));
    }

    IEnumerator AutoHideAfter(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        HideHint();
    }
   

    IEnumerator FadeTo(float target, float duration)
    {
        float start = group.alpha;
        float t = 0f;

        if(target > 0f)
        {
            group.blocksRaycasts = blockRaycastsWhenVisible;
            group.interactable = blockRaycastsWhenVisible;
        }

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }

        group.alpha = target;

        if (Mathf.Approximately(target, 0f))
        {
            group.blocksRaycasts = false;
            group.interactable = false;
        }
    }
}
