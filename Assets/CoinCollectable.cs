using UnityEngine;

public class CoinCollectible : MonoBehaviour
{
    public int coinValue = 10;

    private bool collected = false;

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

        // Also works if the Player tag is on a parent.
        Transform player = other;

        while (player != null &&
               !player.CompareTag("Player"))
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

        Destroy(gameObject);
    }
}