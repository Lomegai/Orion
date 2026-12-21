using UnityEngine;

[DefaultExecutionOrder(1000)]
public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] Transform cam;
    [SerializeField] Vector2 levelCenter;
    [SerializeField] Vector2 factor = new Vector2(0.5f, 0.5f);
    [SerializeField] Vector2 offset;

    [Header("Дрейф (облака)")]
    [SerializeField] float driftSpeedX = 0f;   // юнитов в секунду, минус = влево
    [SerializeField] float loopWidth = 0f;     // ширина одной плитки в юнитах; 0 = без зацикливания

    void Awake()
    {
        if (cam == null) cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        Vector2 c = cam.position;
        Vector2 pos = levelCenter + (c - levelCenter) * factor + offset;

        float drift = driftSpeedX * Time.time;
        if (loopWidth > 0f) drift = Mathf.Repeat(drift, loopWidth);
        pos.x += drift;

        transform.position = new Vector3(pos.x, pos.y, transform.position.z);
    }
}