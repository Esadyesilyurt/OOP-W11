using UnityEngine;

// Abstract base class for everything the player can touch.
public abstract class Interactable : MonoBehaviour, IDescribable
{
    [SerializeField] protected int amount = 10;

    // Shared touch code: written only once, here.
    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            Apply(player);
            Debug.Log("Touched " + GetInfo() + " | " + player.GetInfo());
            Destroy(gameObject);
        }
    }

    // Every child must say what happens on touch.
    protected abstract void Apply(Player player);

    // Children can change this text.
    public virtual string GetInfo()
    {
        return gameObject.name;
    }
}
