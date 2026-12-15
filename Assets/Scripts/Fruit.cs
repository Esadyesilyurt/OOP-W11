using UnityEngine;

// Increases the player's energy and score.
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
        player.Energy += collectible.Points;
        player.Score += collectible.Points;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + ": +" + amount + " energy";
    }
}
