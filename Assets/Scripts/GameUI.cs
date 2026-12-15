using UnityEngine;

// Shows the player's info and the result on the screen.
public class GameUI : MonoBehaviour
{
    private Player player;
    private GameManager gameManager;

    void Start()
    {
        player = FindObjectOfType<Player>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 30), player.GetInfo());

        if (!player.IsAlive)
            GUI.Label(new Rect(10, 40, 300, 30), "GAME OVER");
        else if (gameManager.IsWin)
            GUI.Label(new Rect(10, 40, 300, 30), "YOU WIN!");
    }
}
