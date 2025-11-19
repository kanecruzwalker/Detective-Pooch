
using UnityEngine;

public class RopePullController : MonoBehaviour
{
    [Header("Refs")]
    public Transform topAnchor;
    public RopeBallGrabbable ball;
    public MemoryGameManager memoryGame;

    [Header("Rope Geometry")]
    public float slackLength = 1.2f;
    public float tightLength = 1.6f;
    public int ropeSegments = 12;

    [Header("Pull Detection")]
    public float requiredHoldSeconds = 0.4f;
    public bool oneShot = true;

    [Header("Visual Sag")]
    public float maxSag = 0.25f;

    [Header("Lock After Pull")]
    public bool lockStraight = true;
    public bool disableBallGrabbableAfterPull = true;

    LineRenderer _lr;
    float _holdTimer = 0f;
    bool _fired = false;

     void Awake()
    {
        _lr = GetComponent<LineRenderer>();
        if(_lr.positionCount != ropeSegments) _lr.positionCount = ropeSegments;
    }

    void Update()
    {
        if (!topAnchor || !ball) return;

        Vector3 A = topAnchor.position;
        Vector3 B = ball.transform.position;

        //1 Draw rope (slack -> tight blend)
        float dist = Vector3.Distance(A, B);
        float tTight = Mathf.InverseLerp(slackLength, tightLength, dist); //0 slack, 1 tight
        DrawRope(A, B, tTight);

        //2 Pull detection
        if (_fired && oneShot) return;

        bool pulling = (dist >= tightLength) && ball.IsGrabbed;
        _holdTimer = pulling ? _holdTimer + Time.deltaTime : 0f;

        if(_holdTimer >= requiredHoldSeconds)
        {
            _fired = true;
            //start the game
            if (memoryGame && memoryGame.CanStart)
                memoryGame.BeginFromRope();

            if (lockStraight) 
            {
                //snap to straight
                DrawRope(A, B, 1f);
            }

            if (disableBallGrabbableAfterPull)
            {
                var col = ball.GetComponent<Collider>();
                if (col) col.enabled = false;
                //optionally also disable script:
                //ball.enabled = false;
            }
        }
    }

    void DrawRope(Vector3 A, Vector3 B, float tTight)
    {
        //tTight = 0 -> slack curve with sag; 1 -> straight segment
        for(int i = 0; i < ropeSegments; i++)
        {
            float u = (i / (float)(ropeSegments - 1)); // 0..1
            Vector3 p = Vector3.Lerp(A, B, u);

            //Apply some vertical sag (parabolic) that fades out as it tightens
            float sagFactor = -1f - tTight;
            if(sagFactor > 0f)
            {
                //Parabola centered at u=0.5
                float parabola = 4f * u * (1f - u); // 0 at ends, 1 at middle
                p.y -= parabola * maxSag * sagFactor;
            }

            _lr.SetPosition(i, p);
        }
    }
}
