using UnityEngine;

// Main character: moves with the arrow keys / WASD.
public class Player : MonoBehaviour, IDescribable
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private int maxEnergy = 100;
    [SerializeField] private int maxScore = 999;

    private int energy;
    private int score;

    // Protected value: always between 0 and maxEnergy.
    public int Energy
    {
        get { return energy; }
        set
        {
            if (value < 0)
                energy = 0;
            else if (value > maxEnergy)
                energy = maxEnergy;
            else
                energy = value;
        }
    }

    // Second guarded value: always between 0 and maxScore.
    public int Score
    {
        get { return score; }
        set
        {
            if (value < 0)
                score = 0;
            else if (value > maxScore)
                score = maxScore;
            else
                score = value;
        }
    }

    public int MaxEnergy
    {
        get { return maxEnergy; }
    }

    // Calculated property (get only).
    public bool IsAlive
    {
        get { return energy > 0; }
    }

    void Start()
    {
        Energy = maxEnergy;
        Score = 0;
    }

    void Update()
    {
        if (!IsAlive)
            return;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(x, 0, z) * speed * Time.deltaTime);
    }

    public string GetInfo()
    {
        return "Energy: " + Energy + "   Score: " + Score;
    }
}
