using UnityEngine;

public class TransformDemo : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Nama GameObject: " + gameObject.name);
        Debug.Log("Posisi awal: " + transform.position);

        transform.position = new Vector3(1.5f, 1f, 0f);
        Debug.Log("Posisi baru: " + transform.position);

        transform.localScale = new Vector3(0.2f, 0.2f, 1f);
    }
    void Update()
    {
        transform.Rotate(0f, 0f, 90f * Time.deltaTime);
    }
}
