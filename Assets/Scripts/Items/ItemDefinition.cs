using UnityEngine;

namespace Game.Items
{
    [CreateAssetMenu(menuName = "Game/Item", fileName = "Item")]
    public class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;

        public string DisplayName => displayName;
        public Sprite Icon => icon;
    }
}
