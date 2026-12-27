using Game.Player;
using UnityEngine;

namespace Game.Interaction
{
    [RequireComponent(typeof(Collider2D))]
    public abstract class Interactable : MonoBehaviour
    {
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var body = other.attachedRigidbody;

            if (body == null)
                return;

            OnBodyEntered(body);

            if (body.TryGetComponent(out PlayerController player))
                OnPlayerEntered(player);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var body = other.attachedRigidbody;

            if (body != null)
                OnBodyExited(body);
        }

        protected virtual void OnPlayerEntered(PlayerController player)
        {
        }

        protected virtual void OnBodyEntered(Rigidbody2D body)
        {
        }

        protected virtual void OnBodyExited(Rigidbody2D body)
        {
        }
    }
}
