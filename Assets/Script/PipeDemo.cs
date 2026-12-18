using UnityEngine;

public class PipeDemo : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Nama GameObject: " + gameObject.name);
        Debug.Log("Posisi awal: " + transform.position);

        transform.position = new Vector3(5f, 1f, 0f);
        Debug.Log("Posisi baru: " + transform.position);

        transform.localScale = new Vector3(2f, 2f, 1f);
    }
    void Update()
    {

    }
}
