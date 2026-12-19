using UnityEngine;

public class ShopChecker : MonoBehaviour
{
    void Start()
    {
        EnterShop(50, 15);
        EnterShop(50, 5);
        EnterShop(0, 20);

    }

    void EnterShop(int health, int coins)
    {
        if (health > 0)
        {
            if (coins >= 10) {
                Debug.Log("Belanja berhasil!");
            }
            else
            {
                Debug.Log("Coin tidak cukup.");
            }
        }
        else
        {
            Debug.Log("Player sudah kalah, toko tutup");
        }
    }
}
