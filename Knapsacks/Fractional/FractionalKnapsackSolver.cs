using System;
using System.Collections.Generic;
using System.Linq;

namespace FractionalKnapsackVisualizer
{
    public class FractionalKnapsackSolver
    {
        // Note: Priority Queue is MinHeap in C#, we negate the priority values to achieve a MaxHeap.
        private readonly PriorityQueue<Item, double> _maxHeap;
        private readonly List<Item> _allItems;
        private readonly KnapsackContainer _knapsack;

        public string LastAction { get; private set; } = "Ready: Click \"Step\" or \"Auto\" to start.";
        public Item? CurrentInspectingItem { get; private set; }
        public bool IsCompleted { get; private set; }

        public FractionalKnapsackSolver(IEnumerable<Item> items, KnapsackContainer knapsack)
        {
            _allItems = items.ToList;
            _knapsack = knapsack;
            _maxHeap = new PriorityQueue<Item, double>();
            Reset();
        }

        public void Reset()
        {
            _knapsack.Clear();
            _maxHeap.Clear();
            CurrentInspectingItem = null;
            IsCompleted = false;

            var heapElements = new List<(Item, double)>();
            foreach (var item in _allItems)
            {
                item.Reset();
                heapElements.Add((item, -item.ValueDensity));
            }

            _maxHeap.EnqueueRange(heapElements);
            LastAction = $"Initialized: All {_allItems.Count} Items are in Max Heap by v/w ratio.";
        }

        // Executing the Greedy Algorithm, step by step.
        public bool Step()
        {
            // Exit Condition: Completed
            if (IsCompleted) return false;

            // Exit Condition: Knapsack Full or no Items left.
            if (_knapsack.IsFull || _maxHeap.Count == 0)
            {
                IsCompleted = true;
                CurrentInspectingItem = null;
                LastAction = $"Solver completed! Final Max Value: {_knapsack.CurrentValue:F2}, Total Weight: {_knapsack.CurrentWeight:F2} / {_knapsack.MaxCapacity:F2}.";
                return false;
            }

            // Get Item from the MaxHeap
            Item topItem = _maxHeap.Dequeue();
            CurrentInspectingItem = topItem;

            // Try to insert item by slices/whole
            var slice = _knapsack.TryPackItem(topItem);
            if (slice != null)
            {
                if (Math.Abs(slice.Fraction - 1.0) < 0.001)
                {
                    LastAction = $"Item {topItem.Name} fully packed. (V/W: {topItem.ValueDensity:F2}) Weight += {slice.TakenWeight:F2}, Value += {slice.TakenValue:F2}.";
                }
                else
                {
                    LastAction = $"Item {topItem.Name} slice packed. (V/W: {topItem.ValueDensity:F2}) Weight += {slice.TakenWeight:F2}, Value += {slice.TakenValue:F2}. Fraction: {slice.Fraction * 100:F1} %";
                    IsCompleted = true;
                }
            }

            if (_knapsack.IsFull || _maxHeap.Count == 0)
            {
                IsCompleted = true;
            }

            return true;
        }

        // Peek into the Queue for drawing in Visualizer.
        public List<Item> GetOrderedQueueSnapshot()
        {
            return _maxHeap.UnorderedItems
                           .OrderBy(pair => pair.Priority)
                           .Select(pair => pair.Element)
                           .ToList();
        }
    }
}