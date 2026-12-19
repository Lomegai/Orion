using UnityEngine;

[DefaultExecutionOrder(110)] // после хвоста
public class TailStrand : MonoBehaviour
{
    [SerializeField] float length = 0.4f;                // от точки крепления до кончика, в юнитах
    [SerializeField] Vector2 spriteAxis = Vector2.down;  // куда прядь нарисована от точки крепления (в самой картинке)
    [SerializeField] Vector2 gravity = new Vector2(0f, -8f);
    [SerializeField, Range(0.8f, 1f)] float damping = 0.95f;
    [SerializeField, Range(0f, 1f)] float stiffness = 0.1f;
    [SerializeField] float windInfluence = 1f;

    Vector2 tip, prevTip, restLocalDir;
    float lastDt = 1f / 60f;

    void Start()
    {
        Vector2 worldAxis = ((Vector2)transform.TransformDirection(spriteAxis)).normalized;
        restLocalDir = ((Vector2)transform.parent.InverseTransformDirection(worldAxis)).normalized;
        tip = prevTip = (Vector2)transform.position + worldAxis * length;
    }

    void LateUpdate()
    {
        if (Time.deltaTime <= 0f) return;
        float dt = Mathf.Clamp(Time.deltaTime, 0.0001f, 1f / 30f);

        Vector2 root = transform.position;
        Vector2 restDir = ((Vector2)transform.parent.TransformDirection(restLocalDir)).normalized;

        float damp = Mathf.Pow(damping, dt * 60f);
        float stiff = 1f - Mathf.Pow(1f - stiffness, dt * 60f);

        Vector2 vel = (tip - prevTip) * (damp * dt / lastDt);
        Vector2 wind = Wind.Sample(tip, Time.time) * windInfluence;
        prevTip = tip;
        tip += vel + (gravity + wind) * dt * dt;

        tip += (root + restDir * length - tip) * stiff;

        Vector2 d = tip - root;
        float dist = d.magnitude;
        tip = dist > 0.0001f ? root + d / dist * length : root + restDir * length;

        float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg
                    - Mathf.Atan2(spriteAxis.y, spriteAxis.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        lastDt = dt;
    }
}