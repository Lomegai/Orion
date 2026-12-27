using Game.Player;
using UnityEngine;

namespace Game.Interaction
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class PushableBox : MonoBehaviour
    {
        private const float SideTolerance = 0.1f;

        [SerializeField] private float pushSpeed = 2.5f;
        [SerializeField] private float mass = 100f;

        private Rigidbody2D body;
        private BoxCollider2D box;
        private float pushDirection;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            box = GetComponent<BoxCollider2D>();
            body.mass = mass;
            body.freezeRotation = true;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }

        private void FixedUpdate()
        {
            body.linearVelocity = new Vector2(pushDirection * pushSpeed, body.linearVelocity.y);
            pushDirection = 0f;
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.rigidbody == null || !collision.rigidbody.TryGetComponent(out PlayerController player))
                return;

            if (!player.State.IsGrounded || collision.collider.bounds.min.y > box.bounds.max.y - SideTolerance)
                return;

            var direction = Mathf.Sign(body.position.x - collision.rigidbody.position.x);

            if (player.HorizontalInput * direction > 0f)
                pushDirection = direction;
        }
    }
}
