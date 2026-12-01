using UnityEngine;

public class Pet : MonoBehaviour
{
    [Header("Pet Settings")]
    public string petName;
    public int rarity;

    [Header("Following")]
    public float followSpeed = 5f;
    public float followDistance = 2f;

    private Transform player;

    private void Start()
    {
        if (PetManager.Instance != null)
        {
            player = PetManager.Instance.player;
        }
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 targetPosition =
            player.position -
            player.forward * followDistance;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );
    }

    public void SetPlayer(Transform target)
    {
        player = target;
    }
}