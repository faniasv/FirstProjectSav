using UnityEngine;

public class ScoreCalculator : MonoBehaviour
{
    void Start()
    {
        int coins = 5;
        int total = CalculateScore(coins, 10);
        Debug.Log("Total skor: " + total);

        float damage = CalculateDamage(20f, 1.5f);
        Debug.Log("Damage: " + damage);

        bool alive = IsAlive(0);
        Debug.Log("Masih hidup? " + alive);
    }

   int CalculateScore(int coins, int pointsPerCoin)
   {
        return coins * pointsPerCoin;
   }

   float CalculateDamage(float baseDamage, float multiplier)
   {
        return baseDamage * multiplier;
   }

   bool IsAlive(int health)
   {
        return health > 0;
   }

}
