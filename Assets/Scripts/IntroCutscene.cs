using Game.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

public class IntroCutscene : MonoBehaviour
{
    [SerializeField] PlayableDirector director;

    [Header("Управление героем")]
    [SerializeField] PlayerController player;      // перетащите сюда объект игрока из Hierarchy

    [Header("Хвост")]
    [SerializeField] TailBones tail;
    [SerializeField] Transform cutsceneAnchor;     // якорь хвоста для катсцены
    [SerializeField] Transform gameplayAnchor;     // обычный якорь

    [Header("Усы")]
    [SerializeField] TailBones usi;
    [SerializeField] Transform cutsceneAnchor_usi;     // якорь хвоста для катсцены
    [SerializeField] Transform gameplayAnchor_usi;

    [Header("Смещение картинки на время катсцены")]
    [SerializeField] Transform visual;                                   // объект со Sprite Renderer персонажа
    [SerializeField] Vector2 cutsceneOffset = new Vector2(0f, -0.2f);    // в юнитах: пиксели / 100
    Vector3 visualStartPos;

    void Start()
    {
        if (player != null) player.enabled = false;
        if (tail != null && cutsceneAnchor != null) tail.SetAnchor(cutsceneAnchor);
        if (usi != null && cutsceneAnchor_usi != null) usi.SetAnchor(cutsceneAnchor_usi);
        if (visual != null)
        {
            visualStartPos = visual.localPosition;
            visual.localPosition = visualStartPos + (Vector3)cutsceneOffset;
        }

        director.stopped += OnStopped;
        director.Play();
    }

    void OnStopped(PlayableDirector d)
    {
        if (player != null) player.enabled = true;
        if (tail != null && gameplayAnchor != null) tail.SetAnchor(gameplayAnchor);
        if (usi != null && gameplayAnchor_usi != null) usi.SetAnchor(gameplayAnchor_usi);
        if (visual != null) visual.localPosition = visualStartPos;
    }

    void OnDestroy()
    {
        if (director != null) director.stopped -= OnStopped;
    }
}