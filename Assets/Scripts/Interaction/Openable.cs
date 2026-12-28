using System.Collections.Generic;
using UnityEngine;

namespace Game.Interaction
{
    public class Openable : MonoBehaviour
    {
        private static readonly int IsOpenId = Animator.StringToHash("isOpen");

        [SerializeField] private Animator animator;
        [SerializeField] private Collider2D blocker;
        [SerializeField] private float unblockDelay = 0.3f;
        [SerializeField, Min(1)] private int requiredSignals = 1;
        [SerializeField] private bool disableBlocker = true;

        private readonly HashSet<Object> signals = new HashSet<Object>();
        private Bounds closedBounds;
        private float unblockTimer;

        public bool IsOpen { get; private set; }

        private void Start()
        {
            closedBounds = blocker.bounds;
            Refresh();
        }

        public void SetSignal(Object source, bool active)
        {
            if (active)
                signals.Add(source);
            else
                signals.Remove(source);
        }

        private void FixedUpdate()
        {
            Refresh();

            if (!disableBlocker || !IsOpen || !blocker.enabled)
                return;

            unblockTimer -= Time.fixedDeltaTime;

            if (unblockTimer <= 0f)
                blocker.enabled = false;
        }

        private void Refresh()
        {
            var shouldOpen = signals.Count >= requiredSignals;

            if (shouldOpen == IsOpen || (!shouldOpen && IsObstructed()))
                return;

            IsOpen = shouldOpen;
            unblockTimer = unblockDelay;

            if (!IsOpen)
                blocker.enabled = true;

            if (animator != null)
                animator.SetBool(IsOpenId, IsOpen);
        }

        private bool IsObstructed()
        {
            foreach (var hit in Physics2D.OverlapBoxAll(closedBounds.center, closedBounds.size * 0.9f, 0f))
            {
                var body = hit.attachedRigidbody;

                if (!hit.isTrigger && body != null && body.bodyType == RigidbodyType2D.Dynamic)
                    return true;
            }

            return false;
        }
    }
}
