using UnityEngine;

public class ResetToZeroButton : MonoBehaviour
{

    [Header("Target to reset")]
    public JumpIncrementButton target; //assign in Inspector

    [Header("Detection")]
    public string playerTag = "Player";
    public float landingSPeedThreashold = 1.25f;
    public bool requireLeaveBeforeRetrigger = true;

    [Header("Top Contact")]
    public float topEpsilon = 0.03f;

    [Header("Debug")]
    public bool debugLogs = false;

    Collider _col;
    bool _armed = true;

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col) col.isTrigger = false;
    }

    void Awake()
    {
        _col = GetComponent<Collider>();
    }

    void OnCollisionEnter(Collision col)
    {
        TryTrigger(col);
    }

    void OnCollisionExit(Collision collision)
    {
        var otherRoot = collision.rigidbody ? collision.rigidbody.transform.root : collision.transform.root;
        if(requireLeaveBeforeRetrigger && otherRoot.CompareTag(playerTag))
        {
            _armed = true;
            if (debugLogs) Debug.Log($"[Reset:{name}] re-armed on exit");
        }

    }

    void TryTrigger(Collision collision)
    {
        if (!_armed) { if (debugLogs) Debug.Log($"[Reset:{name}] blocked: not armed"); return; }
        if (!target) { if (debugLogs) Debug.Log($"[Reset:{name}] blocked: not target"); return; }

        //Identify Player
        var otherRb = collision.rigidbody;
        var otherRoot = otherRb ? otherRb.transform.root : collision.transform.root;
        if (!otherRoot.CompareTag(playerTag)) { if (debugLogs) Debug.Log($"[Reset: {name}] blocked : not player"); return; }

        //Top contact check
        float topY = _col.bounds.max.y - topEpsilon;
        bool topByNormal = false, topByHeight = false;
        foreach (var c in collision.contacts)
        {
            if (c.normal.y > 0.5f) topByNormal = true;
            if (c.point.y >= topY) topByHeight = true;
        }
        if (!topByNormal && !topByHeight) { if (debugLogs) Debug.Log($"[Reset:{name}] blocked: not top"); return; }

        //Speed Check
        float vyRel = collision.relativeVelocity.y;
        float vyPlr = otherRb ? otherRb.velocity.y : 0f;
        bool landedFastEnough = (vyRel < -landingSPeedThreashold || (vyPlr < -landingSPeedThreashold));
        if (!landedFastEnough) { if (debugLogs) Debug.Log($"[Reset: {name}] blocked: too slow"); return; }

        //Do reset
        target.SetDigit(0, fireEvent: true);
        if (requireLeaveBeforeRetrigger) _armed = false;

        //Optional : play click SFX/anim here
        if (debugLogs) Debug.Log($"[Reset:{name}] -> target {target.name} set to 0");
    }
}
 