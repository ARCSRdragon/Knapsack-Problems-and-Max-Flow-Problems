using System;
using System.Drawing;

namespace FractionalKnapsackVisualizer
{
    public class Item
    {
        public int ID { get; }
        public string Name { get; }
        public double Weight { get; }
        public double Value { get; }
        public Color DisplayColor { get; }
        public double PackedFraction { get; set; } = 0.0;

        public double ValueDensity => Weight > 0 ? Value / Weight : 0.0;

        public Item(int id, string name, double weight, double value, Color displayColor)
        {
            if (weight <= 0)
                throw new ArgumentException("Invalid Weight.", nameof(weight));

            ID = id;
            Name = name;
            Weight = weight;
            Value = value;
            DisplayColor = displayColor;
        }

        public void Reset()
        {
            PackedFraction = 0.0;
        }

        public override string ToString()
        {
           return $"{Name} (W:{Weight:F1}, V:{Value:F1}, V/W:{ValueDensity:F2})";
        }
    }
}