using System.Drawing;

namespace DinicMaxFlowVisualizer
{
    public enum NodeRole
    {
        Normal,
        Source,
        Sink
    }

    /// <summary>
    /// Represents a vertex in the flow network.
    /// </summary>
    public class Node
    {
        public int Id { get; }
        public string Name { get; }
        public NodeRole Role { get; }

        /// <summary>
        /// Normalized layout position in [0..1] x [0..1] relative to the graph canvas.
        /// </summary>
        public PointF NormalizedPos { get; set; }

        /// <summary>
        /// BFS level in the current level graph (-1 means unreachable from Source).
        /// </summary>
        public int Level { get; set; } = -1;

        /// <summary>
        /// True if this node is reachable from Source in the final residual graph (S-side of Min-Cut).
        /// </summary>
        public bool IsInMinCut { get; set; }

        public Node(int id, string name, PointF normalizedPos, NodeRole role = NodeRole.Normal)
        {
            Id = id;
            Name = name;
            NormalizedPos = normalizedPos;
            Role = role;
        }

        public void ResetState()
        {
            Level = -1;
            IsInMinCut = false;
        }

        public override string ToString() => Name;
    }
}