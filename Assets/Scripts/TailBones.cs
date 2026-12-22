using System.Linq;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class TailBones : MonoBehaviour
{
    [Header("Привязка")]
    [SerializeField] Transform anchor;               // TailAnchor на персонаже
    [SerializeField] string boneNamePrefix = "Bone"; // кости ищутся по имени
    [SerializeField] Transform[] bones;              // от корня к кончику

    [Header("Физика")]
    [SerializeField] Vector2 gravity = new Vector2(0f, -8f);
    [SerializeField, Range(0.8f, 1f)] float damping = 0.97f;
    [SerializeField, Range(0f, 1f)] float stiffness = 0.15f;
    [SerializeField] Vector2 restDirection = Vector2.left; // куда хвост смотрит в покое (в осях якоря)

    [Header("Ветер")]
    [SerializeField] float windInfluence = 1f;

    [Header("Коллизии")]
    [SerializeField] LayerMask collisionMask;
    [SerializeField] float collisionRadius = 0.1f;
    [SerializeField, Range(0f, 1f)] float friction = 0.3f;
    [SerializeField, Range(1, 4)] int iterations = 2;

    Vector2[] pos, prev, from;
    float[] length, angleOffset;
    float lastDt = 1f / 60f;
    ContactFilter2D filter;
    readonly RaycastHit2D[] hits = new RaycastHit2D[4];

    [ContextMenu("Collect Bones")]
    void CollectBones()
    {
        bones = GetComponentsInChildren<Transform>()
            .Where(t => t != transform && t.name.StartsWith(boneNamePrefix))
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

        // Запоминаем, как повёрнута каждая кость относительно направления цепочки
        for (int i = 0; i < n; i++)
        {
            Vector2 d = i < n - 1
                ? (Vector2)(bones[i + 1].position - bones[i].position)
                : (Vector2)(bones[i].position - bones[i - 1].position);
            float restAngle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            angleOffset[i] = Mathf.DeltaAngle(restAngle, bones[i].eulerAngles.z);
        }

        filter = new ContactFilter2D();
        filter.SetLayerMask(collisionMask);
        filter.useTriggers = false;

        ResetChain();
    }

    // Вызывайте после телепорта или респауна персонажа
    public void ResetChain()
    {
        Vector2 dir = RestWorldDirection();
        pos[0] = prev[0] = anchor.position;
        for (int i = 1; i < pos.Length; i++)
            pos[i] = prev[i] = pos[i - 1] + dir * length[i];
    }

    Vector2 RestWorldDirection() =>
        ((Vector2)anchor.TransformDirection(restDirection)).normalized;

    void LateUpdate()
    {
        if (Time.deltaTime <= 0f) return;
        float dt = Mathf.Clamp(Time.deltaTime, 0.0001f, 1f / 30f);
        Simulate(dt);
        lastDt = dt;
        Apply();
    }

    void Simulate(float dt)
    {
        int n = pos.Length;
        float damp = Mathf.Pow(damping, dt * 60f);
        float stiff = 1f - Mathf.Pow(1f - stiffness, dt * 60f);
        float timeRatio = dt / lastDt;
        Vector2 rest = RestWorldDirection();

        // 1. Инерция, гравитация, ветер
        for (int i = 1; i < n; i++)
        {
            from[i] = pos[i];
            Vector2 vel = (pos[i] - prev[i]) * (damp * timeRatio);
            Vector2 wind = Wind.Sample(pos[i], Time.time) * (windInfluence * i / (n - 1));
            prev[i] = pos[i];
            pos[i] += vel + (gravity + wind) * dt * dt;
        }
        pos[0] = prev[0] = anchor.position;

        // 2. Длины сегментов, поза покоя, коллизии
        for (int it = 0; it < iterations; it++)
        {
            for (int i = 1; i < n; i++)
            {
                if (it == 0)
                {
                    Vector2 target = pos[i - 1] + rest * length[i];
                    float k = stiff * (1f - (float)i / n); // у кончика слабее
                    pos[i] += (target - pos[i]) * k;
                }

                Vector2 d = pos[i] - pos[i - 1];
                float dist = d.magnitude;
                if (dist > 0.0001f) pos[i] = pos[i - 1] + d / dist * length[i];
            }
            if (collisionMask != 0) ResolveCollisions();
        }
    }

    void ResolveCollisions()
    {
        for (int i = 1; i < pos.Length; i++)
        {
            Vector2 move = pos[i] - from[i];
            float dist = move.magnitude;
            if (dist < 0.0001f) continue;

            int c = Physics2D.CircleCast(from[i], collisionRadius, move / dist, filter, hits, dist);
            if (c == 0) continue;

            RaycastHit2D h = hits[0];
            pos[i] = h.centroid + h.normal * 0.001f;

            // гасим скорость в стену, вдоль стены оставляем с трением
            Vector2 slide = move - Vector2.Dot(move, h.normal) * h.normal;
            prev[i] = pos[i] - slide * (1f - friction);
        }
    }

    void Apply()
    {
        int n = pos.Length;
        bool mirrored = anchor.right.x < 0f;

        for (int i = 0; i < n; i++)
        {
            Vector2 d = i < n - 1 ? pos[i + 1] - pos[i] : pos[i] - pos[i - 1];
            float direction = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;

            Quaternion rotation = mirrored
                ? Quaternion.Euler(0f, 180f, 180f - direction + angleOffset[i])
                : Quaternion.Euler(0f, 0f, direction + angleOffset[i]);

            bones[i].SetPositionAndRotation(
                new Vector3(pos[i].x, pos[i].y, bones[i].position.z),
                rotation);  
        }
    }
}