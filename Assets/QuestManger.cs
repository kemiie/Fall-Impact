using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public enum ObjectiveType
    {
        CollectFragments,
        OpenChests,
        CollectPets,
        GetFiveStar,
        EarnCoins,
        SpendCoins
    }

    [Header("Quest Progress")]
    public int fragmentsCollected = 0;
    public int fragmentsRequired = 3;

    public int chestsCollected = 0;
    public int chestsRequired = 4;

    public bool firstQuestCompleted = false;
    public bool secondQuestCompleted = false;

    [Header("Current Quest")]
    public string currentQuestName;
    public string currentQuestDescription;

    public ObjectiveType currentObjective;

    public int currentProgress = 0;
    public int currentTarget = 3;

    [Header("Rewards")]
    public int sigils = 0;

    [Header("Level System")]
    public LevelSystem levelSystem;

    [Header("Shared Quest Panel")]
    public GameObject questPanel;
    public TMP_Text questText;
    public Button closeQuestButton;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip questProgressSound;
    public AudioClip questCompleteSound; 
 
    [Range(0f, 1f)]
    public float audioVolume = 1f;

    private int questStage = 0;

    private bool showingCompletion = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        ShopManager.StarPulled += OnStarPulled;
        ShopManager.CoinsSpent += OnCoinsSpent;
    }

    private void OnDisable()
    {
        ShopManager.StarPulled -= OnStarPulled;
        ShopManager.CoinsSpent -= OnCoinsSpent;
    }

    private void Start()
    {
        if (levelSystem == null)
            levelSystem = FindFirstObjectByType<LevelSystem>();

        if (questPanel != null)
            questPanel.SetActive(false);

        if (closeQuestButton != null)
            closeQuestButton.onClick.AddListener(CloseQuestPanel);

        StartCrystalQuest();
        UpdateQuestUI();
    }

    // =========================
    // FIRST QUEST
    // =========================

    private void StartCrystalQuest()
    {
        questStage = 0;

        currentQuestName = "CRYSTAL COLLECTOR";
        currentQuestDescription = "Collect 3 magical fragments";

        currentObjective = ObjectiveType.CollectFragments;

        currentProgress = fragmentsCollected;
        currentTarget = fragmentsRequired;

        Debug.Log("[QUEST] Crystal Collector started!");
    }

    // =========================
    // SECOND QUEST
    // =========================

    private void StartChestQuest()
    {
        questStage = 1;

        currentQuestName = "TREASURE HUNTER";
        currentQuestDescription = "Open 4 treasure chests";

        currentObjective = ObjectiveType.OpenChests;

        currentProgress = chestsCollected;
        currentTarget = chestsRequired;

        Debug.Log("[QUEST] Treasure Hunter started!");
    }

    // =========================
    // RANDOM QUESTS
    // =========================

    private void GenerateRandomQuest()
    {
        questStage = 2;

        int random = Random.Range(0, 6);

        currentProgress = 0;

        switch (random)
        {
            case 0:
                currentQuestName = "PET COLLECTOR";
                currentQuestDescription = "Collect 3 pets";
                currentObjective = ObjectiveType.CollectPets;
                currentTarget = 3;
                break;

            case 1:
                currentQuestName = "STAR COLLECTOR";
                currentQuestDescription = "Pull a 5-star companion";
                currentObjective = ObjectiveType.GetFiveStar;
                currentTarget = 1;
                break;

            case 2:
                currentQuestName = "RICH ADVENTURER";
                currentQuestDescription = "Earn 200 coins";
                currentObjective = ObjectiveType.EarnCoins;
                currentTarget = 200;
                break;

            case 3:
                currentQuestName = "LITTLE SHOPPER";
                currentQuestDescription = "Spend 300 coins";
                currentObjective = ObjectiveType.SpendCoins;
                currentTarget = 300;
                break;

            case 4:
                currentQuestName = "FRAGMENT FINDER";
                currentQuestDescription = "Collect 5 magical fragments";
                currentObjective = ObjectiveType.CollectFragments;
                currentTarget = 5;
                break;

            default:
                currentQuestName = "TREASURE ADDICT";
                currentQuestDescription = "Open 5 treasure chests";
                currentObjective = ObjectiveType.OpenChests;
                currentTarget = 5;
                break;
        }

        Debug.Log("[QUEST] New quest: " + currentQuestName);
    }

    // =========================
    // PROGRESS FUNCTIONS
    // =========================

    public void CollectFragment()
    {
        if (questStage == 0)
            fragmentsCollected++;

        AddProgress(ObjectiveType.CollectFragments, 1);
    }

    public void CollectChest()
    {
        if (questStage == 1)
            chestsCollected++;

        AddProgress(ObjectiveType.OpenChests, 1);
    }

    public void CollectPet()
    {
        AddProgress(ObjectiveType.CollectPets, 1);
    }

    public void EarnCoins(int amount)
    {
        AddProgress(ObjectiveType.EarnCoins, amount);
    }

    private void OnCoinsSpent(int amount)
    {
        AddProgress(ObjectiveType.SpendCoins, amount);
    }

    private void OnStarPulled(int rarity)
    {
        if (rarity == 5)
            AddProgress(ObjectiveType.GetFiveStar, 1);
    }

    private void AddProgress(ObjectiveType type, int amount)
    {
        if (amount <= 0)
            return;

        if (currentObjective != type)
            return;

        currentProgress = Mathf.Min(
            currentProgress + amount,
            currentTarget
        );

        Debug.Log(
            "[QUEST PROGRESS] " +
            currentQuestName + " " +
            currentProgress + "/" + currentTarget
        );

        if (currentProgress >= currentTarget)
        {
            CompleteCurrentQuest();
            return;
        }

        PlaySound(questProgressSound);

        if (questPanel != null && questPanel.activeSelf)
            UpdateQuestUI();
    }

    // =========================
    // QUEST COMPLETION
    // =========================

    private void CompleteCurrentQuest()
    {
        string completedName = currentQuestName;

        int expReward;
        int coinReward;

        if (questStage == 0)
        {
            expReward = 100;
            coinReward = 100;
        }
        else if (questStage == 1)
        {
            expReward = 150;
            coinReward = 200;
        }
        else
        {
            expReward = Random.Range(75, 201);
            coinReward = Random.Range(50, 151);
        }

        bool earnedSigil = false;

        if (questStage >= 1 &&
            Random.Range(0, 100) < 30)
        {
            sigils++;
            earnedSigil = true;
        }

        // Give EXP.
        if (levelSystem != null)
        {
            levelSystem.AddEXP(expReward);
        }
        else
        {
            Debug.LogError("[QUEST] LevelSystem missing!");
        }

        // Give coins.
        if (MoneySystem.Instance != null)
        {
            MoneySystem.Instance.money += coinReward;
        }
        else
        {
            Debug.LogError("[QUEST] MoneySystem missing!");
        }

        // Update completion flags.
        if (questStage == 0)
            firstQuestCompleted = true;

        if (questStage == 1)
            secondQuestCompleted = true;

        // Prepare the next quest.
        if (questStage == 0)
        {
            StartChestQuest();
        }
        else
        {
            GenerateRandomQuest();
        }

        // Display the completed quest.
        ShowCompletion(
            completedName,
            expReward,
            coinReward,
            earnedSigil
        );

        PlaySound(questCompleteSound);

        Debug.Log("[QUEST COMPLETE] " + completedName);
    }

    // =========================
    // COMPLETION DISPLAY
    // =========================

    private void ShowCompletion(
        string questName,
        int exp,
        int coins,
        bool earnedSigil)
    {
        showingCompletion = true;

        if (questText != null)
        {
            string message =
                "QUEST COMPLETED!\n\n" +
                questName + "\n\n" +
                "REWARDS\n\n" +
                "+" + exp + " EXP\n" +
                "+" + coins + " COINS";

            if (earnedSigil)
                message += "\n+1 SIGIL";

            questText.text = message;
        }

        // Automatically open the existing quest panel.
        if (UIManager.Instance != null)
        {
            UIManager.Instance.OpenPanel(questPanel);
        }
        else if (questPanel != null)
        {
            questPanel.SetActive(true);

            if (CursorLock.Instance != null)
                CursorLock.Instance.UnlockCursor();
        }

        Debug.Log("[QUEST] Completion panel opened!");
    }

    // =========================
    // AUDIO
    // =========================

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    // =========================
    // SIGILS
    // =========================

    public void AddSigils(int amount)
    {
        if (amount > 0)
            sigils += amount;

        if (!showingCompletion)
            UpdateQuestUI();
    }

    public int GetSigils()
    {
        return sigils;
    }

    // =========================
    // QUEST DISPLAY
    // =========================

    public string GetQuestDisplayText()
    {
        return
            "CURRENT QUEST\n\n" +
            currentQuestName + "\n\n" +
            currentQuestDescription + "\n\n" +
            currentProgress + " / " + currentTarget +
            "\n\nSIGILS: " + sigils +
            "\n\nComplete this quest for rewards!";
    }

    public void UpdateQuestUI()
    {
        if (questText != null && !showingCompletion)
            questText.text = GetQuestDisplayText();
    }

    // =========================
    // OPEN AND CLOSE PANEL
    // =========================

    public void OpenQuestPanel()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.OpenPanel(questPanel);
        else if (questPanel != null)
            questPanel.SetActive(true);

        showingCompletion = false;

        UpdateQuestUI();
    }

    public void CloseQuestPanel()
    {
        // After closing, the next opening shows the new quest.
        showingCompletion = false;

        UpdateQuestUI();

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ClosePanel(questPanel);
        }
        else if (questPanel != null)
        {
            questPanel.SetActive(false);

            if (CursorLock.Instance != null)
                CursorLock.Instance.LockCursor();
        }
    }

    private void OnDestroy()
    {
        if (closeQuestButton != null)
            closeQuestButton.onClick.RemoveListener(CloseQuestPanel);

        if (Instance == this)
            Instance = null;
    }
}