using System.Collections.Generic;
using UnityEngine;

public class PetManager : MonoBehaviour
{
    public static PetManager Instance { get; private set; }

    [Header("Owned Pets")]
    public List<string> petNames = new List<string>();
    public List<int> petRarities = new List<int>();

    [Header("Equipped Pets")]
    public List<int> equippedPetIndices = new List<int>();
    public int maxEquippedPets = 5;

    [Header("Pet Following")]
    public Transform player;
    public List<GameObject> petPrefabs = new List<GameObject>();

    private List<GameObject> spawnedPets =
        new List<GameObject>();

    [Header("Pet Formation")]
    public float followDistance = 3f;
    public float petSpacing = 1.5f;
    public float followSpeed = 5f;

    [Header("Pet Audio")]
    public AudioSource audioSource;
    public AudioClip petObtainedSound;

    [Header("Passive Money")]
    public double unclaimedCoins = 0;

    private float uiTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        FixLists();
    }

    private void Start()
    {
        // Automatically find player if not assigned.
        if (player == null)
        {
            GameObject foundPlayer =
                GameObject.FindGameObjectWithTag("Player");

            if (foundPlayer != null)
                player = foundPlayer.transform;
        }

        EquipBestPets();
    }

    private void Update()
    {
        // ALL owned pets generate passive money.
        unclaimedCoins +=
            GetCoinsPerMinute() * Time.deltaTime / 60.0;

        uiTimer += Time.deltaTime;

        if (uiTimer >= 1f)
        {
            uiTimer = 0f;

            if (InventoryManager.Instance != null)
                InventoryManager.Instance.UpdateIncomeUI();
        }
    }

    private void LateUpdate()
    {
        UpdatePetFollowing();
    }

    // =========================
    // FIX PET LISTS
    // =========================

    private void FixLists()
    {
        while (petRarities.Count < petNames.Count)
            petRarities.Add(3);

        while (petRarities.Count > petNames.Count)
            petRarities.RemoveAt(petRarities.Count - 1);
    }

    // =========================
    // ADD PET
    // =========================

    public void AddPet(string petName, int rarity)
    {
        FixLists();

        petNames.Add(petName);
        petRarities.Add(rarity);

        Debug.Log("[PETS] Collected " + petName);

        // Update pet collection quest.
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.CollectPet();
        }

        // Play pet collection sound.
        if (audioSource != null && petObtainedSound != null)
        {
            audioSource.PlayOneShot(petObtainedSound);
        }

        // Automatically equip strongest pets.
        EquipBestPets();

        UpdateAllUI();
    }

    // =========================
    // EQUIP BEST PETS
    // =========================

    public void EquipBestPets()
    {
        FixLists();

        equippedPetIndices.Clear();

        List<int> sortedIndices = new List<int>();

        for (int i = 0; i < petNames.Count; i++)
            sortedIndices.Add(i);

        sortedIndices.Sort((a, b) =>
        {
            int result =
                petRarities[b].CompareTo(petRarities[a]);

            if (result != 0)
                return result;

            return b.CompareTo(a);
        });

        int amount = Mathf.Min(
            maxEquippedPets,
            sortedIndices.Count
        );

        for (int i = 0; i < amount; i++)
        {
            equippedPetIndices.Add(sortedIndices[i]);
        }

        SpawnEquippedPets();

        Debug.Log("[PETS] Equipped " + amount + " best pets!");
    }

    // =========================
    // SPAWN PETS
    // =========================

    private void SpawnEquippedPets()
    {
        foreach (GameObject pet in spawnedPets)
        {
            if (pet != null)
                Destroy(pet);
        }

        spawnedPets.Clear();

        if (player == null)
        {
            Debug.LogWarning("[PETS] Player is missing!");
            return;
        }

        foreach (int index in equippedPetIndices)
        {
            if (index < 0 || index >= petNames.Count)
                continue;

            int rarity = petRarities[index];

            // Prefab order:
            // 0 = Common
            // 1 = Rare
            // 2 = Epic
            // 3 = Legendary
            // 4 = Mythical

            int prefabIndex = rarity - 3;

            if (prefabIndex < 0 ||
                prefabIndex >= petPrefabs.Count)
                continue;

            GameObject prefab = petPrefabs[prefabIndex];

            if (prefab == null)
                continue;

            GameObject newPet = Instantiate(
                prefab,
                player.position,
                Quaternion.identity
            );

            spawnedPets.Add(newPet);
        }
    }

    // =========================
    // PET FOLLOWING
    // =========================

    private void UpdatePetFollowing()
    {
        if (player == null)
            return;

        int petCount = spawnedPets.Count;

        for (int i = 0; i < petCount; i++)
        {
            if (spawnedPets[i] == null)
                continue;

            // Spread pets evenly behind the player.
            float horizontalOffset =
                (i - (petCount - 1) / 2f) * petSpacing;

            Vector3 target =
                player.position
                - player.forward * followDistance
                + player.right * horizontalOffset;

            // Keep pets at player's height.
            target.y = player.position.y;

            Transform petTransform =
                spawnedPets[i].transform;

            petTransform.position = Vector3.Lerp(
                petTransform.position,
                target,
                followSpeed * Time.deltaTime
            );

            // Smoothly rotate pets towards the player.
            Vector3 direction =
                player.position - petTransform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(direction);

                petTransform.rotation =
                    Quaternion.Slerp(
                        petTransform.rotation,
                        targetRotation,
                        followSpeed * Time.deltaTime
                    );
            }
        }
    }

    // =========================
    // PASSIVE INCOME
    // =========================

    public int GetCoinsPerMinute()
    {
        FixLists();

        int total = 0;

        for (int i = 0; i < petNames.Count; i++)
        {
            switch (petRarities[i])
            {
                case 3: total += 3; break;
                case 4: total += 5; break;
                case 5: total += 10; break;
                case 6: total += 20; break;
                case 7: total += 30; break;
            }
        }

        return total;
    }

    public int GetClaimableCoins()
    {
        return Mathf.FloorToInt((float)unclaimedCoins);
    }

    public void ClaimCoins()
    {
        int reward = GetClaimableCoins();

        if (reward <= 0)
            return;

        if (MoneySystem.Instance == null)
            return;

        MoneySystem.Instance.money += reward;

        CharacterRewardBoard board =
            FindFirstObjectByType<CharacterRewardBoard>();

        if (board != null)
            board.UpdateCoinText();

        unclaimedCoins -= reward;

        UpdateAllUI();

        Debug.Log("[PETS] Claimed " + reward + " coins!");
    }

    // =========================
    // PET RARITIES
    // =========================

    public string GetRarityName(int rarity)
    {
        switch (rarity)
        {
            case 3: return "COMMON";
            case 4: return "RARE";
            case 5: return "EPIC";
            case 6: return "LEGENDARY";
            case 7: return "MYTHICAL";
            default: return "UNKNOWN";
        }
    }

    public int GetPetIncome(int rarity)
    {
        switch (rarity)
        {
            case 3: return 3;
            case 4: return 5;
            case 5: return 10;
            case 6: return 20;
            case 7: return 30;
            default: return 0;
        }
    }

    // =========================
    // PET COLLECTION DISPLAY
    // =========================

    public string GetPetCollectionText()
    {
        FixLists();

        if (petNames.Count == 0)
            return "YOUR COMPANIONS\n\nNo pets collected yet!";

        string result = "YOUR COMPANIONS\n\n";

        for (int i = 0; i < petNames.Count; i++)
        {
            result += petNames[i] + "\n";
            result += GetRarityName(petRarities[i]) + "\n";
            result += "+" + GetPetIncome(petRarities[i]) +
                " COINS PER MIN\n\n";
        }

        return result;
    }

    // =========================
    // UPDATE UI
    // =========================

    public void UpdateAllUI()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.UpdateInventoryUI();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}