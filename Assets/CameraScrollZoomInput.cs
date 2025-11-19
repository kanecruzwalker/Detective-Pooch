using UnityEngine;
using Cinemachine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CameraScrollZoomInput : MonoBehaviour
{
    [Header("Refs")]
    public CinemachineVirtualCamera vcam;

    [Header("Input (same pattern as PlayerController")]
    [Tooltip("Bind to <Mouse>/scroll/y (Pass Through). Positive usually  = scroll up")]
    public InputAction ZoomAction;

    [Header("Mode")]
    [Tooltip("If perspective and FramingTransposer is present, zoom by distance; otherwise use FOV. If Orthographic, uses ortho size automatically")]
    public bool useDistanceWhenPerspective = true;
    public bool invertScroll = false;

    [Header("FOV (Perspective)")]
    public float minFov = 35f;
    public float maxFov = 75f;
    public float fovSensitivity = 12f;

    [Header("Distance(Framing Transposer)")]
    public float minDistance = 4f;
    public float maxDistance = 18f;
    public float distanceSensitivity = 8f;

    [Header("Orthographic Size")]
    public float minOrtho = 4f;
    public float maxOrtho = 30f;
    public float orthoSensitivity = 8f;

    [Header("Smoothing")]
    public float lerpSharpness = 10f;

    [Header("Optional")]
    public KeyCode resetKey = KeyCode.R;
    public float resetFov = 50f;
    public float resetDistance = 6f;
    public float resetOrtho = 10f;

    CinemachineFramingTransposer _framing;
    float _targetFov, _targetDistance, _targetOrtho;

    void Awake()
    {
        if(!vcam) vcam = GetComponent<CinemachineVirtualCamera>();
        _framing = vcam ? vcam.GetCinemachineComponent<CinemachineFramingTransposer>() : null;

        _targetFov = vcam ? vcam.m_Lens.FieldOfView : 50f;
        _targetDistance = _framing ? _framing.m_CameraDistance : resetDistance;
        _targetOrtho = vcam && vcam.m_Lens.Orthographic ? vcam.m_Lens.OrthographicSize : resetOrtho;

    }

    #if ENABLE_INPUT_SYSTEM
        bool _createdZoomAtRuntime = false;
    #endif



    void OnEnable()
    {
        #if ENABLE_INPUT_SYSTEM
        if (ZoomAction != null) 
        {
            ZoomAction = new InputAction(name: "Zoom", type: InputActionType.PassThrough, binding: "<Mouse>/scroll/y");
            _createdZoomAtRuntime = true;
        }
        ZoomAction.Enable();

        #endif
    }

    void OnDisable()
    {
        #if ENABLE_INPUT_SYSTEM
        if (ZoomAction != null) ZoomAction.Disable();

        if (_createdZoomAtRuntime) 
        {
            ZoomAction.Dispose();
            ZoomAction = null;
            _createdZoomAtRuntime = false;
        }
        #endif
    }

     void LateUpdate()
    {
        if (!vcam) return;

        float scroll = ReadScrollNormalize();
        if(Mathf.Abs(scroll) > 0.0001f)
        {
            float dir = invertScroll ? -1f : 1f;

            if (vcam.m_Lens.Orthographic)
            {
                _targetOrtho = Mathf.Clamp(_targetOrtho - dir * scroll * orthoSensitivity, minOrtho, maxOrtho);

            }else if (useDistanceWhenPerspective && _framing != null)
            {
                _targetDistance = Mathf.Clamp(_targetDistance - dir * scroll * distanceSensitivity, minDistance, maxDistance);

            }
            else
            {
                _targetFov = Mathf.Clamp(_targetFov - dir * scroll * fovSensitivity, minFov, maxFov);

            }

            if(resetKey != KeyCode.None && Input.GetKeyDown(resetKey))
            {
                _targetFov = Mathf.Clamp(resetFov, minFov, maxFov);
                _targetDistance = Mathf.Clamp(resetDistance, minDistance, maxDistance);
                _targetOrtho = Mathf.Clamp(resetOrtho, minOrtho, maxOrtho);
            }

            float t = 1f - Mathf.Exp(-lerpSharpness * Time.unscaledDeltaTime);

            if (vcam.m_Lens.Orthographic)
            {
                vcam.m_Lens.OrthographicSize = Mathf.Lerp(vcam.m_Lens.OrthographicSize, _targetOrtho, t);
                
            }else if (useDistanceWhenPerspective && _framing != null)
            {
                _framing.m_CameraDistance = Mathf.Lerp(_framing.m_CameraDistance, _targetDistance, t);

            }
            else
            {
                vcam.m_Lens.FieldOfView = Mathf.Lerp(vcam.m_Lens.FieldOfView, _targetFov, t);

            }

        }

    }


    float ReadScrollNormalize()
    {
        #if ENABLE_INPUT_SYSTEM

        //Prefer bounded input 
        if (ZoomAction != null)
        {
            float y = ZoomAction.ReadValue<float>();
            if (Mathf.Abs(y) > 0.0001f) return y / 120f;
        }
        #endif

        #if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetAxis("Mouse ScrollWheel");
        #else
            return 0f;
        #endif

        return Input.GetAxis("Mouse Scroll Wheel");
    }

}
