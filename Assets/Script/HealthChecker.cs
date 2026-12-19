using UnityEngine;

public class HealthChecker : MonoBehaviour
{ 
    void Start()
    {
        CheckHealth(100);
        CheckHealth(50);
        CheckHealth(10);
        CheckHealth(0);
    }

    void CheckHealth(int health)
    {
        if (health >= 70)
        {
            Debug.Log("Health " + health + ": Aman");
        }
        else if (health >= 30)
        {
            Debug.Log("Health " + health + ": Waspada");
        }
        else if (health > 0)
        {
            Debug.Log("Health " + health + ": Bahaya");
        }
        else
        {
            Debug.Log("Health " + health + ": Game Over");
        }
    }
}
