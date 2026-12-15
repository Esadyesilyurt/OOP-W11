// Decreases the player's energy.
public class Obstacle : Interactable
{
    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.Energy -= amount;
    }
}
