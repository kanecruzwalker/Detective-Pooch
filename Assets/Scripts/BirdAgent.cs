using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BirdAgent : MonoBehaviour
{

    //Animation Addition
    [Header("Move")]
    public Transform perch;
    public float speed = 2.2f;
    public float arriveDistance = 0.05f;
    public float turnLerp = 8f;

    [Header("Anim")]
    public Animator anim;
    int _isFlyingHash = Animator.StringToHash("IsFlying");
    int _doSitHash = Animator.StringToHash("DoSit");

    public bool Arrived { get; private set; }

    public event Action<BirdAgent> OnArrived;
    //Animation Addition
    
    
    [Header("Movement")]
    public float flySpeed = 3f;
    public float approachHeight = 0.5f; // small arc
    public float turnSharpness = 6f;

    [Header("Visual")]
    public Animator animator;           //optional (Idle/Fly)
    public string flyBool = "IsFlying"; //set true while flying

    [Header("Collision")]
    public bool disableCollisionsOnPerch = true;

    Transform _perch;
    bool _perched;
    
    public void FlyToPerch(Vector3 startPos, Transform perch)
    {
        _perch = perch;
        _perched = false;
        transform.position = startPos;
        if (animator) animator.SetBool(flyBool, true);
        StartCoroutine(FlyRoutine());
    }

    IEnumerator FlyRoutine()
    {
        var t = 0f;
        var start = transform.position;
        var end = _perch.position;

        // simple arc using a parabola-ish offset

        while (true)
        {
            t += Time.deltaTime * flySpeed / Mathf.Max(0.1f, Vector3.Distance(start, end));
            float eased = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));

            Vector3 mid = Vector3.Lerp(start, end, eased);
            mid.y += Mathf.Sin(eased * Mathf.PI) * approachHeight;  //arc

            //face movement dir
            Vector3 dir = (mid - transform.position);
            if(dir.sqrMagnitude > 0.0001f)
            {
                Quaternion look = Quaternion.LookRotation(dir.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-turnSharpness * Time.deltaTime));

            }
            transform.position = mid;

            if (Vector3.Distance(mid, end) < 0.02f) break;
            yield return null;
        }

        //Snap to perch, face perch forward 
        transform.position = _perch.position;
        transform.rotation = _perch.rotation;
        _perched = true;

        if (disableCollisionsOnPerch)
        {
            var col = GetComponent<Collider>();
            if (col) col.enabled = false;
        }

        if (animator) animator.SetBool(flyBool, false);
    }

    //Animation Adition
     void Awake()
    {
        if (!anim) anim = GetComponent<Animator>();
        anim.SetBool(_isFlyingHash, true); // start in Fly
    }

     void Update()
    {
        if (Arrived || !perch) return;

        //Move toward perch
        Vector3 to = perch.position - transform.position;
        float dist = to.magnitude;
        if(dist <= arriveDistance)
        {
            Arrived = true;
            anim.SetBool(_isFlyingHash, false); // Fly -> Idle
            OnArrived?.Invoke(this);
            return;
        }

        Vector3 dir = to.normalized;
        transform.position += dir * speed * Time.deltaTime;

        //Face travel direction (optional)
        if(dir.sqrMagnitude > 0.0001f)
        {
            Quaternion target = Quaternion.LookRotation(dir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, 1f - Mathf.Exp(-turnLerp * Time.deltaTime));
        }
    }

    public void SitNow()
    {
        //Only trigger sit if we're not flying anymore
        if (!Arrived) return;       //guarantee: sit after arrival
        anim.SetTrigger(_doSitHash); //idle -> sit
    }
}
