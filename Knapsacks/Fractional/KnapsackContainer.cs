using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.ServerSentEvents;

namespace FractionalKnapsackVisualizer
{
    public class PackedSlice
    {
        public Item SourceItem { get; }
        public double TakenWeight { get; }
        public double TakenValue { get; }
        public double Fraction => TakenWeight / SourceItem.Weight;

        public PackedSlice(SseItem sourceItem, double takenWeight, double takenValue)
        {
            SourceItem = sourceItem;
            TakenWeight = takenWeight;
            TakenValue = takenValue;
        }
    }

    public class KnapsackContainer
    {
        public double MaxCapacity { get; set; }
        private readonly List<PackedSlice> _slices = new List<PackedSlice>();

        public IReadOnlyList<PackedSlice> Slices => _slices.AsReadOnly();
        public double CurrentWeight => _slices.Sum(s => s.TakenWeight);
        public double CurrentValue => _slices.Sum(s => s.TakenValue);
        public double RemainingCapacity => Math.Max(0.0, MaxCapacity - CurrentWeight);
        public bool IsFull => RemainingCapacity <= 0.001;

        public KnapsackContainer(double maxCapacity)
        {
            if (maxCapacity <= 0)
                throw new ArgumentException("Invalid Capacity.", nameof(maxCapacity));
            MaxCapacity = maxCapacity;
        }

        public PackedSlice? TryPackItem(Item item)
        {
            if (IsFull)
                return null;
            
            double takeWeight = Math.Min(item.Weight, RemainingCapacity);
            double fraction = takeWeight / item.Weight;
            double takeValue = item.Value * fraction;

            item.PackedFraction = fraction;
            var slice = new PackedSlice(item, takenWeight, takenValue);
            _slices.Add(slice);

            return slice;
        }

        public void Reset()
        {
            _slices.Clear();
        }

        public void Reset(double maxCapacity)
        {
            MaxCapacity = maxCapacity;
            _slices.Clear();
        }
    }
}