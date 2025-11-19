
using UnityEngine;
[RequireComponent(typeof(Collider))]

public class RopeBallGrabbable : MonoBehaviour, IGrabbable
{

    [Header("Grab/Drop")]
    public bool setColliderTriggerWhenCarried = true;
    public Transform biteAnchor;
    public bool useBiteAnchor = true;

    [Header("Optional Physics")]
    public bool makeKinematicWhenGrabbed = true;

    public bool IsGrabbed { get; private set; }

    Rigidbody _rb;
    Collider _col;
    Transform _prevParent;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _col = GetComponent<Collider>();
    }

    public bool CanGrab(Transform byWho) => true;

    public void OnGrab(Transform mouthsocket)
    {
        if (!mouthsocket) return;
        IsGrabbed = true;
        _prevParent = transform.parent;

        if(_rb && makeKinematicWhenGrabbed)
        {
            _rb.isKinematic = true;
            _rb.detectCollisions = false;
            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _rb.useGravity = false;
        }

        if (_col && setColliderTriggerWhenCarried)
        {
            _col.isTrigger = true;
        }

        if(useBiteAnchor && biteAnchor)
        {
            Quaternion rotDelta = mouthsocket.rotation * Quaternion.Inverse(biteAnchor.rotation);
            transform.rotation = rotDelta * transform.rotation;
            Vector3 posDelta = mouthsocket.position - biteAnchor.position;
            transform.position += posDelta;
            transform.SetParent(mouthsocket, worldPositionStays: true);
        }
        else
        {
            transform.SetParent(mouthsocket, worldPositionStays: false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }
    }

    public void OnDrop()
    {
        IsGrabbed = false;
        transform.SetParent(_prevParent);

        if (_rb && makeKinematicWhenGrabbed)
        {
            _rb.isKinematic = false;
            _rb.detectCollisions = true;
            _rb.useGravity = true;
        }

        if (_col && setColliderTriggerWhenCarried)
            _col.isTrigger = false;
    }
}
