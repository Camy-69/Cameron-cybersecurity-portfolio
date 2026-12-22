using UnityEngine;

// Teleports the player to a configured destination on trigger entry.
public class Teleport : MonoBehaviour
{
    public Transform player;
    public Transform destination;
    public GameObject playerObject;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerObject.SetActive(false);
            player.position = destination.position;
            playerObject.SetActive(true);
        }
    }
}
