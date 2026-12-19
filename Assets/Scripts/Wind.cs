using UnityEngine;

public static class Wind
{
    public static Vector2 Direction = Vector2.right;
    public static float Strength = 2f;     // сила, сопоставимая с гравитацией (8)
    public static float Gustiness = 0.7f;  // 0 = ровный ветер, 1 = сильные порывы
    public static float Speed = 0.4f;      // как быстро меняются порывы

    public static Vector2 Sample(Vector2 worldPos, float time)
    {
        float n = Mathf.PerlinNoise(time * Speed, worldPos.y * 0.05f);
        float gust = Mathf.Lerp(1f, n * 2f, Gustiness);
        return Direction.normalized * (Strength * gust);
    }
}