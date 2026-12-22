using System.Collections.Generic;
using System.Linq;

namespace ZeroOneKnapsackVisualizer
{
    public class KnapsackContainer
    {
        public int MaxCapacity { get; set; }
        private readonly List<Item> _packedItems = new List<Item>();

        public IReadOnlyList<Item> PackedItems => _packedItems.AsReadOnly();
        public int CurrentWeight => _packedItems.Sum(item => item.Weight);
        public int CurrentValue => _packedItems.Sum(item => item.Value);
        public int RemainingCapacity => Math.Max(0, MaxCapacity - CurrentWeight);

        public KnapsackContainer(int maxCapacity)
        {
            if (maxCapacity <= 0)
                throw new ArgumentException("Invalid Max Capacity.", nameof(maxCapacity));
            
            MaxCapacity = maxCapacity;
        }

        public bool TryAddItem(Item item)
        {
            if (item.Weight > RemainingCapacity) return false;
            
            item.IsSelected = true;
            _packedItems.Add(item);

            return true;
        }

        public void Reset()
        {
            foreach (var item in _packedItems)
            {
                item.Reset();
            }

            _packedItems.Clear();
        }
    }
}