using Game.Items;
using Game.Player;
using UnityEngine;

namespace Game.Interaction
{
    public class PickupItem : Interactable
    {
        [SerializeField] private ItemDefinition item;

        protected override void OnPlayerEntered(PlayerController player)
        {
            if (!player.TryGetComponent(out PlayerInventory inventory))
                return;

            inventory.Add(item);
            gameObject.SetActive(false);
        }
    }
}
