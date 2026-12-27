using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Items
{
    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private List<ItemDefinition> items = new List<ItemDefinition>();

        public event Action Changed;

        public IReadOnlyList<ItemDefinition> Items => items;

        public bool Has(ItemDefinition item)
        {
            return items.Contains(item);
        }

        public void Add(ItemDefinition item)
        {
            if (item == null || Has(item))
                return;

            items.Add(item);
            Changed?.Invoke();
        }

        public void Remove(ItemDefinition item)
        {
            if (items.Remove(item))
                Changed?.Invoke();
        }
    }
}
