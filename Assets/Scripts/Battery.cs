// Fills the player's energy to the maximum.
public class Battery : Interactable
{
    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.Energy = player.MaxEnergy;
    }
}
