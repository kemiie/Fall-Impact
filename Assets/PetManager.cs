
using System.Collections.Generic;
using UnityEngine;

public class PetManager : MonoBehaviour
{
    public static PetManager Instance { get; private set; }

    [System.Serializable]
    public class PetPrefabEntry
    {
        public string petName;
        public GameObject prefab;
    }

    [Header("Owned Pets")]
    public List<string> petNames = new List<string>();
    public List<int> petRarities = new List<int>();

    [Header("Equipped Pets")]
    public List<int> equippedPetIndices = new List<int>();
    public int maxEquippedPets = 5;

    [Header("Pet Prefabs")]
    public List<PetPrefabEntry> petPrefabs =
        new List<PetPrefabEntry>();

    public GameObject fallbackPetPrefab;

    [Header("Player")]
    public Transform player;

    [Header("Pet Following")]
    public float followDistance = 2.5f;
    public float followSpeed = 6f;

    [Header("Pet Audio")]
    public AudioSource audioSource;
    public AudioClip petObtainedSound;

    [Header("Passive Money")]
    public double unclaimedCoins = 0;

    private List<GameObject> spawnedPets =
        new List<GameObject>();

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
        FindPlayer();
        EquipBestPets();
    }

    private void FindPlayer()
    {
        if (player != null)
            return;

        GameObject found =
            GameObject.FindGameObjectWithTag("Player");

        if (found != null)
            player = found.transform;

        if (player == null)
            Debug.LogWarning("[PETS] Player not found!");
    }

    private void Update()
    {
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
    // FIX LISTS
    // =========================

    private void FixLists()
    {
        while (petRarities.Count < petNames.Count)
            petRarities.Add(3);

        while (petRarities.Count > petNames.Count)
            petRarities.RemoveAt(petRarities.Count - 1);
    }

    // =========================
    // FIND PET PREFAB
    // =========================

    private GameObject GetPetPrefab(string petName)
    {
        foreach (PetPrefabEntry entry in petPrefabs)
        {
            if (entry != null &&
                entry.petName == petName &&
                entry.prefab != null)
            {
                return entry.prefab;
            }
        }

        if (fallbackPetPrefab != null)
            return fallbackPetPrefab;

        Debug.LogWarning(
            "[PETS] Missing prefab for " + petName
        );

        return null;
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

        if (QuestManager.Instance != null)
            QuestManager.Instance.CollectPet();

        if (audioSource != null &&
            petObtainedSound != null)
        {
            audioSource.PlayOneShot(petObtainedSound);
        }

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
            equippedPetIndices.Add(sortedIndices[i]);

        SpawnEquippedPets();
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
            FindPlayer();

            if (player == null)
                return;
        }

        foreach (int index in equippedPetIndices)
        {
            if (index < 0 || index >= petNames.Count)
                continue;

            GameObject prefab =
                GetPetPrefab(petNames[index]);

            if (prefab == null)
                continue;

            float angle =
                spawnedPets.Count * 60f;

            Vector3 spawnOffset = new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                0f,
                Mathf.Sin(angle * Mathf.Deg2Rad)
            ) * followDistance;

            GameObject newPet = Instantiate(
                prefab,
                player.position + spawnOffset,
                Quaternion.identity
            );

            spawnedPets.Add(newPet);
        }

        Debug.Log(
            "[PETS] Spawned " + spawnedPets.Count + " pets!"
        );
    }

    // =========================
    // CIRCULAR PET FOLLOWING
    // =========================

    private void UpdatePetFollowing()
    {
        if (player == null)
            return;

        int count = spawnedPets.Count;

        for (int i = 0; i < count; i++)
        {
            if (spawnedPets[i] == null)
                continue;

            float angle =
                i * (360f / count);

            Vector3 offset = new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                0f,
                Mathf.Sin(angle * Mathf.Deg2Rad)
            );

            Vector3 target =
                player.position + offset * followDistance;

            target.y = player.position.y;

            Transform pet = spawnedPets[i].transform;

            pet.position = Vector3.Lerp(
                pet.position,
                target,
                followSpeed * Time.deltaTime
            );

            Vector3 direction =
                player.position - pet.position;

            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion rotation =
                    Quaternion.LookRotation(direction);

                pet.rotation = Quaternion.Slerp(
                    pet.rotation,
                    rotation,
                    followSpeed * Time.deltaTime
                );
            }
        }
    }

    // =========================
    // PASSIVE MONEY
    // =========================

    public int GetCoinsPerMinute()
    {
        FixLists();

        int total = 0;

        for (int i = 0; i < petNames.Count; i++)
            total += GetPetIncome(petRarities[i]);

        return total;
    }

    public int GetClaimableCoins()
    {
        return Mathf.FloorToInt((float)unclaimedCoins);
    }

    public void ClaimCoins()
    {
        int reward = GetClaimableCoins();

        if (reward <= 0 || MoneySystem.Instance == null)
            return;

        MoneySystem.Instance.money += reward;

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
            result += "+" + GetPetIncome(petRarities[i]);
            result += " COINS PER MIN\n\n";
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