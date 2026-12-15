using UnityEngine;

// Keeps all touchable objects in an array and checks for a win.
public class GameManager : MonoBehaviour
{
    [SerializeField] private Interactable[] items;

    // The player wins when no fruit is left.
    public bool IsWin
    {
        get
        {
            foreach (Interactable item in items)
            {
                if (item != null && item is Fruit)
                    return false;
            }
            return true;
        }
    }

    void Start()
    {
        // Virtual method called through an array of the base type.
        foreach (Interactable item in items)
        {
            Debug.Log(item.GetInfo());
        }
    }
}
