// Decreases the player's energy.
public class Obstacle : Interactable
{
    protected override void Apply(Player player)
    {
        player.Energy -= amount;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + ": -" + amount + " energy";
    }
}
