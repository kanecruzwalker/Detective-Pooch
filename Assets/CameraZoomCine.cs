
using UnityEngine;
using Cinemachine;

public class CameraZoomCine : MonoBehaviour
{

    public CinemachineVirtualCamera vcam;

    [Header("Orbit")]
    [Range(20f, 89f)] public float pitchDegrees = 65f;
    public float minDistance = 4f;
    public float maxDistance = 15f;
    public float zoomSpeed = 0.1f;
    public float lerpSpeed = 10f;

    float _distance = 8f;

    CinemachineTransposer _transposer;

    void Awake()
    {
        if(!vcam) vcam = GetComponent<CinemachineVirtualCamera>();
        _transposer = vcam ? vcam.GetCinemachineComponent<CinemachineTransposer>() : null;

        if (vcam) vcam.transform.rotation = Quaternion.Euler(pitchDegrees, 0f, 0f);

        if (_transposer)
        {
            Vector3 off = _transposer.m_FollowOffset;
            _distance = Mathf.Clamp(Mathf.Sqrt(off.y * off.y + off.z * off.z), minDistance, maxDistance);
        }
    }

     void Update()
    {
        if(!_transposer) return;

        //reed wheel input system or legacy
        float wheel = 0f;
        if(UnityEngine.InputSystem.Mouse.current != null)
        {
            wheel = UnityEngine.InputSystem.Mouse.current.scroll.ReadValue().y;
        }
        else
        {
            wheel = Input.GetAxis("Mouse ScrollWheel") * 120f; 

        }

        if (Mathf.Abs(wheel) > 0.001f)
        {
            _distance = Mathf.Clamp(_distance - wheel * zoomSpeed, minDistance, maxDistance);
        }

        float p = Mathf.Deg2Rad * pitchDegrees;
        float y = Mathf.Sin(p) * _distance;
        float z = -Mathf.Cos(p) * _distance;

        Vector3 targetOffset = new Vector3(0f, y, z);
        _transposer.m_FollowOffset = Vector3.Lerp(_transposer.m_FollowOffset, targetOffset, 1f - Mathf.Exp(-lerpSpeed * Time.deltaTime));


    }

}
