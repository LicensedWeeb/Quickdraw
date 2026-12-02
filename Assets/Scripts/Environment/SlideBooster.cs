using UnityEngine;

public class SlideBooster : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other != null && other.gameObject.CompareTag("Player"))
        {
            PlayerMovement playerScript = other.gameObject.GetComponent<PlayerMovement>();
            if (playerScript != null)
            {
                if(playerScript.slideTimer < playerScript.maxSlideTime)
                {
                    playerScript.slideTimer = 0.0f;
                    playerScript.currentSlideSpeed = playerScript.boostedSlideSpeed;
                }
            }
        }
    }
}
