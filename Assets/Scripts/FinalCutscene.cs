using System.Collections;
using Game.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

[RequireComponent(typeof(Collider2D))]
public class FinalCutscene : MonoBehaviour
{
    [SerializeField] PlayableDirector director;

    [Header("Управление героем")]
    [SerializeField] PlayerController player;
    [SerializeField] Rigidbody2D playerBody;      // тело героя: на время катсцены замораживается

    [Header("Выход")]
    [SerializeField] float quitDelay = 1f;        // пауза после последнего кадра, секунд

    [SerializeField] UnityEvent onStarted;

    bool started;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (started) return;
        if (other.GetComponentInParent<PlayerController>() == null) return;   // реагируем только на героя
        started = true;
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        if (player != null) player.enabled = false;
        if (playerBody != null) playerBody.constraints = RigidbodyConstraints2D.FreezeAll;
        onStarted?.Invoke();

        director.Play();
        yield return null;   // даём директору начать

        // ждём конца Timeline (работает и с Wrap Mode: Hold, и с None)
        yield return new WaitUntil(() =>
            director.state != PlayState.Playing || director.time >= director.duration - 0.02f);

        yield return new WaitForSeconds(quitDelay);
        Quit();
    }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // в редакторе просто выключает Play
#else
        Application.Quit();
#endif
    }
}