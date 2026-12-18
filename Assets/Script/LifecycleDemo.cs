using UnityEngine;

public class LifecycleDemo : MonoBehaviour
{
    int frameCount = 0;
    void Awake()
    {
        Debug.Log("Awake dipanggil!");
    }
    void Start()
    {
        Debug.Log("Start dipanggil!");
    }
    void Update()
    {
        frameCount++;
        Debug.Log("Update frame ke-" + frameCount);
    }
}
