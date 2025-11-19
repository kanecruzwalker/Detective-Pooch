using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PlacementZone : MonoBehaviour
{

    [Header("Refs")]
    public MemoryGameManager memoryGame;
    [Tooltip("Where the ball snaps to when placed.")]
    public Transform snapPoint;

    [Header("Filters")]
    public bool requireSpecificToken = true;
    public string requireTag = "";

    [Header("Behavior")]
    public bool oneShot = true;
    public bool lockBallAfterPlace = true;
    public bool disableGrabbableAfterPlace = true;
    public AudioSource audioSource;
    public AudioClip sfxPlaced;

    bool _fired; 

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        TryPlace(other);
    }

    void OnTriggerStay(Collider other) => TryPlace(other);

    void TryPlace(Collider other)
    {
        if (_fired && oneShot) return;

        //Find the root that carries the grabbable/marker
        var root = other.attachedRigidbody ? other.attachedRigidbody.transform.root : other.transform.root;

        if (requireSpecificToken && !root.GetComponentInChildren<PlaceableToken>()) return;

        if (!string.IsNullOrEmpty(requireTag) && !root.CompareTag(requireTag)) return;

        var ropeBall = root.GetComponentInChildren<RopeBallGrabbable>();

        if (!ropeBall) return;
        if (ropeBall.IsGrabbed) return;

        PlaceObject(root, ropeBall);

        if(memoryGame && memoryGame.CanStart)
        {
            memoryGame.BeginFromRope();
        }

        _fired = true;

    }

    void PlaceObject(Transform obj, RopeBallGrabbable ropeBall)
    {
        if (!snapPoint) snapPoint = transform;

        var rb = obj.GetComponentInChildren<Rigidbody>();
        if (rb)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        obj.position = snapPoint.position;
        obj.rotation = snapPoint.rotation;

        if (lockBallAfterPlace)
        {
            if (rb) { rb.isKinematic = true; rb.detectCollisions = true; rb.useGravity = true; }
            var col = obj.GetComponentInChildren<Collider>();
            if (col) col.isTrigger = true;
        }

        if (disableGrabbableAfterPlace && ropeBall != null)
        {
            var col = ropeBall.GetComponent<Collider>();
            if (col) col.enabled = false;
            ropeBall.enabled = false;
        }

        if (audioSource && sfxPlaced) audioSource.PlayOneShot(sfxPlaced);
    }
}
