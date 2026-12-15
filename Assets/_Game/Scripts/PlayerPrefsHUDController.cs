using UnityEngine;
using TMPro;

public class PlayerPrefsHUDController : MonoBehaviour
{


    // Define the keys for the PlayerPrefs as consts 
    public const string NPC1_CLICKED = "NPC1ClickedCounter";
    public const string NPC2_CLICKED = "NPC2ClickedCounter";

    public const string NPC3_CLICKED = "NPC3ClickedCounter";


    public const string PLAYER_SEEN = "PlayerSeen";

    // The one HUD that is kept alive across scenes
    private static PlayerPrefsHUDController instance;

    [SerializeField]
    private Canvas canvas;

    [SerializeField]
    private TextMeshProUGUI npc1ClickedCounterText;

    [SerializeField]
    private TextMeshProUGUI npc2ClickedCounterText;

    [SerializeField]
    private TextMeshProUGUI npc3ClickedCounterText;

    [SerializeField]
    private TextMeshProUGUI playerSeenCounterText;

    void Awake()
    {
        // Reloading the main menu creates a second HUD, so remove the new copy
        if (instance != null && instance != this)
        {
            // Deactivate first because Destroy waits until the end of the frame
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        if (canvas == null)
        {
            Debug.LogError("Canvas reference is not assigned in the inspector.");
            return;
        }

        instance = this;
        DontDestroyOnLoad(canvas.gameObject);
    }


    void Start()
    {
        if (npc1ClickedCounterText == null || npc2ClickedCounterText == null || npc3ClickedCounterText == null)
        {
            Debug.LogError("One or more TextMeshProUGUI references are not assigned in the inspector.");
            return;
        }

        UpdateNPC1ClickedCounterText();
        UpdateNPC2ClickedCounterText();
        UpdateNPC3ClickedCounterText();
        UpdatePlayerSeenCounterText();
    }



    // Update the text of the NPC clicked counters based on the values stored in PlayerPrefs 
    public void UpdateNPC1ClickedCounterText()
    {
        int npc1ClickedCount = PlayerPrefs.GetInt(NPC1_CLICKED, 0);
        npc1ClickedCounterText.text = "NPC 1 Clicked: " + npc1ClickedCount.ToString();
    }

    public void UpdateNPC2ClickedCounterText()
    {
        int npc2ClickedCount = PlayerPrefs.GetInt(NPC2_CLICKED, 0);
        npc2ClickedCounterText.text = "NPC 2 Clicked: " + npc2ClickedCount.ToString();
    }

    public void UpdateNPC3ClickedCounterText()
    {
        int npc3ClickedCount = PlayerPrefs.GetInt(NPC3_CLICKED, 0);
        npc3ClickedCounterText.text = "NPC 3 Clicked: " + npc3ClickedCount.ToString();
    }

    public void UpdatePlayerSeenCounterText()
    {
        int playerSeenCount = PlayerPrefs.GetInt(PLAYER_SEEN, 0);
        playerSeenCounterText.text = "Player Seen: " + playerSeenCount.ToString();
    }
    
    public void ClearPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
    }


    // Add 1 to the clicked counter for the specified NPC
    public void Add1ToNPC1ClickedCounter()
    {
        int currentCount = PlayerPrefs.GetInt(NPC1_CLICKED, 0);
        PlayerPrefs.SetInt(NPC1_CLICKED, currentCount + 1);
    }

    public void Add1ToNPC2ClickedCounter()
    {
        int currentCount = PlayerPrefs.GetInt(NPC2_CLICKED, 0);
        PlayerPrefs.SetInt(NPC2_CLICKED, currentCount + 1);
    }

    public void Add1ToNPC3ClickedCounter()
    {
        int currentCount = PlayerPrefs.GetInt(NPC3_CLICKED, 0);
        PlayerPrefs.SetInt(NPC3_CLICKED, currentCount + 1);
    }


    // Add 1 to the PlayerSeen counter
    public void Add1ToPlayerSeenCounter()
    {
        int currentCount = PlayerPrefs.GetInt(PLAYER_SEEN, 0);
        PlayerPrefs.SetInt(PLAYER_SEEN, currentCount + 1);
    }


   
}