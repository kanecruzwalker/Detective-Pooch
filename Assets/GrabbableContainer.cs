using UnityEngine;

public class GrabbableContainer : MonoBehaviour, IGrabbable
{

    [Header("State")]
    public bool hasWater = false;


    [Header("Water Visual")]
    public GameObject waterVisual;  //assign WaterVisual child
    [Tooltip("Local Y position when empty vs full, for simple height animation.")]
    public float waterYEmpty = -0.03f;
    public float waterYFull = 0.03f;
    public float fillLerpSpeed = 12f;  //how snappy the height animation is



    [Header("Carry Pose (fallback if no anchor)")]
    [Tooltip("Where the bucket sits relative to the mouth socket while carried.")]
    public Vector3 holdLocalPosition = new Vector3(0f, -0.05f, 0.35f);
    public Vector3 holdLocalEuler = Vector3.zero;

    [Header("Bite Anchor (optional, more precise)")]
    [Tooltip("If assigned, this point on the bucket will snap to the mouth socket (position + rotation).")]
    public Transform biteAnchor;
    public bool useBiteAnchor = true;


    [Header("Collision While Carried")]
    [Tooltip("Set collider to trigger when carried (good extra safety).")]
    public bool setColliderTriggerWhenCarried = true;

    Rigidbody _rb;
    Collider _col;
    Transform _prevParent;

    //internal visual state
    float _targetWaterY;
    Transform _waterT;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _col = GetComponent<Collider>();

        if (waterVisual) 
        {
            _waterT = waterVisual.transform;
            waterVisual.SetActive(hasWater);
            _targetWaterY = hasWater ? waterYFull : waterYEmpty;
            SetWaterLocalY(_targetWaterY, instant: true);
        }
        if (!_rb) Debug.LogWarning("[GrabbableContainer] Missing Rigidbody.");
        if (!_col) Debug.LogWarning("[GrabbableContainer] Missing Collider.");
    }


    public void SetWater(bool full)
    {
        hasWater = full;
        if (waterVisual)
        {
            waterVisual.SetActive(full);
            _targetWaterY = full ? waterYFull : waterYEmpty;
        }
    }

    //Partil fill support later
    public void SetFill01(float t)
    {
        t = Mathf.Clamp01(t);
        hasWater = t > 0.01f;
        if (waterVisual)
        {
            waterVisual.SetActive(hasWater);
            _targetWaterY =  Mathf.Lerp(waterYEmpty, waterYFull, t);
        }
    }

    void SetWaterLocalY(float y , bool instant)
    {
        if (!_waterT) return;
        var lp = _waterT.localPosition;
        lp.y = y;
        _waterT.localPosition = lp;
    }

    void Update()
    {
        //Animate water height
        if (_waterT)
        {
            float currentY = _waterT.localPosition.y;
            float nextY = Mathf.Lerp(currentY, _targetWaterY, 1f - Mathf.Exp(-fillLerpSpeed * Time.deltaTime));
            SetWaterLocalY(nextY, instant: true);
        }
    }

    public bool CanGrab(Transform byWho) => true;

    public void OnGrab(Transform mouthSocket)
    {
        
        if(!mouthSocket) return;
        
        _prevParent = transform.parent;
        //transform.SetParent(mouthSocket, worldPositionStays:  false);

        //Place it slighly in front of the mouth so it wont overlap the capsule
        //transform.localPosition = holdLocalPosition;
        //transform.localRotation = Quaternion.Euler(holdLocalEuler);

        if (_rb) 
        {
            _rb.isKinematic = true;
            _rb.detectCollisions = false;  // Important : stops pushing the player
            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _rb.useGravity = false;
        } 

        if(_col && setColliderTriggerWhenCarried)
        {
            _col.isTrigger = true;
        }

        if(useBiteAnchor && biteAnchor != null)
        {
            //we want bite anchor to match mouth socket
            //compute the transform delta needed 
            //biteAnchor == mouthsocket
            //1 rotate object so biteAnchor rotation matches mouth 
            Quaternion rotDelta = mouthSocket.rotation * Quaternion.Inverse(biteAnchor.rotation);
            transform.rotation = rotDelta * transform.rotation;


            //2 move object so biteAnchor position matches mouth
            Vector3 posDelta = mouthSocket.position - biteAnchor.position;
            transform.position += posDelta;

            //3 Parent to mouth (preserve the exact pose we just set )
            transform.SetParent(mouthSocket, worldPositionStays: true);

        }
        else
        {
            //Falllback : simple local offset relative to mouth
            transform.SetParent(mouthSocket, worldPositionStays: false);
            transform.localPosition = holdLocalPosition;
            transform.localRotation = Quaternion.Euler(holdLocalEuler);
        }
        //keep collider enabled so it can dump/overlap if desired, disable it causes issues
    }
    
    public void OnDrop()
    {
        transform.SetParent(_prevParent);


        if (_rb) 
        {
            _rb.isKinematic = false;
            _rb.detectCollisions = true;
            _rb.useGravity = true;
        } 

        if(_col && setColliderTriggerWhenCarried)
        {
            _col.isTrigger = false;
        }
    }
}
