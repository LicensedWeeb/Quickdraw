using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;


public class PlayerPowerups : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [HideInInspector] public GameObject powerupObj;
    [HideInInspector] public GameObject handBone;
    [SerializeField] private GameObject projectileSpawnPoint;

    [SerializeField] private float dynamitePropulsion = 20.0f;

    [SerializeField] private float goldenNuggetTime = 1.0f;
    private float goldenNuggetTimer = 0.0f;
    [HideInInspector] public bool isNuggetTime = false;
    [HideInInspector] public bool isLockingOn = false;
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
        if (context.started && powerupObj != null)
        {
            if (powerupObj.CompareTag("Golden Nugget"))   // Fully functional
            {
                isNuggetTime = true;
                goldenNuggetTimer = goldenNuggetTime;
                Debug.LogWarning("Nurget");

            }
            else if (powerupObj.CompareTag("Quick Draw"))
            {
                Debug.LogWarning("quick draw");
                body.AddImpulse(Vector3.Normalize(transform.forward + transform.up) * quickDrawForce * body.mass);
            }
            else if (powerupObj.CompareTag("Dash"))
            {
                Debug.LogWarning("darsh");
                body.characterController.Move(transform.forward * dashForce); // Might need to just make this 
            }
            else if (powerupObj.CompareTag("Slow Draw") && !isLockingOn)
            {
                Debug.LogWarning("lorcking on");
                isLockingOn = true;
                lockOnTimer = lockOnTime;
                return;
            }
            else if (powerupObj.CompareTag("Dynamite") && projectileSpawnPoint != null)
            {
                Debug.LogWarning("dyrnamite");
                if (handBone != null)
                    handBone.transform.DetachChildren();
                powerupObj.transform.position = projectileSpawnPoint.transform.position;
                DynamiteExplosion explosion = powerupObj.GetComponent<DynamiteExplosion>();
                
                Rigidbody body = powerupObj.GetComponent<Rigidbody>();
                Collider collider = powerupObj.GetComponent<Collider>();
                
                if (body != null && collider != null && explosion != null)
                {
                    Debug.LogWarning("death to the world");

                    collider.enabled = true;
                    body.isKinematic = false;
                    body.AddForce(transform.forward * dynamitePropulsion, ForceMode.Impulse);
                    explosion.enabled = true;   // Had to add this for some reason dynamite was exploding with already given data
                    explosion.IsExploding = true;
                    explosion.explosionTimer = explosion.explosionTime;
                }
                powerupObj = null;
                return;
            }
            if (handBone != null && powerupObj != null)
            {
                Debug.LogWarning("Destroyed by something it shouldn't be");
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
        Debug.DrawRay(transform.position, RayDisplacement, Color.darkRed, 2.0f);
        if(Physics.Raycast(transform.position, RayDisplacement.normalized, out hit, RayDisplacement.magnitude) && hit.collider.gameObject.CompareTag("Player"))
        {
            PlayerMovement PlayerScript = hit.collider.gameObject.GetComponent<PlayerMovement>();   
            PlayerPowerups PlayerPowerup = hit.collider.gameObject.GetComponent<PlayerPowerups>();
            if (PlayerScript != null && PlayerPowerup != null && !PlayerPowerup.isNuggetTime)
            {
                PlayerScript.isStunned = true;
                PlayerScript.stunTimer = PlayerScript.stunTime;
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

                if (placementAhead > 0 && !cameraManager.FindPlayer(placementAhead).isLocked)
                    ShootBullet(cameraManager.FindPlayer(placementAhead).reference.transform.position);
                if (handBone != null && powerupObj != null)
                {
                    handBone.transform.DetachChildren();
                    Destroy(powerupObj);
                }
                powerupObj = null;
            }
        }
       
    }
    private void OnDestroy()
    {
        cameraManager.players.Remove(cameraManager.FindPlayer(gameObject));
    }
}
