using Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRigController : MonoBehaviour
{
    [Header("Targets")]
    public Transform player;    //player root (hips/ches)
    public CinemachineVirtualCamera vcam; // vcam (body: framing transposer)

    [Header("Top-Down Pose")]
    public float worldY = 10f;
    public Vector3 followOffsetXZ = Vector3.zero;
    public bool faceStraightDown = true;
    public float downTilt = 90f;

    [Header("Orthographic Zoom")]
    public bool forceOrthographic = true ;
    public float zoomSpeed = 8f;
    public float minOrthoSize = 4f;
    public float maxOrthoSize = 18f;
    public float startOrthoSize = 8f;

    Transform followAnchor;

    void Awake()
    {
        if(!player || !vcam)
        {
            Debug.LogError("[CameraRigController] Assign Player and VCam");
            enabled = false;
            return;
        }

        //Anchor that follows XZ but not Y (or smoothed Y)
        followAnchor = new GameObject("TopDownFollowAnchor").transform;
        followAnchor.position = new Vector3(player.position.x, worldY, player.position.z) + followOffsetXZ;
        followAnchor.rotation = Quaternion.identity;

        vcam.Follow = followAnchor;
        vcam.LookAt = null;

        if (forceOrthographic)
        {
            var lens = vcam.m_Lens;
            lens.Orthographic = true;
            lens.OrthographicSize = Mathf.Clamp(startOrthoSize, minOrthoSize, maxOrthoSize);
            vcam.m_Lens = lens;
        }

        var ft = vcam.GetCinemachineComponent<CinemachineFramingTransposer>();
        if (ft) { ft.m_XDamping = 0f; ft.m_YDamping = 0f; ft.m_ZDamping = 0f; }

        var t = vcam.GetCinemachineComponent<CinemachineTransposer>();
        if(t) { t.m_XDamping = 0f; t.m_YDamping = 0f; t.m_ZDamping = 0f; }

        //aim straight down
        if (faceStraightDown) SetDownRotation();

    }

    void LateUpdate()
    {
        if (!player) return;

        //Copy XZ from player & controler Y
        Vector3 p = player.position + followOffsetXZ;
        followAnchor.position = new Vector3(p.x, worldY, p.z);

        HandleZoom();

        if (faceStraightDown) SetDownRotation();
   
    }

    void SetDownRotation()
    {
        var camTransform = vcam.transform;
        var e = camTransform.eulerAngles;
        e.x = downTilt;
        e.y = 0f;
        e.z = 0f;
        camTransform.eulerAngles = e;
    }



    void HandleZoom()
    {
        float scroll = 0f;
        if (Mouse.current != null) scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) < 0.01f) return;


        var lens = vcam.m_Lens;
        if(!lens.Orthographic) return;

        float delta = -scroll * zoomSpeed * Time.deltaTime;
        lens.OrthographicSize = Mathf.Clamp(lens.OrthographicSize + delta, minOrthoSize, maxOrthoSize);
        vcam.m_Lens = lens;
    }

}
