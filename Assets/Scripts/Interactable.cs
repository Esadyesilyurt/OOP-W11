using UnityEngine;

// Base class for everything the player can touch.
public class Interactable : MonoBehaviour
{
    [SerializeField] protected int amount = 10;

    // Shared touch code: written only once, here.
    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            Apply(player);
            Debug.Log("Energy: " + player.Energy);

            if (!player.IsAlive)
                Debug.Log("Game Over");

            Destroy(gameObject);
        }
    }

    // Children override this to say what happens.
    protected virtual void Apply(Player player)
    {
        Debug.Log("Player touched " + gameObject.name);
    }
}
