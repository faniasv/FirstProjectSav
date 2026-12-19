using UnityEngine;

public class KeyDetector : MonoBehaviour
{ 
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Spasi BARU DITEKAN");
        }


    }
}
