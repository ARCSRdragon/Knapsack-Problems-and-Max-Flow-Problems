namespace DinicMaxFlowVisualizer
{
    /// <summary>
    /// Represents a directed edge (or residual reverse edge) in the flow network.
    /// </summary>
    public class Edge
    {
        public Node From { get; }
        public Node To { get; }
        public int Capacity { get; }
        public int Flow { get; set; }
        public bool IsReverse { get; }
        public Edge Reverse { get; set; } = null!;

        public int ResidualCapacity => Capacity - Flow;
        public bool IsSaturated => !IsReverse && Capacity > 0 && Flow >= Capacity;
        public bool IsMinCutEdge => !IsReverse && From.IsInMinCut && !To.IsInMinCut;

        public Edge(Node from, Node to, int capacity, bool isReverse = false)
        {
            From = from;
            To = to;
            Capacity = capacity;
            Flow = 0;
            IsReverse = isReverse;
        }

        public void ResetFlow()
        {
            Flow = 0;
        }

        public override string ToString() => $"{From.Name} -> {To.Name} ({Flow}/{Capacity})";
    }
}