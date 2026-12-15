using TMPro;
using UnityEngine;

public class GameplayHud : MonoBehaviour
{
    private CameraManager camManager;
    [SerializeField] private HudElement[] hudElements;
    [SerializeField] private int playerNum;

    private void Start()
    {
        camManager = GameObject.Find("CameraManager").GetComponent<CameraManager>();
    }

    void Update()
    {
        for (int i = 0; i < hudElements.Length; i++)
        {
            if (hudElements[i].playerRef != null)
            {
                for (int j = 0; j < camManager.players.Count; j++)
                {
                    if (camManager.players[j].reference == hudElements[i].playerRef)
                    {
                        if (camManager.players[j].isDead == true)
                        {
                            hudElements[i].deathUI.SetActive(true);
                        }
                    }
                }
            }
        }
    }

    public void addPlayer(GameObject passedPlayer)
    {
        Debug.Log("adding a player");
        hudElements[playerNum].playerRef = passedPlayer;
        hudElements[playerNum].hudObj.SetActive(true);
        playerNum++;
    }

    [System.Serializable]
    public struct HudElement
    {
        public GameObject hudObj;
        public GameObject deathUI;
        public GameObject playerRef;
    }
}
