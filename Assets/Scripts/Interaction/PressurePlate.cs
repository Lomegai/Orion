using System.Collections.Generic;
using Game.Player;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Interaction
{
    public class PressurePlate : Activator
    {
        private static readonly int IsPressedId = Animator.StringToHash("isPressed");

        [SerializeField] private Animator animator;
        [SerializeField] private bool acceptsBoxes = true;
        [SerializeField] private bool acceptsPlayer;
        [SerializeField] private bool stayPressed;
        [SerializeField] private UnityEvent onPressed = new UnityEvent();

        private readonly HashSet<Rigidbody2D> occupants = new HashSet<Rigidbody2D>();

        protected override void OnBodyEntered(Rigidbody2D body)
        {
            var isBox = acceptsBoxes && body.TryGetComponent(out PushableBox _);
            var isPlayer = acceptsPlayer && body.TryGetComponent(out PlayerController _);

            if ((isBox || isPlayer) && occupants.Add(body) && occupants.Count == 1)
                SetPressed(true);
        }

        protected override void OnBodyExited(Rigidbody2D body)
        {
            if (occupants.Remove(body) && occupants.Count == 0 && !stayPressed)
                SetPressed(false);
        }

        private void SetPressed(bool pressed)
        {
            if (animator != null)
                animator.SetBool(IsPressedId, pressed);
            if (pressed)
                onPressed.Invoke();

            SetTargets(pressed);
        }
    }
}
