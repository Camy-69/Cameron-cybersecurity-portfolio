using UnityEngine;

// Returns the player to a configured point after falling below the level.
public class Respawn : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform respawnPoint;

    private void Update()
    {
        if (player.position.y <= -10f)
        {
            player.position = respawnPoint.position;
        }
    }
}
