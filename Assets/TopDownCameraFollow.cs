using UnityEngine;

public class TopDownCameraFollow : MonoBehaviour
{

    [Header("Target")]
    public Transform target;        //Player transform

    [Header("Position")]
    public float height = 12f;          //Y height above XZ plane
    public Vector3 worldOffset;         //Extra XZ offset if desired
    public bool lockYToHeight = true;   //Keep camera at fixed height

    [Header("Smoothing")]
    [Tooltip("Higher = snappier follow. Uses framerate-independent exp-lerp.")]
    public float followSharpness = 8f;

    [Header("Lookahead (optional)")]
    [Tooltip("Small push in movement direction (0 = off).")]
    public float lookaheadDistance = 0f;
    [Tooltip("How fast lookahead reacts to direction changes.")]
    public float lookaheadSharpness = 10f;

    [Header("Dead Zone (optional)")]
    [Tooltip("Radius around camera where target can move without moving camera.")]
    public float deadZoneRadius = 0f;

    [Header("Rotation")]
    [Tooltip("Lock rotation to look straight down. Uncheck to keep your own roatation.")]
    public bool lockRotationDown = true;

    Vector3 _lastTargetPos;
    
    
    void Start()
    {
        if(target) _lastTargetPos = transform.position;
    }

    private void LateUpdate()
    {
        if (!target) return;

        //Compute desired planar position
        Vector3 targetPos = target.position;

        //Lookahead on XZ (optional)
        Vector3 delta = targetPos - _lastTargetPos;
        _lastTargetPos = targetPos;
        Vector3 planarMove = new Vector3(delta.x, 0f, delta.z);
        Vector3 ahead = planarMove.sqrMagnitude > 0.000001f
            ? planarMove.normalized * lookaheadDistance : Vector3.zero;

        //Desired camera pos (XZ follows target; Y fixed or preserved)
        Vector3 desired = new Vector3(targetPos.x, transform.position.y, targetPos.z) + worldOffset + ahead;
        if (lockYToHeight) desired.y = height;


        //Dead zone (planar)
        Vector3 planarCam = new Vector3(transform.position.x, desired.y, transform.position.z);
        Vector3 toDesiredXZ = new Vector3(desired.x - planarCam.x, 0f, desired.z - planarCam.z);
        if(deadZoneRadius > 0f && toDesiredXZ.magnitude < deadZoneRadius)
        {
            desired.x = planarCam.x;
            desired.z = planarCam.z;
        }

        //Smoothly move camera (exp-lerp)
        float t = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, t);

        //Optional: Lock rotation to straight down top down view
        if (lockRotationDown)
        {
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        //Optional: if you want smooth lookahead easing instead of instant
        //lookaheadDistance = Mathf.Lerp(lookaheadDistance, targetSpeedBaseValue, (1-Mathf.Exp(-lookaheadSharpness *Time.deltaTime)));


    }
}
 