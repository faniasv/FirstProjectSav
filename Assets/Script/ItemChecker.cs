using UnityEngine;

public class ItemChecker : MonoBehaviour
{
    void Start()
    {
        GetItemValue("Coin");
        GetItemValue("Gem");
        GetItemValue("Heart");
        GetItemValue("Rock");

    }

    void GetItemValue(string itemName)
    {
        switch (itemName)
        {
            case "Coin":
                Debug.Log("Coin: +10 poin");
                break;
            case "Gem":
                Debug.Log("Gem: +50 poin");
                break;
            case "Heart":
                Debug.Log("Heart: +1 nyawa");
                break;
            default:
                Debug.Log("Item tidak dikenali: " + itemName);
                break;
        }
    }
}
