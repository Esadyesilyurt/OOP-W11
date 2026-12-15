using UnityEngine;

// Keeps all touchable objects in an array and checks for a win.
public class GameManager : MonoBehaviour
{
    private Interactable[] items;

    // The player wins when no fruit is left.
    public bool IsWin
    {
        get { return FindObjectsOfType<Fruit>().Length == 0; }
    }

    void Start()
    {
        items = FindObjectsOfType<Interactable>();

        // Virtual method called through an array of the base type.
        foreach (Interactable item in items)
        {
            Debug.Log(item.GetInfo());
        }
    }
}
