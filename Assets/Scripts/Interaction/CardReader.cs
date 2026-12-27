using Game.Items;
using Game.Player;
using UnityEngine;

namespace Game.Interaction
{
    public class CardReader : OneShotActivator
    {
        [SerializeField] private ItemDefinition requiredItem;
        [SerializeField] private bool consumeItem;

        protected override bool TryUse(PlayerController player)
        {
            if (!player.TryGetComponent(out PlayerInventory inventory) || !inventory.Has(requiredItem))
                return false;

            if (consumeItem)
                inventory.Remove(requiredItem);

            return true;
        }
    }
}
