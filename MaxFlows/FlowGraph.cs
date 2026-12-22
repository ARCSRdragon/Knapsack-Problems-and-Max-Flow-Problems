using System;
using System.Collections.Generic;
using System.Drawing;

namespace DinicMaxFlowVisualizer
{
    /// <summary>
    /// Holds nodes, directed edges, residual adjacency lists, and graph presets.
    /// </summary>
    public class FlowGraph
    {
        public List<Node> Nodes { get; } = new List<Node>();
        public List<Edge> ForwardEdges { get; } = new List<Edge>();
        public List<List<Edge>> Adjacency { get; } = new List<List<Edge>>();

        public Node Source { get; private set; } = null!;
        public Node Sink { get; private set; } = null!;

        public Node AddNode(string name, float normX, float normY, NodeRole role = NodeRole.Normal)
        {
            var node = new Node(Nodes.Count, name, new PointF(normX, normY), role);
            Nodes.Add(node);
            Adjacency.Add(new List<Edge>());

            if (role == NodeRole.Source) Source = node;
            if (role == NodeRole.Sink) Sink = node;
            return node;
        }

        public Edge AddEdge(Node from, Node to, int capacity)
        {
            var forward = new Edge(from, to, capacity, isReverse: false);
            var reverse = new Edge(to, from, 0, isReverse: true);

            forward.Reverse = reverse;
            reverse.Reverse = forward;

            Adjacency[from.Id].Add(forward);
            Adjacency[to.Id].Add(reverse);
            ForwardEdges.Add(forward);

            return forward;
        }

        public void ResetFlows()
        {
            foreach (var node in Nodes)
            {
                node.ResetState();
            }

            foreach (var list in Adjacency)
            {
                foreach (var edge in list)
                {
                    edge.ResetFlow();
                }
            }
        }

        /// <summary>
        /// Builds a classic 6-node network that demonstrates BFS layering, DFS blocking flow, and Min-Cut.
        /// Max Flow = 19.
        /// </summary>
        public static FlowGraph CreateDefaultGraph()
        {
            var g = new FlowGraph();
            var s = g.AddNode("S", 0.08f, 0.50f, NodeRole.Source);
            var a = g.AddNode("A", 0.36f, 0.22f);
            var b = g.AddNode("B", 0.36f, 0.78f);
            var c = g.AddNode("C", 0.64f, 0.22f);
            var d = g.AddNode("D", 0.64f, 0.78f);
            var t = g.AddNode("T", 0.92f, 0.50f, NodeRole.Sink);

            g.AddEdge(s, a, 10);
            g.AddEdge(s, b, 10);
            g.AddEdge(a, b, 2);
            g.AddEdge(a, c, 4);
            g.AddEdge(a, d, 8);
            g.AddEdge(b, d, 9);
            g.AddEdge(d, c, 6);
            g.AddEdge(c, t, 10);
            g.AddEdge(d, t, 10);

            return g;
        }

        /// <summary>
        /// Generates a random layered directed flow network.
        /// </summary>
        public static FlowGraph CreateRandomGraph(Random rng)
        {
            var g = new FlowGraph();
            var s = g.AddNode("S", 0.08f, 0.50f, NodeRole.Source);
            var a = g.AddNode("A", 0.35f, 0.20f);
            var b = g.AddNode("B", 0.35f, 0.80f);
            var c = g.AddNode("C", 0.65f, 0.20f);
            var d = g.AddNode("D", 0.65f, 0.80f);
            var t = g.AddNode("T", 0.92f, 0.50f, NodeRole.Sink);

            g.AddEdge(s, a, rng.Next(5, 16));
            g.AddEdge(s, b, rng.Next(5, 16));

            if (rng.Next(2) == 0)
                g.AddEdge(a, b, rng.Next(2, 8));
            else
                g.AddEdge(b, a, rng.Next(2, 8));

            g.AddEdge(a, c, rng.Next(4, 14));
            g.AddEdge(b, d, rng.Next(4, 14));

            if (rng.Next(2) == 0)
                g.AddEdge(a, d, rng.Next(3, 11));
            else
                g.AddEdge(b, c, rng.Next(3, 11));

            if (rng.Next(2) == 0)
                g.AddEdge(c, d, rng.Next(2, 9));
            else
                g.AddEdge(d, c, rng.Next(2, 9));

            g.AddEdge(c, t, rng.Next(5, 16));
            g.AddEdge(d, t, rng.Next(5, 16));

            return g;
        }
    }
}