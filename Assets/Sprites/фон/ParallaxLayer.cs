using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] Transform cam;
    [SerializeField] Vector2 levelCenter;
    [SerializeField] Vector2 factor = new Vector2(0.5f, 0.5f);
    [SerializeField] Vector2 offset;       // постоянный сдвиг слоя в юнитах
    [SerializeField] Vector2 driftSpeed;   // медленный дрейф в юнитах в секунду (0 = выключен)

    void Awake()
    {
        if (cam == null) cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        Vector2 c = cam.position;
        Vector2 pos = levelCenter + (c - levelCenter) * factor + offset + driftSpeed * Time.time;
        transform.position = new Vector3(pos.x, pos.y, transform.position.z);
    }
}