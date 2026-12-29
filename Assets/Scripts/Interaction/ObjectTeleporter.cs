using System;
using UnityEngine;

namespace Game.Interaction
{
    public class ObjectTeleporter : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public Transform target;
            public Vector2 position;
        }

        [SerializeField] private Entry[] entries;

        public void Teleport()
        {
            foreach (var entry in entries)
                if (entry.target != null)
                    Move(entry.target, entry.position);
        }

        private static void Move(Transform target, Vector2 position)
        {
            if (target.TryGetComponent(out Rigidbody2D body))
            {
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
                body.position = position;
            }

            target.position = new Vector3(position.x, position.y, target.position.z);

            var tail = target.GetComponentInChildren<TailBones>();

            if (tail != null)
                tail.ResetChain();
        }

        [ContextMenu("Save Current Positions")]
        private void SaveCurrentPositions()
        {
#if UNITY_EDITOR
            UnityEditor.Undo.RecordObject(this, "Save Current Positions");
#endif
            for (var i = 0; i < entries.Length; i++)
                if (entries[i].target != null)
                    entries[i].position = entries[i].target.position;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        private void OnDrawGizmosSelected()
        {
            if (entries == null)
                return;

            Gizmos.color = Color.cyan;

            foreach (var entry in entries)
                if (entry.target != null)
                    Gizmos.DrawLine(entry.target.position, entry.position);
        }
    }
}
