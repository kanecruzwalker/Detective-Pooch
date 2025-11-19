
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractScanner : MonoBehaviour
{
    [Header("Scan")]
    public Transform headOrNose;    //Where we aim from (assign the same socket or head)
    public float radius = 1.2f;
    public float maxAngle = 60f;
    public LayerMask interactMask = ~0;

    [Header("Refs")]
    public PlayerController player;

    public IInteractable Focused { get; private set; }
    public string CurrentPrompt => Focused?.GetPrompt(player) ?? "";

    private void Awake()
    {
        if (!player) player = GetComponent<PlayerController>();
        if (!headOrNose) headOrNose = transform;
    }

    // Update is called once per frame
    //void Update()
    //{
    //    Focused = FindBest();
    //    if ((Keyboard.current?.eKey.wasPressedThisFrame ?? false) && Focused != null)
    //        Focused.Interact(player);
    //}

    void Update()
    {
        var newBest = FindBest();
        if(newBest != Focused)
        {
            Focused?.OnDefocus(player);
            Focused = newBest;
            Focused?.OnFocus(player);
        }

        if ((Keyboard.current?.eKey.wasPressedThisFrame ?? false) && Focused != null)
            Focused.Interact(player);
    }

    IInteractable FindBest()
    {
        Collider[] hits = Physics.OverlapSphere(headOrNose.position, radius, interactMask, QueryTriggerInteraction.Collide);

        IInteractable best = null; float bestScore = 0f;
        Vector3 fwd = headOrNose.forward;

        foreach(var h in hits)
        {
            var it = h.GetComponentInParent<IInteractable>();
            if (it == null) continue;

            Vector3 to = (h.bounds.center - headOrNose.position);
            float dist = to.magnitude; if (dist < 0.0001f) continue;
            float ang = Vector3.Angle(fwd, to); if (ang > maxAngle) continue;

            float score = (1f / dist) + Mathf.Cos(ang * Mathf.Deg2Rad);
            if(score > bestScore) { best = it; bestScore = score; }
        }
        return best;
    }
}
