using UnityEngine;

// Increases the player's energy.
public class Fruit : Interactable
{
    [SerializeField] private string fruitName = "Apple";

    private Collectible collectible;

    void Start()
    {
        collectible = new Collectible(fruitName, amount);
    }

    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.Energy += collectible.Points;
    }
}
