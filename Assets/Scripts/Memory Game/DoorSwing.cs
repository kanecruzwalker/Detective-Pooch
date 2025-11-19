
using UnityEngine;

public class DoorSwing : MonoBehaviour
{

    [Header("Angles")]
    [Tooltip("Local Y angle when open (relative to current closed pose)")]
    public float openAngle = 90f;

    [Header("Motion")]
    public float openSpeedDegPerSec = 120f;

    [Header("Collision (optional)")]
    public Collider blockerCollider; //disable when open


    float _closedY; // cached closed angle (local Y ) at Awake
    float _openY;
    bool _moving;
    float _targetY;

    public bool IsOpen => Mathf.Abs(Mathf.DeltaAngle(transform.localEulerAngles.y, openAngle)) < 0.1f;


    void Awake()
    {
        //Cache current as "closed", compute absolute "open"
        _closedY = transform.localEulerAngles.y;
        _openY = Mathf.Repeat(_closedY + openAngle, 360f);
        _targetY = _closedY;
    }
    public void Open()
    {
        _targetY = _openY;
        _moving = true;
        //Will most likely want to remove this functionality so door is still in the way even when open
        //if (blockerCollider) blockerCollider.enabled = true;

        //If you want the open door NOT to block, uncommend:
        if (blockerCollider) blockerCollider.enabled = false;
    }

    public void Close()
    {
        _targetY = _closedY;
        _moving = true;

        //If you disabled collision on open, re-enable here:
        if(blockerCollider) blockerCollider.enabled = true;
    }

     void Update()
    {
        if (!_moving) return;

        float y = Mathf.MoveTowardsAngle(transform.localEulerAngles.y, _targetY, openSpeedDegPerSec * Time.deltaTime);

        var e = transform.localEulerAngles;
        e.y = y;
        transform.localEulerAngles = e;

        if(Mathf.Abs(Mathf.DeltaAngle(y, _targetY)) < 0.01f)
        {
            _moving = false;
        }

    }
}
