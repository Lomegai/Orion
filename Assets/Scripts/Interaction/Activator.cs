using UnityEngine;

namespace Game.Interaction
{
    public abstract class Activator : Interactable
    {
        [SerializeField] private Openable[] targets;

        protected void SetTargets(bool active)
        {
            foreach (var target in targets)
                if (target != null)
                    target.SetSignal(this, active);
        }
    }
}
