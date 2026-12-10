
using UnityEngine;
using UnityEngine.Audio;

public class CoinCollectible : MonoBehaviour
{
    [Header("Coin Audio")]
    public AudioSource audioSource;

    [Range(0f, 1f)]
    public float audioVolume = 1f;

    public int coinValue = 10;

    private bool collected = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogError("AudioSource is missing on the coin!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryCollect(other.transform);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other.transform);
    }

    private void TryCollect(Transform other)
    {
        if (collected)
            return;

        // Find Player tag, including parent objects.
        Transform player = other;

        while (player != null && !player.CompareTag("Player"))
        {
            player = player.parent;
        }

        if (player == null)
            return;

        if (MoneySystem.Instance == null)
        {
            Debug.LogError("MoneySystem is missing!");
            return;
        }

        collected = true;

        MoneySystem.Instance.money += coinValue;

        Debug.Log("COIN COLLECTED! +" + coinValue);
        audioSource.Play();

        Destroy(gameObject,1);
    }
}
