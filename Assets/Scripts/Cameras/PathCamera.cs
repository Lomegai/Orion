using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace Game.Cameras
{
    public class PathCamera : GameCamera
    {
        private const int SearchResolution = 8;
        private const int SearchIterations = 3;

        [SerializeField] private SplineContainer path;
        [SerializeField, Min(0f)] private float smoothTime = 0.2f;

        private Vector3 velocity;
        private float depth;

        protected override void Awake()
        {
            base.Awake();
            depth = transform.position.z;
        }

        public override void Activate(Transform target)
        {
            base.Activate(target);
            velocity = Vector3.zero;
            transform.position = FindClosestPoint(target.position);
        }

        private void LateUpdate()
        {
            if (Target == null)
                return;

            var destination = FindClosestPoint(Target.position);
            transform.position = Vector3.SmoothDamp(transform.position, destination, ref velocity, smoothTime);
        }

        private Vector3 FindClosestPoint(Vector3 worldPosition)
        {
            var space = path.transform;
            worldPosition.z = space.position.z;
            float3 local = space.InverseTransformPoint(worldPosition);
            SplineUtility.GetNearestPoint(path.Spline, local, out var nearest, out _, SearchResolution, SearchIterations);
            var result = space.TransformPoint(nearest);
            result.z = depth;
            return result;
        }
    }
}
