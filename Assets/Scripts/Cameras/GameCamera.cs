using Unity.Cinemachine;
using UnityEngine;

namespace Game.Cameras
{
    [RequireComponent(typeof(CinemachineCamera))]
    public abstract class GameCamera : MonoBehaviour
    {
        private const int ActivePriority = 10;
        private const int InactivePriority = 0;

        [SerializeField, Min(0f)] private float blendDuration;

        private CinemachineCamera virtualCamera;

        public float BlendDuration => blendDuration;
        protected Transform Target { get; private set; }

        protected virtual void Awake()
        {
            virtualCamera = GetComponent<CinemachineCamera>();
            SetPriority(InactivePriority);
        }

        public virtual void Activate(Transform target)
        {
            Target = target;
            SetPriority(ActivePriority);
        }

        public virtual void Deactivate()
        {
            Target = null;
            SetPriority(InactivePriority);
        }

        private void SetPriority(int value)
        {
            virtualCamera.Priority.Enabled = true;
            virtualCamera.Priority.Value = value;
        }
    }
}
