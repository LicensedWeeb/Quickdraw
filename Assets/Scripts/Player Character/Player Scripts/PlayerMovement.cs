using NUnit.Framework;
using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Threading;
using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

[RequireComponent(typeof(CharacterController))]

public class PlayerMovement : MonoBehaviour
{
    //other scripts
    private CameraManager cameraManager;

    [Header("Character Select")]
    public GameObject model;
    public Transform modelPos;
    public String SelectedCharacter;

    [Header("Bullshit")]
    public Vector2 Input;
    [HideInInspector] public CharacterController characterController;
    private Vector3 direction;

    private Rigidbody rb;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float gravityMultiplier = 2f;
    [SerializeField] private float velocity = 0f;

    [Header("Jump Variables")]
    [SerializeField] private float jumpPower = 2f;

    private int numberofJumps = 0;
    [SerializeField] private int maxJumps = 2;

    [SerializeField] private float speed = 5f;

    [SerializeField] private Movement movement;

    [Header ("Slide Variables")]
    [SerializeField] private float slideSpeed = 3f;
    public float boostedSlideSpeed = 3f;
    [HideInInspector] public float currentSlideSpeed = 0.0f;

    public float maxSlideTime = 1f;
    [HideInInspector] public float slideTimer = 0f;
    [SerializeField] private float slideCooldown = 0.2f;
    private float slideCooldownTimer = 0f;

    public bool isSliding;
    public float slideYScaleMult = 0.5f;
    private float startYScale = 1f;

    [Header("Grapple Hook Variables")]
    [SerializeField] private float maxGrappleDistance = 100f;
    [SerializeField] private float grappleDelay = 10f;

    [SerializeField] private float grappleTimer = 0f;

    [SerializeField] private float maxGrappleTime = 0.1f;

    private Vector3 grapplePoint;

    public float grappleCooldown = 1f;

    private bool isGrappling;

    public LineRenderer grappleLineRenderer;

    [SerializeField] private float grappleAcceleration = 40f;
    [SerializeField] private float maxGrappleSpeed = 30f;
    [SerializeField] private float grappleStopDistance = 2f;

    [SerializeField] private Vector3 grappleVelocity;

    [Header("Stun")]
    [HideInInspector] public bool isStunned = false;
    [HideInInspector] public float stunTimer;
    public float stunTime = 1.0f;


    [Header("Physics Integration")]
    private Vector3 PhysVel = Vector3.zero;
    private Vector3 physAccel = Vector3.zero;
    private Vector3 physImpulse = Vector3.zero;
    public float mass = 2;
    private float invMass = 0;
    [SerializeField] private float dragCoeff = 0.5f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        cameraManager = GameObject.Find("CameraManager").GetComponent<CameraManager>();

        cameraManager.AddPlayer(gameObject);
        if(mass > 0)
        {
            invMass = 1/mass;
        }
        SelectedCharacter = "Cowgirl";
        startYScale = transform.localScale.y;
        currentSlideSpeed = slideSpeed;
    }
    private void Update()
    {
        
        //applyGravity();
        
    }

    void FixedUpdate()
    {
        if (!characterController.enabled)   // Impulse and accel could baloon if re-enabled
        {
            physAccel = Vector3.zero;
            physImpulse = Vector3.zero;
            return;
        }
        applyMovement();
        if (isSliding == true)
        {
            slideTimer += Time.deltaTime;

            //Needs if statement to check if player is on a slope will add when level is closer to completion
            characterController.Move(Vector3.ProjectOnPlane(direction, Vector3.up) * movement.currentSpeed * currentSlideSpeed * Time.deltaTime);

            if (slideTimer >= maxSlideTime)
            {
                isSliding = false;
                slideTimer = 0f;
                transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);
                model.transform.localScale = new Vector3(model.transform.localScale.x, model.transform.localScale.y * slideYScaleMult, model.transform.localScale.z);
                characterController.Move(transform.up * characterController.height);
                characterController.height *= 1/slideYScaleMult;
                slideCooldownTimer = slideCooldown;
                currentSlideSpeed = slideSpeed;
                
                Debug.Log("Stop Sliding");

            }
        }
        else if(slideCooldownTimer > 0.0f)
        {
            slideCooldownTimer -= Time.deltaTime;
        }

        if (isGrappling)
        {
            Vector3 direction = (grapplePoint - transform.position).normalized;

            grappleTimer += Time.fixedDeltaTime;

            // Accelerate towards grapple point
            AddAccel(direction * grappleAcceleration);

            // Limit maximum velocity
            PhysVel = Vector3.ClampMagnitude(PhysVel, maxGrappleSpeed);

            // Update grapple line
            grappleLineRenderer.SetPosition(0, transform.position);

            // Stop grappling when close enough
            if (Vector3.Distance(transform.position, grapplePoint) <= grappleStopDistance)
            {
                isGrappling = false;
                grappleLineRenderer.enabled = false;
            }

            if (grappleTimer >= maxGrappleTime)
            {
                isGrappling = false;
                grappleTimer = 0f;
                characterController.Move(grappleVelocity * Time.deltaTime);

                grappleVelocity = Vector3.Lerp(grappleVelocity, Vector3.zero, grappleDelay * Time.deltaTime);
            }


        }

        if (isStunned)
        {
            if (stunTimer > 0.0f)
            {
                stunTimer -= Time.fixedDeltaTime;
            }
            else if (stunTimer <= 0.0f)
            {
                isStunned = false;
            }
        }
        AddAccel(gravity * gravityMultiplier * transform.up);
        AddForce(PhysVel.normalized * PhysVel.magnitude * dragCoeff);
        IntegrateVel(Time.fixedDeltaTime);
    }
    public void Move(InputAction.CallbackContext context)
    {
        Input = context.ReadValue <Vector2>();
        Vector3 planeNormal = Vector3.Normalize(new Vector3(0.0f, 0.0f, 1.0f));
        direction = Vector3.ProjectOnPlane(new Vector3(Input.x, y: 0.0f, Input.y), planeNormal);

    }

    private void applyMovement()
    {
        var targetSpeed = movement.isSprinting ? movement.speed * movement.multiplier : movement.speed;
        movement.currentSpeed = Mathf.MoveTowards(movement.currentSpeed, targetSpeed, movement.acceleration * Time.deltaTime);
        
        characterController.Move(direction * movement.currentSpeed * Time.deltaTime);
    }

    private void applyGravity()
    {
        if(isGrounded() && velocity < 0f)
        {
            velocity = -1f;
        }
        else
        {
            velocity += gravity * gravityMultiplier * Time.deltaTime;
        }

        direction.y = velocity;

    }

    public void jump(InputAction.CallbackContext context)
    {
        if(isSliding == true)
        {
            return;
        }
        else
        {
            if (!context.started) return;
            if (!isGrounded() && numberofJumps >= maxJumps) return;
            if (numberofJumps == 0)
            {
                StartCoroutine(resetJumps());
            }

            numberofJumps++;

            //velocity = jumpPower;
            AddImpulse(transform.up * jumpPower * mass);
            PhysVel -= new Vector3(0, PhysVel.y, 0);
            Debug.Log("IsJumping");
        }
       
    }

    public void sprint(InputAction.CallbackContext context)
    {
        movement.isSprinting = context.started || context.performed;
    }

    public void slide(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        Debug.Log("Sliding");


        if (context.started && slideCooldownTimer <= 0.0f && !isSliding && isGrounded() && characterController.enabled)
        {
            isSliding = true;
            transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * slideYScaleMult, transform.localScale.z);
            model.transform.localScale = new Vector3(model.transform.localScale.x, model.transform.localScale.y * 1/slideYScaleMult, model.transform.localScale.z);

            characterController.height *= slideYScaleMult;
            characterController.Move(-transform.up * characterController.height*slideYScaleMult);
            characterController.Move(direction * movement.currentSpeed * slideSpeed * Time.deltaTime);
        }
 

    }

    public void grappleHook(InputAction.CallbackContext context)
    {
        if(!context.started) return;

        if (context.started && characterController.enabled)
        {
            RaycastHit hit;
            Debug.DrawRay(transform.position, (transform.forward + transform.up) * maxGrappleDistance, Color.red, 2f);
            if (Physics.Raycast(transform.position, (transform.forward + transform.up), out hit, maxGrappleDistance))
            {
                isGrappling = true;
                grapplePoint = hit.point;
                grappleLineRenderer.enabled = true;
                grappleLineRenderer.SetPosition(1, grapplePoint);
            }
        }
       
    }

    void IntegrateVel(float DeltaTime)
      {
           PhysVel += physImpulse * invMass;

          Vector3 NewDisp = Vector3.zero;

          PhysVel += physAccel * DeltaTime;
          NewDisp = PhysVel * DeltaTime;

          NewDisp = new Vector3(NewDisp.x, NewDisp.y, 0.0f).normalized * NewDisp.magnitude;

          //Debug.Log(Vector3.Dot(PhysVel, transform.up));

          characterController.Move(NewDisp);

          if (isGrounded())
          {
              PhysVel = Vector3.zero; // cancels out all velocity after hitting the ground 
          }

          physAccel = Vector3.zero;
          physImpulse = Vector3.zero;
      }
      public void AddAccel(Vector3 Accel)
      {
          physAccel += Accel;
      }
      public void AddForce(Vector3 Force)
      {
          physAccel += Force*invMass;
      }
      public void AddImpulse(Vector3 Impulse)
      {
          physImpulse += Impulse;
      }
    private IEnumerator resetJumps()
    {
        yield return new WaitUntil(() => !isGrounded());
        yield return new WaitUntil(() => isGrounded());

        numberofJumps = 0;
    }

    void Abilitys()
    {
        switch(SelectedCharacter)
        {
            case "Cowgirl":
                CowgirlAbility();
                break;
            case "Outlaw":
                OutlawAbility();
                break;
            case "Prospector":
                ProspectorAbility();
                break;
            case "Barkeeper":
                BarkeeperAbility();
                break;
        }
    }
    void CowgirlAbility()
    {

    }
    void OutlawAbility()
    {

    }
    void ProspectorAbility()
    {

    }
    void BarkeeperAbility()
    {

    }


    public bool isGrounded() => characterController.isGrounded;

    [Serializable]
    public struct Movement
    {
        public float speed;
        public float multiplier;
        public float acceleration;
        public bool isSprinting;
        public float currentSpeed;

    }

}


