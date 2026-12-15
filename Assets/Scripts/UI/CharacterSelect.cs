using TMPro;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static PlayerMovement;
public class CharacterSelect : MonoBehaviour
{
    private CameraManager camManager;
    private GameplayHud gameplayHud;

    [Header("Character Select")]
    public GameObject CurrentPlayer;
    [SerializeField] private int playerNum;
    [SerializeField] private GameObject[] characterModels;
    [SerializeField] private GameObject selectUI;
    [SerializeField] private PlayerPointers[] playerPointers;
    [SerializeField] private GameObject waitForPlayerObj;
    [SerializeField] private GameObject SelectPrompt;

    [Header("Ready Players")]
    [SerializeField] private TextMeshProUGUI playerCountTxt;
    [SerializeField] private Image nextBtn;
    [SerializeField] private Sprite[] nextBtnSprites;

    [Header("Skin Select")]
    public int currentSkin;
    private int selectedCharacter = -1;
    [SerializeField] private TextMeshProUGUI skinNameTxt;
    [SerializeField] private Skins[] characterSkins;

    private void Start()
    {
        camManager = GameObject.Find("CameraManager").GetComponent<CameraManager>();
        gameplayHud = GameObject.Find("GameplayUI").GetComponent<GameplayHud>();
        Time.timeScale = 0f;
        nextBtn.sprite = nextBtnSprites[0];
    }

    private void Update()
    {
        if (CurrentPlayer == null)
        {
            CurrentPlayer = camManager.players[playerNum].reference;
        }
        else
        {
            waitForPlayerObj.SetActive(false);
        }

        playerCountTxt.text = playerNum + "/" + camManager.players.Count;
    }

    public void CowGirl()
    {
        SpawnPrefab(0);
        selectedCharacter = 0;
        currentSkin = 0;
        UpdateSkinName();
        UpdatePointer();
        CurrentPlayer.GetComponent<PlayerMovement>().SelectedCharacter = "Cowgirl";
    }

    public void Outlaw()
    {
        SpawnPrefab(1);
        selectedCharacter = 1;
        currentSkin = 0;
        UpdateSkinName();
        UpdatePointer();
        CurrentPlayer.GetComponent<PlayerMovement>().SelectedCharacter = "Outlaw";
    }

    public void Prospector()
    {
        SpawnPrefab(2);
        selectedCharacter = 2;
        currentSkin = 0;
        UpdateSkinName();
        UpdatePointer();
        CurrentPlayer.GetComponent<PlayerMovement>().SelectedCharacter = "Prospector";
    }

    public void Barkeeper()
    {
        SpawnPrefab(3);
        selectedCharacter = 3;
        currentSkin = 0;
        UpdateSkinName();
        UpdatePointer();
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

    void UpdatePointer()
    {
        for (int i = 0; i < playerPointers.Length; i++)
        {
            playerPointers[i].pointers[playerNum].SetActive(false);
        }

        playerPointers[selectedCharacter].pointers[playerNum].SetActive(true);
    }

    public void NextPlayer()
    {
        if (camManager.players.Count > 0 && selectedCharacter != -1)
        {
            SelectPrompt.SetActive(false);

            if (playerNum < camManager.players.Count)
            {
                gameplayHud.addPlayer(CurrentPlayer);
                playerNum++;               

                if (playerNum >= camManager.players.Count)
                {
                    nextBtn.sprite = nextBtnSprites[1];
                }
                else
                {
                    CurrentPlayer = camManager.players[playerNum].reference;
                    nextBtn.sprite = nextBtnSprites[0];
                    selectedCharacter = -1;
                }
            }
            else
            {
                Time.timeScale = 1f;
                selectUI.SetActive(false);
            }
        }
        else
        {
            SelectPrompt.SetActive(true);
        }
    }

    public void NextSkin()
    {
        if (currentSkin > 2)
        {
            currentSkin = 0;
            UpdateSkinName();            
        }
        else
        {
            currentSkin++;
            UpdateSkinName();
        }

        CurrentPlayer.GetComponent<PlayerMovement>().model.GetComponent<Animator>().SetInteger("CurrentSkin", currentSkin);
    }

    public void PreviousSkin()
    {
        if (currentSkin < 1)
        {
            currentSkin = 3;
            UpdateSkinName();
        }
        else
        {
            currentSkin--;
            UpdateSkinName();
        }

        CurrentPlayer.GetComponent<PlayerMovement>().model.GetComponent<Animator>().SetInteger("CurrentSkin", currentSkin);
    }

    private void UpdateSkinName()
    {
        skinNameTxt.text = characterSkins[selectedCharacter].name[currentSkin];
    }

    [System.Serializable]
    public struct Skins
    {
        public string[] name;
    }

    [System.Serializable]
    public struct PlayerPointers
    {
        public GameObject[] pointers;
    }
}
