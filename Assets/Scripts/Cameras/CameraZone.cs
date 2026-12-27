using Game.Interaction;
using Game.Player;
using UnityEngine;

namespace Game.Cameras
{
    public class CameraZone : Interactable
    {
        [SerializeField] private GameCamera gameCamera;

        public GameCamera Camera => gameCamera;

        protected override void OnPlayerEntered(PlayerController player)
        {
            CameraDirector.Instance.EnterZone(this);
        }

        protected override void OnBodyExited(Rigidbody2D body)
        {
            if (body.TryGetComponent(out PlayerController _))
                CameraDirector.Instance.ExitZone(this);
        }
    }
}
