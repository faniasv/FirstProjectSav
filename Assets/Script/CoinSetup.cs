using UnityEngine;

public class CoinSetup : MonoBehaviour
{
    void Start()
    {
        ResetPosition();
        ChangeSize();
        ShowStatus();
    }

    void ResetPosition()
    {
        transform.position = new Vector3(-5f, 0f, 0f);
    }

    void ChangeSize()
    {
        transform.localScale = new Vector3(0.3f, 0.3f, 1f);
    }

    void ShowStatus()
    {
        Debug.Log("Coin siap di posisi " + transform.position);
    }
}
