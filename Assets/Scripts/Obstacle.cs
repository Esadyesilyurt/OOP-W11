using UnityEngine;

// Decreases the player's energy on touch.
public class Obstacle : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.Energy -= damage;
            Debug.Log("Hit! Energy: " + player.Energy);

            if (!player.IsAlive)
                Debug.Log("Game Over");
        }
    }
}
