using Cinemachine;
using UnityEngine;

public class TopDownOrthoZoom : MonoBehaviour
{
    public CinemachineVirtualCamera vcam;
    public float zoomSpeed = 3f;
    public float minSize = 3f;
    public float maxSize = 15f;

    void Update()
    {
        if (!vcam) return;

        float scroll = 0f;

        if (UnityEngine.InputSystem.Mouse.current != null)
            scroll = UnityEngine.InputSystem.Mouse.current.scroll.ReadValue().y;
        else
            scroll = Input.GetAxis("Mouse ScrollWheel") * 120f;

        if(Mathf.Abs(scroll) > 0.001f)
        {
            var lens = vcam.m_Lens;
            lens.OrthographicSize = Mathf.Clamp(lens.OrthographicSize - scroll * zoomSpeed * Time.deltaTime, minSize, maxSize);
            vcam.m_Lens = lens;

        }
    }
}
