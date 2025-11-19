using Cinemachine;
using UnityEditor.Timeline.Actions;
using UnityEngine;
[ExecuteAlways]
public class TopDownCineFixer : MonoBehaviour
{
    [Header("Follow")]
    public Transform follow;
    public float height = 10f;
    public bool orthographic = true;
    public float startOrthoSize = 8f;

    void OnEnable() => Apply();
    void Update() => Apply();

    void Apply()
    {
        var vcam = GetComponent<CinemachineVirtualCamera>();
        if(!vcam) return;

        //Follow Target
        if (follow && vcam.Follow != follow) vcam.Follow = follow;
        if (vcam.LookAt != null) vcam.LookAt = null;

        //Aim : Do Nothing
        var aim = vcam.GetCinemachineComponent(CinemachineCore.Stage.Aim);
        if (aim && !(aim is CinemachineSameAsFollowTarget))
        {
            DestroyImmediate(aim);
        }

        var transposer = vcam.GetCinemachineComponent<CinemachineTransposer>();
        if (!transposer)
        {
            //Remove other body componetns Framing Transposer
            var body = vcam.GetCinemachineComponent(CinemachineCore.Stage.Body);
            if(body) DestroyImmediate(body);
            transposer = vcam.AddCinemachineComponent<CinemachineTransposer>();
        }

        transposer.m_BindingMode = CinemachineTransposer.BindingMode.WorldSpace;
        var off = transposer.m_FollowOffset;
        if (off.x != 0f || off.z != 0f || Mathf.Abs(off.y - height) > 0.001f)
            transposer.m_FollowOffset = new Vector3(0f, height, 0f);
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        //Lens
        var lens = vcam.m_Lens;
        lens.Orthographic = orthographic;
        if (orthographic && lens.OrthographicSize <= 0f) lens.OrthographicSize = startOrthoSize;
        vcam.m_Lens = lens;

    }
}
