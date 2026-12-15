// Fills the player's energy to the maximum.
public class Battery : Interactable
{
    protected override void Apply(Player player)
    {
        player.Energy = player.MaxEnergy;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + ": full energy";
    }
}
