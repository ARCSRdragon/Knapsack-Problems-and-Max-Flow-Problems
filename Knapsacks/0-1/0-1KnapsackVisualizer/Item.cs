using System.Drawing;

namespace ZeroOneKnapsackVisualizer
{
    public class Item
    {
        public int ID { get; }
        public string Name { get; }
        public int Weight { get; }
        public int Value { get; }
        public Color DisplayColor { get; }

        public bool IsSelected { get; set; }

        public Item(int id, string name, int weight, int value, Color displayColor)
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
            IsSelected = false;
        }

        public override string ToString()
        {
            return $"{Name} (W:{Weight}, V:{Value})";
        }
    }
}