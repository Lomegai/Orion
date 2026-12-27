using System.Collections;
using Game.Player;
using UnityEngine;

namespace Game.Interaction
{
    public abstract class OneShotActivator : Activator
    {
        private static readonly int ActivateId = Animator.StringToHash("Activate");

        [SerializeField] private Animator animator;
        [SerializeField] private float openDelay;

        private bool used;

        protected override void OnPlayerEntered(PlayerController player)
        {
            if (used || !TryUse(player))
                return;

            used = true;

            if (animator != null)
                animator.SetTrigger(ActivateId);

            StartCoroutine(ActivateAfterDelay());
        }

        protected virtual bool TryUse(PlayerController player)
        {
            return true;
        }

        private IEnumerator ActivateAfterDelay()
        {
            yield return new WaitForSeconds(openDelay);
            SetTargets(true);
        }
    }
}
