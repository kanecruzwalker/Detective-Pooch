
using UnityEngine;
using Cinemachine;

public class CameraJumpWiden : MonoBehaviour
{
    [Header("Refs")]
    public CinemachineVirtualCamera vcam;
    public Transform player;
    public LayerMask groundMask = ~0;

    [Header("Measure")]
    public float raycastUp = 1.5f;
    public float raycastDown = 10f;
    public float maxHeightForEffect = 2.0f;

    [Header("FOV Kick(optional)")]
    public bool useFovKick = true;
    public float baseFov = 50f;
    public float fovPerMeter = 4f;

    [Header("Distance Kick (optional)")]
    public bool useDistanceKick = false;
    public float baseDistance = 6.0f;
    public float distancePerMeter = 0.75f;

    [Header("Smoothing")]
    public float lerpSharpness = 10f;

    float _currentFov;
    float _currentDistance;
    CinemachineFramingTransposer _framing;

    void Awake()
    {
        if(!vcam) vcam = FindObjectOfType<CinemachineVirtualCamera>();
        if (!player && vcam) player = vcam.Follow;

        if (vcam)
        {
            _framing = vcam.GetCinemachineComponent<CinemachineFramingTransposer>();
            if (useFovKick) _currentFov = vcam.m_Lens.FieldOfView;
            if (useDistanceKick && _framing != null) _currentDistance = _framing.m_CameraDistance;

            if (useFovKick && Mathf.Approximately(baseFov, 0f))
                baseFov = vcam.m_Lens.FieldOfView;

            if (useDistanceKick && _framing != null && Mathf.Approximately(baseDistance, 0f))
                baseDistance = _framing.m_CameraDistance;


        }
    }

    void LateUpdate()
    {
        if (!vcam || !player) return;

        float height = GetHeightAboveGround(player.position);

        float h01 = maxHeightForEffect > 0f ? Mathf.Clamp01(height / maxHeightForEffect) : 0f;


        //Targets
        float targetFov = baseFov;
        if (useFovKick) targetFov = baseFov + fovPerMeter * h01 * maxHeightForEffect;


        float targetDist = baseDistance;
        if (useDistanceKick && _framing != null)
            targetDist = baseDistance + distancePerMeter * h01 * maxHeightForEffect;

        //Smooth toward target
        float t = 1f - Mathf.Exp(-lerpSharpness * Time.deltaTime);

        if (useFovKick)
        {
            _currentFov = Mathf.Lerp(_currentFov, targetFov, t);
            vcam.m_Lens.FieldOfView = _currentFov;
        }

        if(useDistanceKick && _framing != null)
        {
            _currentDistance = Mathf.Lerp(_currentDistance, targetDist, t);
            _framing.m_CameraDistance = _currentDistance;
        }

    }

    float GetHeightAboveGround(Vector3 origin)
    {
        Vector3 start = origin + Vector3.up * raycastUp;
        if(Physics.Raycast(start, Vector3.down, out var hit, raycastUp + raycastDown, groundMask, QueryTriggerInteraction.Ignore))
        {
            return Mathf.Max(0f, origin.y - hit.point.y);
        }
        return 0f;
    }
}
