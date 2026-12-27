using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

namespace Game.Cameras
{
    public class CameraDirector : MonoBehaviour
    {
        [SerializeField] private CinemachineBrain brain;
        [SerializeField] private Transform target;
        [SerializeField] private GameCamera startCamera;

        private readonly List<CameraZone> occupiedZones = new List<CameraZone>();
        private GameCamera current;

        public static CameraDirector Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (current == null && startCamera != null)
                SwitchTo(startCamera);
        }

        public void EnterZone(CameraZone zone)
        {
            occupiedZones.Remove(zone);
            occupiedZones.Add(zone);
            SwitchTo(zone.Camera);
        }

        public void ExitZone(CameraZone zone)
        {
            if (occupiedZones.Remove(zone) && occupiedZones.Count > 0)
                SwitchTo(occupiedZones[occupiedZones.Count - 1].Camera);
        }

        private void SwitchTo(GameCamera next)
        {
            if (next == current)
                return;

            var duration = current == null ? 0f : next.BlendDuration;
            var style = duration > 0f
                ? CinemachineBlendDefinition.Styles.EaseInOut
                : CinemachineBlendDefinition.Styles.Cut;

            brain.DefaultBlend = new CinemachineBlendDefinition(style, duration);

            if (current != null)
                current.Deactivate();

            current = next;
            current.Activate(target);
        }
    }
}
