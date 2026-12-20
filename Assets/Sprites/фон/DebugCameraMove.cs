using UnityEngine;

public class DebugCameraMove : MonoBehaviour
{
    [SerializeField] float speed = 10f;

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        transform.position += new Vector3(x, y, 0f) * speed * Time.deltaTime;
    }
}