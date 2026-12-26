using System;
using System.Linq;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class TailBones : MonoBehaviour
{
    [Header("ѕрив€зка")]
    [SerializeField] Transform anchor;
    [SerializeField] Transform[] bones;      // от корн€ к кончику, кажда€ кость дочерн€€ предыдущей

    [Header("Ќаправление персонажа")]
    [SerializeField] SpriteRenderer facingSprite;   // если герой разворачиваетс€ через Flip X
    [SerializeField] bool invertFacing;

    [Header("ѕоза поко€ (герой смотрит вправо)")]
    [SerializeField] Vector2 restDirection = new Vector2(-1f, -0.2f);
    [SerializeField] float droopPerBone = 6f;

    [Header("‘изика")]
    [SerializeField] Vector2 gravity = new Vector2(0f, -8f);
    [SerializeField, Range(0.8f, 1f)] float damping = 0.95f;
    [SerializeField, Range(0f, 1f)] float stiffness = 0.04f;

    [Header("ќграничени€ изгиба")]
    [SerializeField] float maxRootBend = 50f;
    [SerializeField] float maxBend = 30f;

    [Header("¬етер")]
    [SerializeField] Vector2 windDirection = Vector2.right;
    [SerializeField] float windStrength = 1.5f;      // дл€ сравнени€: гравитаци€ 8
    [SerializeField, Range(0f, 1f)] float windGustiness = 0.7f;
    [SerializeField] float windSpeed = 0.4f;
    [SerializeField] float windInfluence = 1f;       // чувствительность самого хвоста, 0 = не реагирует

    [Header(" оллизии")]
    [SerializeField] LayerMask collisionMask;
    [SerializeField] float collisionRadius = 0.08f;
    [SerializeField, Range(0f, 1f)] float friction = 0.1f;
    [SerializeField, Range(1, 4)] int iterations = 3;

    public event Action<float> Flipped;   // передаЄт X €кор€, вокруг которого зеркалим

    Vector2[] pos, prev, from;
    float[] length, angleOffset;
    float lastDt = 1f / 60f;
    float lastFacing = 1f;
    ContactFilter2D filter;
    readonly Collider2D[] overlaps = new Collider2D[4];
    readonly RaycastHit2D[] rayHit = new RaycastHit2D[1];

    [ContextMenu("Collect Bones")]
    void CollectBones()
    {
        bones = GetComponentsInChildren<Transform>()
            .Where(t => t != transform && t.name.StartsWith("Bone"))
            .OrderBy(Depth)
            .ToArray();
    }

    static int Depth(Transform t)
    {
        int d = 0;
        while (t.parent != null) { d++; t = t.parent; }
        return d;
    }

    void Start()
    {
        if (bones == null || bones.Length < 2) CollectBones();

        int n = bones.Length;
        pos = new Vector2[n];
        prev = new Vector2[n];
        from = new Vector2[n];
        length = new float[n];
        angleOffset = new float[n];

        for (int i = 1; i < n; i++)
            length[i] = Vector2.Distance(bones[i].position, bones[i - 1].position);

        // поза из сцены: дл€ геро€, смотр€щего вправо
        for (int i = 0; i < n; i++)
        {
            Vector2 d = i < n - 1
                ? (Vector2)(bones[i + 1].position - bones[i].position)
                : (Vector2)(bones[i].position - bones[i - 1].position);
            float chainAngle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            angleOffset[i] = Mathf.DeltaAngle(chainAngle, bones[i].eulerAngles.z);
        }

        filter = new ContactFilter2D();
        filter.SetLayerMask(collisionMask);
        filter.useTriggers = false;

        ResetChain();
    }

    // ¬ызывайте после телепорта или респауна персонажа
    public void ResetChain()
    {
        lastFacing = GetFacing();
        pos[0] = prev[0] = anchor.position;
        for (int i = 1; i < pos.Length; i++)
            pos[i] = prev[i] = pos[i - 1] + RestDir(i, lastFacing) * length[i];
    }

    float GetFacing()
    {
        float f;
        if (facingSprite != null) f = facingSprite.flipX ? -1f : 1f;
        else f = anchor.TransformVector(Vector3.right).x >= 0f ? 1f : -1f;
        return invertFacing ? -f : f;
    }

    static Vector2 Rotate(Vector2 v, float deg)
    {
        float r = deg * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    Vector2 RestDir(int i, float facing)
    {
        Vector2 d = new Vector2(restDirection.x * facing, restDirection.y).normalized;
        Vector2 g = gravity.sqrMagnitude > 0.0001f ? gravity.normalized : Vector2.down;
        float sign = Mathf.Sign(d.x * g.y - d.y * g.x);
        float angle = Mathf.Min(droopPerBone * i, Vector2.Angle(d, g));
        return Rotate(d, sign * angle);
    }

    public Vector2 WindAt(Vector2 p)
    {
        float n = Mathf.PerlinNoise(Time.time * windSpeed + p.x * 0.05f, p.y * 0.05f + 10f);
        float gust = Mathf.Lerp(1f, n * 2f, windGustiness);
        return windDirection.normalized * (windStrength * gust);
    }

    void LateUpdate()
    {
        if (anchor == null || pos == null) return;
        if (Time.deltaTime <= 0f) return;
        float dt = Mathf.Clamp(Time.deltaTime, 0.0001f, 1f / 30f);
        float facing = GetFacing();

        // разворот: отражаем цепочку относительно €кор€
        if (facing != lastFacing)
        {
            float ax = anchor.position.x;
            for (int i = 0; i < pos.Length; i++)
            {
                pos[i].x = 2f * ax - pos[i].x;
                prev[i].x = 2f * ax - prev[i].x;
            }
            lastFacing = facing;
            Flipped?.Invoke(ax);
        }

        Simulate(dt, facing);
        lastDt = dt;
        Apply(facing);
    }

    void Simulate(float dt, float facing)
    {
        int n = pos.Length;
        float damp = Mathf.Pow(damping, dt * 60f);
        float stiff = 1f - Mathf.Pow(1f - stiffness, dt * 60f);
        float timeRatio = dt / lastDt;

        // 1. инерци€, гравитаци€, ветер (кончик чувствует ветер сильнее корн€)
        for (int i = 1; i < n; i++)
        {
            from[i] = pos[i];
            Vector2 vel = (pos[i] - prev[i]) * (damp * timeRatio);
            Vector2 wind = windInfluence > 0f
    ? WindAt(pos[i]) * (windInfluence * i / (n - 1))
    : Vector2.zero;
            prev[i] = pos[i];
            pos[i] += vel + (gravity + wind) * dt * dt;
        }
        pos[0] = prev[0] = anchor.position;

        // 2. длины, поза поко€, ограничение изгиба, коллизии
        for (int it = 0; it < iterations; it++)
        {
            for (int i = 1; i < n; i++)
            {
                if (it == 0)
                {
                    Vector2 target = pos[i - 1] + RestDir(i, facing) * length[i];
                    pos[i] += (target - pos[i]) * (stiff * (1f - (float)i / n));
                }

                Vector2 d = pos[i] - pos[i - 1];
                float dist = d.magnitude;
                Vector2 dir = dist > 0.0001f ? d / dist : RestDir(i, facing);

                Vector2 refDir = i == 1 ? RestDir(1, facing) : (pos[i - 1] - pos[i - 2]).normalized;
                float limit = i == 1 ? maxRootBend : maxBend;
                float bend = Mathf.Clamp(Vector2.SignedAngle(refDir, dir), -limit, limit);
                dir = Rotate(refDir, bend);

                pos[i] = pos[i - 1] + dir * length[i];
            }

            if (collisionMask != 0) ResolveCollisions();
        }
    }

    void ResolveCollisions()
    {
        for (int i = 1; i < pos.Length; i++)
        {
            int count = Physics2D.OverlapCircle(pos[i], collisionRadius, filter, overlaps);
            for (int k = 0; k < count; k++)
            {
                Vector2 closest = overlaps[k].ClosestPoint(pos[i]);
                Vector2 diff = pos[i] - closest;
                float dist = diff.magnitude;

                if (dist < 0.0001f)
                {
                    // центр точки оказалс€ внутри коллайдера: ищем, где цепочка вошла в стену
                    Vector2 o = pos[i - 1];
                    Vector2 dir = pos[i] - o;
                    float len = dir.magnitude;
                    if (len > 0.0001f && Physics2D.Raycast(o, dir / len, filter, rayHit, len) > 0)
                        pos[i] = rayHit[0].point + rayHit[0].normal * (collisionRadius + 0.001f);
                    else
                        pos[i] = from[i];
                    prev[i] = pos[i];
                    break;
                }

                Vector2 normal = diff / dist;
                Vector2 v0 = pos[i] - prev[i];                 // скорость до выталкивани€
                pos[i] = closest + normal * (collisionRadius + 0.001f);

                float into = Vector2.Dot(v0, normal);
                if (into < 0f) v0 -= normal * into;            // убираем составл€ющую "в стену"
                prev[i] = pos[i] - v0 * (1f - friction);       // вдоль стены скользим с трением
            }
        }
    }

    // s = +1 как нарисовано, -1 зеркально
    void Apply(float s)
    {
        int n = pos.Length;
        float prevAlpha = 0f;

        for (int i = 0; i < n; i++)
        {
            Vector2 d = i < n - 1 ? pos[i + 1] - pos[i] : pos[i] - pos[i - 1];
            float alpha = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg + angleOffset[i] * s;
            Transform b = bones[i];

            if (i == 0)
            {
                b.localScale = new Vector3(1f, s, 1f);
                b.SetPositionAndRotation(
                    new Vector3(pos[0].x, pos[0].y, b.position.z),
                    Quaternion.Euler(0f, 0f, alpha));
            }
            else
            {
                Transform p = b.parent;
                b.localPosition = p.InverseTransformPoint(new Vector3(pos[i].x, pos[i].y, p.position.z));
                b.localRotation = Quaternion.Euler(0f, 0f, s * (alpha - prevAlpha));
            }
            prevAlpha = alpha;
        }
    }
}