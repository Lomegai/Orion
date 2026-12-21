using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class PlayerMotor : MonoBehaviour
    {
        private Rigidbody2D body;
        private BoxCollider2D bodyCollider;
        private PhysicsMaterial2D frictionless;

        public Vector2 Position => body.position;
        public Bounds Bounds => bodyCollider.bounds;

        public Vector2 Velocity
        {
            get => body.linearVelocity;
            set => body.linearVelocity = value;
        }

        public float GravityScale
        {
            get => body.gravityScale;
            set => body.gravityScale = value;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<BoxCollider2D>();
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            frictionless = new PhysicsMaterial2D("PlayerFrictionless") { friction = 0f, bounciness = 0f };
            bodyCollider.sharedMaterial = frictionless;
        }

        private void OnDestroy()
        {
            Destroy(frictionless);
        }

        public void Nudge(float offsetX)
        {
            body.position += new Vector2(offsetX, 0f);
        }
    }
}
