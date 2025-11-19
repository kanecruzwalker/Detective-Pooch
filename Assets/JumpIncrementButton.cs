using UnityEngine;
using TMPro;    //to print the code number

public class JumpIncrementButton : MonoBehaviour
{
    [Header("Digit")]
    [Range(0, 9)] public int digit = 0; //current value
    [Tooltip("Index of this digit in the puzzle (0..2)")]
    public int slotIndex = 0;

    [Header("Detection")]
    [Tooltip("Tag on the player object.")]
    public string playerTag = "Player";
    [Tooltip("Minimum downward speed to count as a 'jump langing ' (m/s)")]
    public float landingSpeedThreshold = 1.25f;  //to be tuned base on jump

    [Tooltip("Must leave the button before it can trigger again.")]
    public bool requireLeaveBeforeRetrigger = true;

    [Header("Top Contact")]
    [Tooltip("How close to the controller's top surface a contact must be to count as top")]
    public float topEpsilon = 0.03f;


    [Header("UI (optional)")]
    [Tooltip("3D TextMeshPro over the button. Leave null if not used.")]
    public TextMeshPro text3D;

    [Header("Debug")]
    public bool debugLogs = false;

    //Event: (slotIndex, digit)
    public System.Action<int, int> OnDigitChanged;

    Collider _col;
    bool _armed = true; //prevent multiple incrmeents while still in contact

    private void Reset()
    {
        //Make sure our collider is NOT a trigger
        var col = GetComponent<Collider>();
        if (col) col.isTrigger = false;
    }

    void Awake()
    {
        _col = GetComponent<Collider>();
        if (!text3D) text3D = GetComponentInChildren<TextMeshPro>(true);
    }

    void Start() => UpdateLabel();

     void OnCollisionEnter(Collision col)
    {
        if (debugLogs) Debug.Log($"[Button:{name}] Enter with {col.collider.name}");
        TryTrigger(col);
    }

     void OnCollisionExit(Collision collision)
    {
        var otherRoot = collision.rigidbody ? collision.rigidbody.transform.root : collision.transform.root;
        if(requireLeaveBeforeRetrigger && otherRoot.CompareTag(playerTag))
        {
            _armed = true;
            if (debugLogs) Debug.Log($"[Button:{name}] re-armed on exit");
        }
    }

    void TryTrigger(Collision collision)
    {
        if (!_armed) {
            if (debugLogs) Debug.Log($"[Button:{name}] blocked: not armed");
            return;
        } 

        //Identify Player
        var otherRb = collision.rigidbody;
        var otherRoot = otherRb ? otherRb.transform.root : collision.transform.root;
        if (!otherRoot.CompareTag(playerTag)) {
            if (debugLogs) Debug.Log($"[Button:{name}] blocked: not player");
            return;
        }


        float topY = _col.bounds.max.y - topEpsilon;
        bool topByNormal = false;
        bool topByHeight = false;

        foreach (var c in collision.contacts)
        {
            if (c.normal.y > 0.5f) topByNormal = true;  //contact on an upward-facing region
            if (c.point.y >= topY) topByHeight = true;        //contact point near top surface
        }

        if(!topByNormal && !topByHeight)
        {
            if (debugLogs) Debug.Log($"[Button:{name}] blocked: not top contact (topY = {topY:F3})");
            return;
        }

        ////Ensure top contact landing on the upper face
        ////Average the contact normals and check the genreal point upward
        //Vector3 avgNormal = Vector3.zero;
        //foreach (var c in collision.contacts) avgNormal += c.normal;
        //if(avgNormal == Vector3.zero) return;
        //avgNormal.Normalize();

        //if (avgNormal.y < 0.35f)
        //{
        //    if (debugLogs) Debug.Log("Button: contact not from above");
        //    return;
        //}

        //Ensure sufficient downward appraoch speed
        //Relative velocity is other - this ; for a float hit, y is typically negative.
        float vyRelative = collision.relativeVelocity.y;

        //Also read players actual vertical speed as a fallback (more robust)
        float vyPlayer = otherRb ? otherRb.velocity.y : 0f;

        //We accept the landing if Either metric shows enough downard motion
        bool landedFastEnough =
            (vyRelative < -landingSpeedThreshold) ||
            (vyPlayer < -landingSpeedThreshold);

        if (!landedFastEnough)
        {
            if (debugLogs) Debug.Log("$Button: too slow vyRel={vyRelative:F2} vyPlr = {vyPlayer:F2}");
            return;
        }


        Increment();
        if (requireLeaveBeforeRetrigger) _armed = false;
        if (debugLogs) Debug.Log($"Button digit -> {digit} (slot {slotIndex})");
    }

    void Increment()
    {
        digit = (digit + 1) % 10;
        UpdateLabel();
        OnDigitChanged?.Invoke(slotIndex, digit);

        //Optional, play a click sound / animation here
    }

    void UpdateLabel()
    {
        if(text3D) text3D.text = digit.ToString();
    }

    //For reset to zero button
    public void SetDigit(int value, bool fireEvent = true)
    {
        digit = Mathf.Clamp(value, 0, 9);
        UpdateLabel();
        if (fireEvent) OnDigitChanged?.Invoke(slotIndex, digit);
    }
}
