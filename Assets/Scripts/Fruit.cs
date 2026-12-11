using UnityEngine;

// Increases the player's energy, then disappears.
public class Fruit : MonoBehaviour
{
    [SerializeField] private string fruitName = "Apple";
    [SerializeField] private int points = 15;

    private Collectible collectible;

    void Start()
    {
        collectible = new Collectible(fruitName, points);
    }

    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.Energy += collectible.Points;
            Debug.Log(collectible.Name + " eaten! Energy: " + player.Energy);
            Destroy(gameObject);
        }
    }
}
