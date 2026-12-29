using Game.Player;
using UnityEngine;

namespace Game.Interaction
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class PushableBox : MonoBehaviour
    {
        private const float SideTolerance = 0.1f;
        private const float SupportDistance = 0.05f;

        [SerializeField] private float pushSpeed = 2.5f;
        [SerializeField] private float mass = 100f;

        private readonly RaycastHit2D[] hits = new RaycastHit2D[8];

        private Rigidbody2D body;
        private BoxCollider2D box;
        private float pushDirection;
        private float lastPushTime = float.NegativeInfinity;

        private bool IsPushed => Time.fixedTime - lastPushTime <= Time.fixedDeltaTime * 1.5f;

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
            body.linearVelocity = new Vector2(GetMoveSpeed(), body.linearVelocity.y);
        }

        private float GetMoveSpeed()
        {
            if (IsPushed)
                return pushDirection * pushSpeed;

            var count = box.Cast(Vector2.down, hits, SupportDistance);

            for (var i = 0; i < count; i++)
            {
                if (!hits[i].collider.TryGetComponent(out PushableBox support))
                    continue;

                if (support.body.position.y >= body.position.y)
                    continue;

                var speed = support.GetMoveSpeed();

                if (speed != 0f)
                    return speed;
            }

            return 0f;
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.rigidbody == null || !collision.rigidbody.TryGetComponent(out PlayerController player))
                return;

            if (!player.State.IsGrounded || collision.collider.bounds.min.y > box.bounds.max.y - SideTolerance)
                return;

            var direction = Mathf.Sign(body.position.x - collision.rigidbody.position.x);

            if (player.HorizontalInput * direction <= 0f)
                return;

            pushDirection = direction;
            lastPushTime = Time.fixedTime;
        }
    }
}
