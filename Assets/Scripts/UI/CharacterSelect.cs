using Unity.Multiplayer.PlayMode;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class CharacterSelect : MonoBehaviour
{
    private CameraManager camManager;

    public GameObject CurrentPlayer;
    [SerializeField] private int playerNum;
    [SerializeField] private GameObject[] characterModels;
    [SerializeField] private TMP_Text nextBtn;
    [SerializeField] private GameObject selectUI;

    private void Start()
    {
        camManager = GameObject.Find("CameraManager").GetComponent<CameraManager>();
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (CurrentPlayer == null)
        {
            CurrentPlayer = camManager.players[playerNum].reference;
        }
    }

    public void CowGirl()
    {
        SpawnPrefab(0);
        CurrentPlayer.GetComponent<PlayerMovement>().SelectedCharacter = "Cowgirl";
    }

    public void Outlaw()
    {
        SpawnPrefab(1);
        CurrentPlayer.GetComponent<PlayerMovement>().SelectedCharacter = "Outlaw";
    }

    public void Prospector()
    {
        SpawnPrefab(2);
        CurrentPlayer.GetComponent<PlayerMovement>().SelectedCharacter = "Prospector";
    }

    public void Barkeeper()
    {
        SpawnPrefab(3);
        CurrentPlayer.GetComponent<PlayerMovement>().SelectedCharacter = "Barkeeper";
    }

    void SpawnPrefab(int passedInt)
    {
        Destroy(CurrentPlayer.GetComponent<PlayerMovement>().model);
        CurrentPlayer.GetComponent<PlayerMovement>().model = Instantiate(characterModels[passedInt]);
        CurrentPlayer.GetComponent<PlayerMovement>().model.transform.parent = CurrentPlayer.transform;
        CurrentPlayer.GetComponent<PlayerMovement>().model.transform.position = CurrentPlayer.GetComponent<PlayerMovement>().modelPos.position;
        CurrentPlayer.GetComponent<PlayerMovement>().grappleLineRenderer = CurrentPlayer.GetComponent<PlayerMovement>().model.GetComponent<LineRenderer>();
        CurrentPlayer.GetComponent<PlayerAnimationInput>().animator = CurrentPlayer.GetComponent<PlayerMovement>().model.GetComponent<Animator>();
    }

    public void NextPlayer()
    {
        if (camManager.players.Count > 0)
        {
            if (playerNum < camManager.players.Count)
            {
                playerNum++;

                if (playerNum >= camManager.players.Count)
                {
                    nextBtn.text = "Start";
                }
                else
                {
                    CurrentPlayer = camManager.players[playerNum].reference;
                }
            }
            else
            {
                Time.timeScale = 1f;
                selectUI.SetActive(false);
                
            }
        }
    }
}
