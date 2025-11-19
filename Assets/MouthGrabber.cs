
using UnityEngine;
using UnityEngine.InputSystem;

public class MouthGrabber : MonoBehaviour
{

    //---------------------------------------
    [Header("Settings")]
    public Transform mouthSocket;       // empty at dog's snout
    public float grabRadius = 1.2f;
    [Tooltip("Max angle in degrees relative to mouth forward (usePlanarAngle decides 3D vs XZ).")]
    public float grabMaxAngle = 120f;
    public LayerMask grabbableMask = ~0;

    [Header("Angle Mode")]
    [Tooltip("If true, compare angle only on XZ plane (recommended for top-down).")]
    public bool usePlanarAngle = true;

    [Header("Debug")]
    public bool debugLogs = true;
    public bool debugGizmos = true;

    IGrabbable carried;

    void Update()
    {
        // Use Input System (Q) OR fallback to Keyboard for now
        bool press = Keyboard.current?.qKey.wasPressedThisFrame ?? false;
        if (!press) return;

        if (!mouthSocket)
        {
            if (debugLogs) Debug.LogWarning("[MouthGrabber] No mouthSocket assigned.");
            return;
        }

        // Drop if carrying
        if (carried != null)
        {
            if (debugLogs) Debug.Log("[MouthGrabber] Dropped carried item.");
            carried.OnDrop();
            carried = null;
            return;
        }

        // Search
        Collider[] hits = Physics.OverlapSphere(
            mouthSocket.position, grabRadius, grabbableMask, QueryTriggerInteraction.Collide);

        if (debugLogs) Debug.Log($"[MouthGrabber] Found {hits.Length} colliders in radius.");

        IGrabbable best = null; float bestScore = 0f;
        Vector3 fwd = mouthSocket.forward;
        if (usePlanarAngle) fwd = Vector3.ProjectOnPlane(fwd, Vector3.up).normalized;

        foreach (var h in hits)
        {
            if (!h) continue;

            // Must have an IGrabbable somewhere up the hierarchy
            var g = h.GetComponentInParent<IGrabbable>();
            if (g == null)
            {
                if (debugLogs) Debug.Log($"[MouthGrabber] '{h.name}' rejected: no IGrabbable in parents.");
                continue;
            }

            // Angle test
            Vector3 to = (h.bounds.center - mouthSocket.position);
            Vector3 toAngle = usePlanarAngle ? Vector3.ProjectOnPlane(to, Vector3.up) : to;
            float dist = toAngle.magnitude;
            if (dist < 0.0001f) continue;
            float ang = Vector3.Angle(fwd, toAngle);
            if (ang > grabMaxAngle)
            {
                if (debugLogs) Debug.Log($"[MouthGrabber] '{h.name}' rejected: angle {ang:F1} > {grabMaxAngle}.");
                continue;
            }

            // Grabbable veto
            if (!g.CanGrab(transform))
            {
                if (debugLogs) Debug.Log($"[MouthGrabber] '{h.name}' rejected: CanGrab() false.");
                continue;
            }

            // Score by closeness (simple)
            float score = 1f / Mathf.Max(0.1f, dist);
            if (score > bestScore) { best = g; bestScore = score; }

            if (debugLogs) Debug.Log($"[MouthGrabber] '{h.name}' OK (ang {ang:F1}, dist {dist:F2}) -> score {score:F3}");
        }

        if (best != null)
        {
            if (debugLogs) Debug.Log("[MouthGrabber] Grabbed best candidate.");
            best.OnGrab(mouthSocket);
            carried = best;
        }
        else
        {
            if (debugLogs) Debug.LogWarning("[MouthGrabber] Found colliders, but none suitable (angle/CanGrab/Layer).");
        }
    }

    void OnDrawGizmosSelected()
    {
        if (!debugGizmos || !mouthSocket) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(mouthSocket.position, grabRadius);

        // draw forward arrow
        Vector3 fwd = usePlanarAngle
            ? Vector3.ProjectOnPlane(mouthSocket.forward, Vector3.up).normalized
            : mouthSocket.forward;
        Gizmos.DrawLine(mouthSocket.position, mouthSocket.position + fwd * (grabRadius + 0.5f));
    }
    //---------------------------------------------------------

    public bool IsCarrying => carried != null;

    /// <summary> Returns true if a valid grabbable is in front of the mouth right now. </summary>
    public bool HasBiteCandidate()
    {
        if (!mouthSocket || carried != null) return false;

        Collider[] hits = Physics.OverlapSphere(mouthSocket.position, grabRadius, grabbableMask, QueryTriggerInteraction.Collide);

        Vector3 fwd = mouthSocket.forward;
        if (usePlanarAngle) fwd = Vector3.ProjectOnPlane(fwd, Vector3.up).normalized;

        foreach (var h in hits)
        {
            if (!h) continue;
            var g = h.GetComponentInParent<IGrabbable>();
            if (g == null || !g.CanGrab(transform)) continue;

            Vector3 to = (h.bounds.center - mouthSocket.position);
            Vector3 toAngle = usePlanarAngle ? Vector3.ProjectOnPlane(to, Vector3.up) : to;

            float dist = toAngle.magnitude; if (dist < 0.0001f) continue;
            float ang = Vector3.Angle(fwd, toAngle);
            if (ang > grabMaxAngle) continue;

            return true;
        }
        return false;
    }

    ///<summary>Helper the HUD can use to show the bite/drop hint.</summary>
    public string GetBitePrompt()
    {
        if (IsCarrying) return "Drop (Q)";
        return HasBiteCandidate() ? "Bite (Q)" : "";
    }



    //-------------------------------------------
    //[Header("Input (either bind this OR use fallback Q)")]
    //[Tooltip("Drag an InputActionReference to your 'Grab/Bite' action (e,g bound to Q) Optional-fallback uses Keybaord Q")]
    //public InputActionReference grabActionRef;


    //[Header("Mouth")]
    //public Transform mouthSocket;       //assign an empty child at dog's snout
    //public float grabRadius = 0.9f;
    //public float grabMaxAngle = 55f;
    //public LayerMask grabbableMask = ~0;

    //[Header("Drop/Throw")]
    //public float dropForwardImpulse = 1.5f;

    //[Header("Debug")]
    //public bool debugLogs = true;


    //IGrabbable carried;
    //readonly Collider[] _hits = new Collider[8];
    //InputAction _grabAction; //runtime action from reference

    //private void OnEnable()
    //{
    //    if (grabActionRef && grabActionRef.action != null)
    //    {
    //        _grabAction = grabActionRef.action;
    //        _grabAction.Enable();
    //        _grabAction.performed += OnGrabPerformed;
    //        if (debugLogs) Debug.Log("[MouthGrabber] Using InputActionReference for Grab");
    //    }
    //    else 
    //    {
    //        if (debugLogs) Debug.Log("[MouthGrabber] No InputActionReference assigned; using Keyboard Q fallback");
    //    }
    //}

    //void OnDisable()
    //{
    //    if (_grabAction != null)
    //    {
    //        _grabAction.performed -= OnGrabPerformed;
    //        _grabAction.Disable();
    //        _grabAction = null;
    //    }
    //}

    //void Update()
    //{
    //    //Fallback path if no action refence is set
    //    if (_grabAction == null)
    //    {
    //        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
    //        {
    //            if (debugLogs) Debug.Log("[MouthGrabber] Q fallback pressed");
    //            ToggleGrab();
    //        }
    //    }
    //}

    //void OnGrabPerformed(InputAction.CallbackContext _)
    //{
    //    if (debugLogs) Debug.Log("[MouthGrabber] Grab action performed");
    //    ToggleGrab();
    //}

    //void ToggleGrab()
    //{
    //    if (!mouthSocket)
    //    {
    //        if (debugLogs) Debug.LogWarning("[MouthGrabber] No mouthSocket assigned");
    //        return;
    //    }

    //    if (carried != null)
    //    {
    //        Drop();
    //    }
    //    else
    //    {
    //        TryGrab();
    //    }
    //}

    //void TryGrab()
    //{
    //    int count = Physics.OverlapSphereNonAlloc(mouthSocket.position, grabRadius, _hits, grabbableMask, QueryTriggerInteraction.Collide);
    //    if (count == 0)
    //    {
    //        if (debugLogs) Debug.Log("[MouthGrabber] Nothing within grab radius");
    //        return;
    //    }

    //    IGrabbable best = null; float bestScore = 0f;
    //    Vector3 fwd = mouthSocket.forward;

    //    for (int i = 0; i < count; i++)
    //    {
    //        var c = _hits[i];
    //        if (!c) continue;

    //        //Find a component that implements Igrabbable on this object or its parents
    //        var g = c.GetComponentInParent<IGrabbable>();
    //        if (g == null || !g.CanGrab(transform)) continue;

    //        Vector3 to = c.bounds.center - mouthSocket.position;
    //        float ang = Vector3.Angle(fwd, to);
    //        if (ang > grabMaxAngle) continue;

    //        float score = (1f / Mathf.Max(0.1f, to.magnitude)); //prefer closer
    //        if (score > bestScore) { bestScore = score; best = g; }
    //    }

    //    if (best == null)
    //    {
    //        if (debugLogs) Debug.Log("[MouthGrabber] Found colliders, but none suitable (angle/CanGrab/Layer)");
    //        return;
    //    }

    //    best.OnGrab(mouthSocket);
    //    carried = best;
    //    if (debugLogs) Debug.Log("[MouthGrabber] Grabbed");

    //}

    //void Drop()
    //{
    //    if (carried == null) return;
    //    carried.OnDrop();

    //    //small nudge forward so it doesnt overlap the snout
    //    if (dropForwardImpulse > 0f && mouthSocket)
    //    {
    //        var rb = (carried as Component).GetComponentInParent<Rigidbody>();
    //        if (rb && !rb.isKinematic) rb.AddForce(mouthSocket.forward * dropForwardImpulse, ForceMode.VelocityChange);
    //    }

    //    if (debugLogs) Debug.Log("[MouthGrabber] Dropped");
    //    carried = null;
    //}

    //private void OnDrawGizmosSelected()
    //{
    //    if (!mouthSocket) return;
    //    Gizmos.color = Color.cyan;
    //    Gizmos.DrawWireSphere(mouthSocket.position, grabRadius);
    //    Gizmos.color = Color.yellow;
    //    Gizmos.DrawRay(mouthSocket.position, mouthSocket.forward * grabRadius);
    //}


    //---------------------------
    //private void Update()
    //{
    //    var press = Keyboard.current?.qKey.wasPressedThisFrame ?? false;
    //    if (!press) return;

    //    //Drop if carrying
    //    if (carried != null)
    //    {
    //        carried.OnDrop();
    //        carried = null;
    //        return;
    //    }

    //    //Find something grabbable in front 
    //    Collider[] hits = Physics.OverlapSphere(mouthSocket.position, grabRadius, grabbableMask, QueryTriggerInteraction.Collide);

    //    IGrabbable best = null; float bestScore = 0f;
    //    Vector3 fwd = mouthSocket.forward;

    //    foreach (var h in hits)
    //    {
    //        var g = h.GetComponentInParent<IGrabbable>();
    //        if (g == null || !g.CanGrab(transform)) continue;

    //        Vector3 to = h.bounds.center - mouthSocket.position;
    //        float ang = Vector3.Angle(fwd, to);
    //        if (ang > grabMaxAngle) continue;

    //        float score = 1f / Mathf.Max(0.1f, to.magnitude);
    //        if(score > bestScore) { best = g; bestScore = score; }
    //    }

    //    if (best != null)
    //    {
    //        best.OnGrab(mouthSocket);
    //        carried = best;
    //    }
    //}
} 
