using UnityEngine;

public class PlayerAnimationInput : MonoBehaviour
{
    PlayerMovement playerMovement;
    PlayerPowerups playerPowerups;
    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        playerPowerups = GetComponent<PlayerPowerups>();
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerMovement != null && animator != null)
        {
            animator.SetBool("isGrounded", playerMovement.isGrounded());
            animator.SetBool("isSliding", playerMovement.isSliding);

            if (playerMovement.Input.x < 0)
            {
                float movement = playerMovement.Input.x * -1;
                playerMovement.model.transform.rotation = Quaternion.Euler(0, -90, 0);
                animator.SetFloat("movement", movement);
            }
            else
            {
                playerMovement.model.transform.rotation = Quaternion.Euler(0, 90, 0);
                animator.SetFloat("movement", playerMovement.Input.x);
            }  
            if(playerPowerups != null)
            {
                if(playerPowerups.powerupObj != null)
                    animator.SetBool("hasDash", playerPowerups.powerupObj.CompareTag("Dash"));
                else
                    animator.SetBool("hasDash", false);

                animator.SetBool("isGoldenNuggetTime", playerPowerups.isNuggetTime);
            }
        }
    }
}
