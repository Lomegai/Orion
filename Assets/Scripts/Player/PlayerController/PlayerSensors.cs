using System.Collections.Generic;
using Game.Climbing;
using UnityEngine;

namespace Game.Player
{
    public class PlayerSensors : MonoBehaviour
    {
        private const float WidthFactor = 0.9f;
        private const float Skin = 0.05f;
        private const int CorrectionSteps = 5;

        private readonly List<Collider2D> overlaps = new List<Collider2D>();
        private readonly RaycastHit2D[] hits = new RaycastHit2D[4];

        private PlayerMotor motor;
        private PlayerMovementConfig config;

        public Vector2 GripPoint => (Vector2)motor.Bounds.center + Vector2.up * config.gripHeight;

        public void Initialize(PlayerMotor playerMotor, PlayerMovementConfig movementConfig)
        {
            motor = playerMotor;
            config = movementConfig;
        }

        public bool IsGrounded()
        {
            var bounds = motor.Bounds;
            var center = new Vector2(bounds.center.x, bounds.min.y - config.groundCheckDistance * 0.5f);
            var size = new Vector2(bounds.size.x * WidthFactor, config.groundCheckDistance);
            return OverlapsSolid(center, size);
        }

        public bool CanStandAt(float centerX, float feetY)
        {
            var size = (Vector2)motor.Bounds.size * WidthFactor;
            var center = new Vector2(centerX, feetY + motor.Bounds.extents.y + Skin);
            return !OverlapsSolid(center, size);
        }

        public bool TryGetCornerCorrection(float upwardDistance, float preferredDirection, out float offsetX)
        {
            offsetX = 0f;
            Vector2 center = motor.Bounds.center;
            Vector2 size = motor.Bounds.size;
            size.x -= Skin * 0.5f;
            var distance = upwardDistance + Skin;

            if (!HitsCeiling(center, size, distance))
                return false;

            var firstDirection = preferredDirection < 0f ? -1f : 1f;

            for (var step = 1; step <= CorrectionSteps; step++)
            {
                var shift = config.cornerCorrectionDistance * step / CorrectionSteps;

                for (var side = 0; side < 2; side++)
                {
                    var candidate = shift * (side == 0 ? firstDirection : -firstDirection);
                    var shifted = center + Vector2.right * candidate;

                    if (OverlapsSolid(shifted, size * WidthFactor) || HitsCeiling(shifted, size, distance))
                        continue;

                    offsetX = candidate;
                    return true;
                }
            }

            return false;
        }

        public bool TryFindCrossing(Climbable current, Vector2 direction, out Climbable result)
        {
            result = null;
            var filter = CreateFilter(config.climbableLayers, true);
            var bounds = motor.Bounds;
            var count = Physics2D.OverlapBox(bounds.center, bounds.size, 0f, filter, overlaps);
            var grip = GripPoint;
            var wantsVertical = direction.y != 0f;

            for (var i = 0; i < count; i++)
            {
                if (!overlaps[i].TryGetComponent(out Climbable candidate) || candidate == current)
                    continue;

                if (candidate.IsVertical != wantsVertical || !CanReach(candidate, grip) || !HasRoom(candidate, grip, direction))
                    continue;

                result = candidate;
                return true;
            }

            return false;
        }

        private bool HasRoom(Climbable climbable, Vector2 grip, Vector2 direction)
        {
            if (direction.x > 0f)
                return climbable.Right > grip.x + Skin;

            if (direction.x < 0f)
                return climbable.Left < grip.x - Skin;

            if (direction.y > 0f)
                return climbable.Top > grip.y + Skin || climbable.AllowStandingOnTop;

            return climbable.Bottom < grip.y - Skin;
        }

        public bool TryFindClimbable(Climbable ignored, out Climbable result)
        {
            result = null;
            var filter = CreateFilter(config.climbableLayers, true);
            var bounds = motor.Bounds;
            var count = Physics2D.OverlapBox(bounds.center, bounds.size, 0f, filter, overlaps);
            var grip = GripPoint;
            var bestDistance = float.MaxValue;

            for (var i = 0; i < count; i++)
            {
                if (!overlaps[i].TryGetComponent(out Climbable candidate) || candidate == ignored)
                    continue;

                if (!CanReach(candidate, grip))
                    continue;

                var distance = candidate.IsVertical
                    ? Mathf.Abs(candidate.Center.x - grip.x)
                    : Mathf.Abs(candidate.Center.y - grip.y);

                if (distance >= bestDistance)
                    continue;

                bestDistance = distance;
                result = candidate;
            }

            return result != null;
        }

        private bool CanReach(Climbable climbable, Vector2 grip)
        {
            var tolerance = config.grabTolerance;

            if (climbable.IsVertical)
                return grip.y >= climbable.Bottom - tolerance && grip.y <= climbable.Top + tolerance;

            return Mathf.Abs(grip.y - climbable.Center.y) <= tolerance
                   && grip.x >= climbable.Left - tolerance
                   && grip.x <= climbable.Right + tolerance;
        }

        private bool OverlapsSolid(Vector2 center, Vector2 size)
        {
            var filter = CreateFilter(config.solidLayers, false);
            return Physics2D.OverlapBox(center, size, 0f, filter, overlaps) > 0;
        }

        private bool HitsCeiling(Vector2 center, Vector2 size, float distance)
        {
            var filter = CreateFilter(config.solidLayers, false);
            return Physics2D.BoxCast(center, size, 0f, Vector2.up, filter, hits, distance) > 0;
        }

        private static ContactFilter2D CreateFilter(LayerMask mask, bool useTriggers)
        {
            var filter = new ContactFilter2D { useTriggers = useTriggers };
            filter.SetLayerMask(mask);
            return filter;
        }
    }
}
