using UnityEngine;

public class CameraFollowAnchor : MonoBehaviour
{
    [Header("Target")]
    public Transform target; //player root

    [Header("Height/Smoothing")]
    public float fixedY = 1.5f;     //camera "ground" height to track 
    public float smoothTime = 0.08f;//XZ smoothing

    Vector3 _vel;

    void Awake() { if (target) transform.rotation = Quaternion.identity; }
    void LateUpdate()
    {
        if (!target) return;

        //copy xz from player keep Y fixed 
        Vector3 goal = new Vector3(target.position.x, fixedY, target.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, goal, ref _vel, smoothTime);
    }
}
