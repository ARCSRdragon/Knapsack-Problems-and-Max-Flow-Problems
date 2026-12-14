using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.ServerSentEvents;

namespace FractionalKnapsackVisualizer
{
    public class FractionalKnapsackSolver
    {
        private readonly PriorityQueue<SseItem, double> _maxHeap;
        private readonly List<Item> _allItems;
        private readonly KnapsackContainer _knapsack;

        public string LastAction { get; private set; } = "";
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
            LastAction = $"";
        }

        public bool Step()
        {
            if (IsCompleted) return false;

            if (_knapsack.IsFull || _maxHeap.Count == 0)
            {
                IsCompleted = true;
                CurrentInspectingItem = null;
                LastAction = "";
                return false;
            }

            Item topItem = _maxHeap.Dequeue();
            CurrentInspectingItem = topItem;

            var slice = _knapsack.TryPackItem(topItem);
            if (slice != null)
            {
                if (Math.Abs(slice.Fraction - 1.0) < 0.001)
                {
                    LastAction = $"";
                }
                else
                {
                    LastAction = $"";
                    IsCompleted = true;
                }
            }

            if (_knapsack.IsFull || _maxHeap.Count == 0)
            {
                IsCompleted = true;
            }

            return true;
        }

        public List<Item> GetOrderedQueueSnapshot()
        {
            return _maxHeap.UnorderedItems
                           .OrderBy(pair => pair.Priority)
                           .Select(pair => pair.Element)
                           .ToList();
        }
    }
}