using UnityEngine;

[DefaultExecutionOrder(110)]
public class TailStrand : MonoBehaviour
{
    [SerializeField] float length = 0.4f;
    [SerializeField] Vector2 spriteAxis = Vector2.down;
    [SerializeField] Vector2 gravity = new Vector2(0f, -8f);
    [SerializeField, Range(0.8f, 1f)] float damping = 0.92f;
    [SerializeField, Range(0f, 1f)] float stiffness = 0.05f;
    [SerializeField] float windInfluence = 1.5f;

    TailBones tail;
    Transform par;
    Vector2 tip, prevTip, restLocalDir;
    float lastDt = 1f / 60f;

    void OnEnable()
    {
        tail = GetComponentInParent<TailBones>();
        if (tail != null) tail.Flipped += OnFlip;
    }

    void OnDisable()
    {
        if (tail != null) tail.Flipped -= OnFlip;
    }

    void Start()
    {
        par = transform.parent;
        Vector2 worldAxis = ((Vector2)transform.TransformVector(spriteAxis)).normalized;
        restLocalDir = ((Vector2)par.InverseTransformVector(worldAxis)).normalized;
        tip = prevTip = (Vector2)transform.position + worldAxis * length;
    }

    void OnFlip(float anchorX)
    {
        tip.x = 2f * anchorX - tip.x;
        prevTip.x = 2f * anchorX - prevTip.x;
    }

    void LateUpdate()
    {
        if (Time.deltaTime <= 0f) return;
        float dt = Mathf.Clamp(Time.deltaTime, 0.0001f, 1f / 30f);

        Vector2 root = transform.position;
        Vector2 restDir = ((Vector2)par.TransformVector(restLocalDir)).normalized;

        float damp = Mathf.Pow(damping, dt * 60f);
        float stiff = 1f - Mathf.Pow(1f - stiffness, dt * 60f);

        Vector2 vel = (tip - prevTip) * (damp * dt / lastDt);
        Vector2 wind = tail != null ? tail.WindAt(tip) * windInfluence : Vector2.zero;
        prevTip = tip;
        tip += vel + (gravity + wind) * dt * dt;
        tip += (root + restDir * length - tip) * stiff;

        Vector2 d = tip - root;
        float dist = d.magnitude;
        tip = dist > 0.0001f ? root + d / dist * length : root + restDir * length;

        Vector2 ld = par.InverseTransformVector(d).normalized;
        float angle = Mathf.Atan2(ld.y, ld.x) * Mathf.Rad2Deg
                    - Mathf.Atan2(spriteAxis.y, spriteAxis.x) * Mathf.Rad2Deg;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);

        lastDt = dt;
    }
}