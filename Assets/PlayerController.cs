using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]

public class PlayerController : MonoBehaviour
{

    //SFX
    [Header("SFX")]
    public AudioSource audioSource;
    public AudioClip sfxStepWalk;
    public AudioClip sfxStepRun;
    public AudioClip sfxJump;
    public AudioClip sfxLand;
    [Tooltip("Seconds between steps at base speed (movement_speed).")]
    public float stepIntervalWalk = 0.5f;
    public float stepIntervalRn = 0.35f;
    [Tooltip("Random pitch variation for steps.")]
    public float stepPitchJitter = 0.07f;


    [Tooltip("Minimal downaward speed to count as atrue 'landing' thump")]
    public float landMinDownSpeed = 1.5f;

    float stepTimer = 0f;
    float prevVy = 0f;

    void PlayOneShot(AudioClip clip, float pitchJitter = 0f)
    {
        if (!audioSource || !clip) return;
        float original = audioSource.pitch;
        if (pitchJitter > 0f) audioSource.pitch = 1f + UnityEngine.Random.Range(-pitchJitter, pitchJitter);
        audioSource.PlayOneShot(clip);
        audioSource.pitch = original;
    }

    void PlayStep(bool running)
    {
        PlayOneShot(running ? sfxStepRun : sfxStepWalk, stepPitchJitter);
    }





    //-----------  INPUTS ----------
    [Header("Input")]
    //Moving
    public InputAction MoveAction;          //Movement (Vector2: x = left/right, y = forward/back)
    public float movement_speed = 5f;       //Horizontal speed m/s XZ plane
    //Jumping
    public InputAction JumpAction;          //(button)
    public float jumpForce = 5f;            //Vertical velocity for jump


    //SMOOTHING / LERP
    [Header("Smoothing")]
    [Tooltip("How quickly horizontal velocity matches target on ground (higher = snappier).")]
    public float moveSharpnessGround = 10f;
    [Tooltip("How quickly horizontal velocity matches target in air (lower = floatier).")]
    public float moveSharpnessAir = 4f;
    [Tooltip("How quickly the character rotates toward the move direction.")]
    public float turnSharpness = 12f;
    [Tooltip("Optional camera for camera-relative input. Leave null for world-relative.")]
    public Transform cam;


    //----------  GROUNDING  ----------
    [Header("Grounding")]
    public LayerMask groundMask = ~0;           //identifying layers that cound as ground
    public float groundExtraPadding = 0.05f;    //buffer to avoid false negatives

    //----------  COMPONENTS ----------
    Rigidbody rb;                   //Physics body to control       
    CapsuleCollider capsule;        //Used for feet position for gound checks


    //----------  STATE  ----------
    bool jumpQueued;                                            //Set on JumpAction.performed
    Action<InputAction.CallbackContext> jumpPerformedHandler;   //Stored delegate to unsubscribe correctly
    bool jumpConsumed;      //set true right after we jump; reset when we land
    bool wasGrounded;       // to detect landing transition


    //Sprinting
    [Header("Sprint")]
    [Tooltip("Multiplier applied to movement_speed while sprinting.")]
    public float sprintMultiplier = 1.6f;

    [Tooltip("If assigned, we read this action; otherwise LefShift is used.")]
    public InputAction SprintAction;

    [Tooltip("Cap the stored sprint energy (seconds). Set 0 for uncapped.")]
    public float sprintEnergyCap = 0f;

    [Tooltip("If true, sprint drains only while moving.")]
    public bool drainedOnlyWhenMoving = true;

    [Tooltip("Optional minimal input magnitude to count as 'moving'")]
    public float movingThreashold = 0.05f;

    public float SprintSecondsRemaining { get; private set; } = 0f;
    public bool IsSprinting { get; private set; }

    public System.Action<float> OnSprintEnergyChanged; // notify HUD




    //LIFECYCLE: Setup component and physics defaults
     void Awake() 
    {
        if (!audioSource) audioSource = GetComponent<AudioSource>();
        
        //Caching required components 
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        //defaults for physics-driven capsule
        //-Freeze X/Z rotations so it doenst tip over on contact
        //-Interpolate for smoother visuals when camera follows
        //-Continuous CCD to reduce tunneling through thin colliders
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationY;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        //Make sure Rigidbody is set up for physics-driven motion
        //Use Gravity = ture, Is Kinematic = false (inspector settings)
    } 
    
    //Enable input and hook jump event when object becomes active
    void OnEnable() 
    {
        //Actions must already be bound in Inspector through Input Actions asset
        MoveAction.Enable();
        JumpAction.Enable();

        if (SprintAction != null) SprintAction.Enable();

        jumpPerformedHandler = _ => { jumpQueued = true; };
        JumpAction.performed += jumpPerformedHandler;
    }

    //Cleanly disable input and unhook event when object is disabled/destoryed
     void OnDisable() {
        MoveAction.Disable();
        JumpAction.performed -= jumpPerformedHandler;
        JumpAction.Disable();

        if(SprintAction != null) SprintAction.Disable();
    } 


    // Update is called once per frame
    //Physics Tick: movmeent and jump are applied here
    


    void FixedUpdate()
    {
        
        //1) Read movment input each physics tick (Normalized by Input System if using 2D vector)
        Vector2 move = MoveAction.ReadValue<Vector2>();


        //Camera relative basis on XZ plane
        Vector3 fwd = Vector3.forward;
        Vector3 right = Vector3.right;
        if (cam)
        {
            fwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        }

        //Convert input to world XZ direction (normalized so diagonals arent faster)
        Vector3 inputDir = (right * move.x + fwd * move.y);
        if (inputDir.sqrMagnitude > 1f) inputDir.Normalize();


        // Sprint : read sprint key (ususes SprintAction if assigned, otherwise Shift Keys) 
        bool sprintHeld = false;
        if (SprintAction != null)
            sprintHeld = SprintAction.ReadValue<float>() > 0.5f;
        else
            sprintHeld = UnityEngine.InputSystem.Keyboard.current != null &&
                (UnityEngine.InputSystem.Keyboard.current.leftShiftKey.isPressed ||
                UnityEngine.InputSystem.Keyboard.current.rightShiftKey.isPressed);




        //    //Target horizontal velocity
        //    Vector3 targetXZ = inputDir * movement_speed;

        ////Current velocity Split into Horizontal / Vertical
        //Vector3 vel = rb.velocity;
        //Vector3 currentXZ = new Vector3(vel.x, 0f, vel.z);

        bool grounded = IsGrounded();

        if(grounded != wasGrounded)
        {
            Debug.Log(grounded ? "GROUND " : "AIR");
        }

        //Allowed to sprint?
        bool movingNow = inputDir.magnitude >= movingThreashold;
        bool canSprint = SprintSecondsRemaining > 0f;
        bool wantSprint = sprintHeld && canSprint && (!drainedOnlyWhenMoving || movingNow);

        float speed = movement_speed;
        if (wantSprint) speed *= sprintMultiplier;

        //Target horizontal velosity (sprint aware speed)
        Vector3 targetXZ = inputDir * speed;

        //Current velocity split into H/V
        Vector3 vel = rb.velocity;
        Vector3 currentXZ = new Vector3(vel.x, 0f, vel.z);

        //Lerp toward target velocity ()
        float sharpness = grounded ? moveSharpnessGround : moveSharpnessAir;
        float t = 1f - Mathf.Exp(-sharpness * Time.fixedDeltaTime);
        Vector3 newXZ = Vector3.Lerp(currentXZ, targetXZ, t);

        //Applying the lerped horizontal velocity
        rb.velocity = new Vector3(newXZ.x, vel.y, newXZ.z);

        //Footsteps grounded and moving 
        float horizSpeed = new Vector3(rb.velocity.x, 0f, rb.velocity.z).magnitude;
        //float horizSpeed = new Vector3(rb.velocity.x, 0f, rb.velocity.z).magnitude;

        if(grounded && movingNow && horizSpeed > 0.05f)
        {
            //pick base interval from walk/run
            float baseInterval = wantSprint ? stepIntervalRn : stepIntervalWalk;

            //scale interval by actual speed so faster movement steps faster
            float speedScale = Mathf.Clamp(movement_speed / Mathf.Max(0.05f, horizSpeed), 0.5f, 2f);
            float effectiveInterval = baseInterval * speedScale;

            stepTimer -= Time.fixedDeltaTime;
            if (stepTimer <= 0f)
            {
                PlayStep(wantSprint);
                stepTimer = effectiveInterval;
            }
            
        }
        else
        {
            stepTimer = 0f;
        }


        //Drain Sprint energy only while actually sprinting AND moving 
        IsSprinting = wantSprint && movingNow;
        if (IsSprinting)
        {
            SprintSecondsRemaining = Mathf.Max(0f, SprintSecondsRemaining - Time.fixedDeltaTime);
            OnSprintEnergyChanged?.Invoke(SprintSecondsRemaining);
        }



        //Smooth facing toward move direction
        if(newXZ.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(new Vector3(newXZ.x, 0f, newXZ.z), Vector3.up);
            float rt = 1f - Mathf.Exp(-turnSharpness * Time.fixedDeltaTime);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rt));
        }


        //Single jump gate , resets when we land 
        if(grounded && !wasGrounded)
        {
            jumpConsumed = false;       //we just landed , allow next jump

            if(prevVy < -landMinDownSpeed)
            {
                PlayOneShot(sfxLand);
            }
        }


        //3) Jump: only fire when queued AND grounded
        //-Reset small downward velocity before impulse for consisten jump height
        //-ForceMode.VelocityChange applies an instantaneous change, independt of mass
        if (jumpQueued && grounded && !jumpConsumed)
        {

            Vector3 v = rb.velocity;
            if(v.y < 0f) v.y = 0f;
            rb.velocity = v;

            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            jumpConsumed = true;
            PlayOneShot(sfxJump);
 
        }


        //For press must happen while grounded
        jumpQueued = false;
        wasGrounded = grounded;
        prevVy = rb.velocity.y;
    }


    //Ground Check
    //Use capsule bounds to compute a feet ponit
    //Physics.CheckSphere to detect any ground colliders

    readonly Collider[] _hits = new Collider[8];
    bool IsGrounded() {
        //World space AABB of the capsule
        var b = capsule.bounds;

        //Probe radisu near the capsule footprint
        float r = Mathf.Max(0.05f, capsule.radius * 0.9f);

        //Feet point: just above the bottom of the collider, centered in XZ
        Vector3 feet = new Vector3(b.center.x, b.min.y + r - 0.01f, b.center.z);

        int count = Physics.OverlapSphereNonAlloc(feet, r, _hits, groundMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            var col = _hits[i];
            if (!col) continue;

            if (col == capsule) continue;
            if (col.attachedRigidbody && col.attachedRigidbody == rb) continue;

            return true;
        }
        return false;

        //Overlap test is less fiddelity tha na ray/sphere cast for simple ground checks
        //groundMask ensures only designated layers count as ground (Set In Inspector)
        //return Physics.CheckSphere(feet, r, groundMask, QueryTriggerInteraction.Ignore);   
    }

    //Gizmos : visualize the ground probe in the Scene view
    //(select the player and enable Gizmos to see it)
    private void OnDrawGizmosSelected()
    {
        if (capsule == null) return;

        var b = capsule.bounds;
        float r = Mathf.Max(0.05f, capsule.radius * 0.9f);
        Vector3 feet = new Vector3(b.center.x, b.min.y + r - 0.01f, b.center.z);

        Gizmos.color = IsGrounded() ? Color.green : Color.red;
        Gizmos.DrawSphere(feet, r);
    }

    //Mehtod that feeding will call
    public void AddSprintEnergy(float seconds)
    {
        SprintSecondsRemaining += Mathf.Max(0f, seconds);
        if (sprintEnergyCap > 0f) SprintSecondsRemaining = Mathf.Min(SprintSecondsRemaining, sprintEnergyCap);
        OnSprintEnergyChanged?.Invoke(SprintSecondsRemaining);
    }
}


//////Working copy of WASD 
/////public class PlayerController : MonoBehaviour
//{

//    //public InputAction LeftAction;
//    public InputAction MoveAction;
//public float movement_speed = 1f;

//void OnEnable() => MoveAction.Enable();
//private void OnDisable() => MoveAction.Disable();


//// Update is called once per frame
//void Update()
//{
//    Vector2 move = MoveAction.ReadValue<Vector2>();
//    Debug.Log(move);
//    Vector3 displacement = new Vector3(move.x, 0, move.y) * movement_speed * Time.deltaTime;
//    transform.position += displacement;
//}
//}
