using UnityEngine;

namespace Game.Climbing
{
    public enum ClimbableOrientation
    {
        Vertical,
        Horizontal
    }

    [RequireComponent(typeof(BoxCollider2D))]
    public class Climbable : MonoBehaviour
    {
        [SerializeField] private ClimbableOrientation orientation;
        [SerializeField] private bool allowStandingOnTop = true;

        private BoxCollider2D area;

        public bool IsVertical => orientation == ClimbableOrientation.Vertical;
        public bool AllowStandingOnTop => IsVertical && allowStandingOnTop;
        public Vector2 Center => area.bounds.center;
        public float Top => area.bounds.max.y;
        public float Bottom => area.bounds.min.y;
        public float Left => area.bounds.min.x;
        public float Right => area.bounds.max.x;

        private void Awake()
        {
            area = GetComponent<BoxCollider2D>();
            area.isTrigger = true;
        }

        private void Reset()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
        }
    }
}
