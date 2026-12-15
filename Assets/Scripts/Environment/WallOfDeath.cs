using System;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WallOfDeath : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
    [SerializeField] private GameObject objective;
    [SerializeField] private AnimationCurve MovementMult;
    private Vector3 StartLoc;
    [SerializeField] private GameObject DisabledPoint;
    CameraManager camManager;

    [SerializeField] private float[] DebugRatios;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartLoc = transform.position;
        if(DisabledPoint == null && objective != null)
        {
            DisabledPoint = objective;
        }
        camManager = GameObject.Find("CameraManager").GetComponent<CameraManager>();
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        if (objective != null)
        {
            transform.position += transform.forward * movementSpeed * MovementMult.Evaluate((StartLoc - transform.position).sqrMagnitude / (StartLoc - objective.transform.position).sqrMagnitude) * Time.deltaTime;
        }
        else
        {
            transform.position += transform.forward * movementSpeed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && DisabledPoint != null)
        {
            other.gameObject.transform.position = DisabledPoint.transform.position;
            PlayerMovement playerMovement = other.gameObject.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.characterController.enabled = false;
                playerMovement.model.SetActive(false);
            }

            if(camManager != null)
            {
                CameraManager.player deadPlayer = camManager.FindPlayer(other.gameObject);
                CameraManager.player swappingPlayer = deadPlayer;
                if (deadPlayer.reference != null)
                {
                    for(int i = 0; i < camManager.players.Count; ++i)
                    {
                        if (camManager.players[i].placement == deadPlayer.placement)
                        {
                            deadPlayer.isLocked = true; // Locks player placement
                            deadPlayer.isDead = true;
                            camManager.players[i] = deadPlayer;
                        }   // Checks if current player comes after dead player to replace them in placement
                        else if(deadPlayer.placement > camManager.players[i].placement && !camManager.players[i].isDead)
                        {
                            swappingPlayer = camManager.players[i];
                        }

                    }
                    if(swappingPlayer.reference != deadPlayer.reference)
                    {
                        int placementSwap = deadPlayer.placement;
                        deadPlayer.placement = swappingPlayer.placement;
                        swappingPlayer.placement = placementSwap;
                        camManager.players[swappingPlayer.placement - 1] = swappingPlayer;
                        camManager.players[deadPlayer.placement - 1] = deadPlayer;
                    }
                    bool IsGameEnd = true;
                    for(int i = 0; i < camManager.players.Count; ++i)
                    {
                        if(!camManager.players[i].isDead)
                        {
                            IsGameEnd = false;
                        }
                    }
                    if(IsGameEnd)
                    {
                        SceneManager.LoadScene("MainMenu");
                    }
                }
            }
            //Destroy(other.gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        for (int i = 0; i < DebugRatios.Length; ++i)
        {
            Gizmos.DrawSphere((objective.transform.position - StartLoc) * DebugRatios[i] + StartLoc, 1.0f);
        }
    }
}
