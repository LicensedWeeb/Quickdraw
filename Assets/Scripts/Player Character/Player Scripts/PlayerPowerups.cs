using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;


public class PlayerPowerups : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [HideInInspector] public GameObject powerupObj;
    [SerializeField] private GameObject goldenNuggetPrefab;
    [SerializeField] private GameObject quickDrawPrefab;
    [SerializeField] private GameObject dynamitePrefab;
    public GameObject slowDrawPrefab;
    [SerializeField] private GameObject dashPrefab;
    [SerializeField] private GameObject playerPrefab;
    public GameObject handBone;
    [SerializeField] private GameObject projectileSpawnPoint;

    [SerializeField] private float dynamitePropulsion = 20.0f;

    [SerializeField] private float goldenNuggetTime = 1.0f;
    private float goldenNuggetTimer = 0.0f;
    [HideInInspector] public bool isNuggetTime = false;
    bool isLockingOn;
    [SerializeField] private float lockOnTime = 1.0f;
    private float lockOnTimer = 0.0f;
    [SerializeField] private float quickDrawForce = 6.0f;
    [SerializeField] private float dashForce = 6.0f;

    PlayerMovement body;
    CameraManager cameraManager;



    void Start()
    {
        body = GetComponent<PlayerMovement>();
        cameraManager = GameObject.Find("CameraManager").GetComponent<CameraManager>();
    }

    public void UseAbility(InputAction.CallbackContext context)
    {
        if (!context.started)
            return;
        if (context.performed && powerupObj != null)
        {
            if (powerupObj == goldenNuggetPrefab)   // Fully functional
            {
                isNuggetTime = true;
                goldenNuggetTimer = goldenNuggetTime;
            }
            else if (powerupObj == quickDrawPrefab)
            {
                body.AddImpulse(Vector3.Normalize(-transform.forward - transform.up) * quickDrawForce * body.mass);
            }
            else if (powerupObj == dashPrefab)
            {
                body.AddImpulse(transform.forward * dashForce * body.mass); // Might need to just make this 
            }
            else if (powerupObj == slowDrawPrefab)
            {
                isLockingOn = true;
                lockOnTimer = lockOnTime;
                return;
            }
            else if (powerupObj == dynamitePrefab && projectileSpawnPoint != null)
            {
                if(handBone != null)
                    handBone.transform.DetachChildren();
                powerupObj.transform.position = projectileSpawnPoint.transform.position;
                
                Rigidbody body = powerupObj.GetComponent<Rigidbody>();
                Collider collider = powerupObj.GetComponent<Collider>();
                
                if (body != null && collider != null)
                {
                    collider.enabled = true;
                    body.isKinematic = false;
                    body.AddForce(transform.forward * dynamitePropulsion, ForceMode.Impulse);
                }
                powerupObj = null;
                return;
            }
            if (handBone != null && powerupObj != null)
            {
                handBone.transform.DetachChildren();
                Destroy(powerupObj);
            }
            powerupObj = null;
        }

    }

    void ShootBullet(Vector3 PlayerPos)
    {
        Vector3 RayDisplacement = PlayerPos - transform.position;
        RaycastHit hit;
        if(Physics.Raycast(transform.position, RayDisplacement.normalized, out hit, RayDisplacement.magnitude) && hit.collider.gameObject == playerPrefab)
        {
            PlayerMovement PlayerScript = hit.collider.gameObject.GetComponent<PlayerMovement>();   
            PlayerPowerups PlayerPowerup = hit.collider.gameObject.GetComponent<PlayerPowerups>();
            if (PlayerScript != null && PlayerPowerup != null && !PlayerPowerup.isNuggetTime)
            {
                PlayerScript.isStunned = true;
                PlayerScript.stunTimer = PlayerScript.stunTime;
                if (handBone != null && powerupObj != null)
                {
                    handBone.transform.DetachChildren();
                    Destroy(powerupObj);
                }
                powerupObj = null;
            }
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isNuggetTime)
        {
            if (goldenNuggetTimer > 0.0f)
            {
                goldenNuggetTimer -= Time.fixedDeltaTime;
            }
            else if (goldenNuggetTimer <= 0.0f)
            {
                isNuggetTime = false;
            }
        }
        if (isLockingOn)
        {
            if (lockOnTimer > 0.0f)
            {
                lockOnTimer -= Time.fixedDeltaTime;
            }
            else if (lockOnTimer <= 0.0f)
            {
                isLockingOn = false;    // Shouldn't work with 
                int placementAhead = cameraManager.FindPlayer(gameObject).placement - 1;
                if (placementAhead > 0)
                    ShootBullet(cameraManager.FindPlayer(placementAhead).reference.transform.position); 
            }
        }
       
    }
    private void OnDestroy()
    {
        cameraManager.players.Remove(cameraManager.FindPlayer(gameObject));
    }
}
