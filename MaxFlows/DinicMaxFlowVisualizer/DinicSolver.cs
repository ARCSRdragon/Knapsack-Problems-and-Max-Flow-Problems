using System.Collections.Generic;
using System.Linq;

namespace DinicMaxFlowVisualizer
{
    public enum DinicPhase
    {
        BfsStart,
        BfsRunning,
        DfsRunning,
        Completed
    }

    /// <summary>
    /// Step-by-step Dinic Max-Flow / Min-Cut solver combining BFS level graphs and DFS blocking flows.
    /// </summary>
    public class DinicSolver
    {
        private readonly FlowGraph _graph;
        private readonly Queue<Node> _bfsQueue = new Queue<Node>();
        private int[] _ptr = null!;

        public FlowGraph Graph => _graph;
        public DinicPhase Phase { get; private set; }
        public int MaxFlow { get; private set; }
        public int MinCutCapacity { get; private set; }
        public int Iteration { get; private set; }
        public int LastBottleneck { get; private set; }

        public Node? ActiveBfsNode { get; private set; }
        public IReadOnlyCollection<Node> BfsQueueSnapshot => _bfsQueue.ToList().AsReadOnly();
        public List<Edge> ActivePathEdges { get; } = new List<Edge>();

        public string LastActionDesc { get; private set; } = string.Empty;
        public bool IsCompleted => Phase == DinicPhase.Completed;

        public DinicSolver(FlowGraph graph)
        {
            _graph = graph;
            Reset();
        }

        public void Reset()
        {
            _graph.ResetFlows();
            _bfsQueue.Clear();
            ActivePathEdges.Clear();
            ActiveBfsNode = null;
            _ptr = new int[_graph.Nodes.Count];

            MaxFlow = 0;
            MinCutCapacity = 0;
            Iteration = 0;
            LastBottleneck = 0;
            Phase = DinicPhase.BfsStart;

            LastActionDesc = "Ready: Click Step or Auto to start Dinic's Algorithm (BFS level graph + DFS blocking flow).";
        }

        public bool Step()
        {
            if (Phase == DinicPhase.Completed) return false;

            return Phase switch
            {
                DinicPhase.BfsStart => StartBfsPhase(),
                DinicPhase.BfsRunning => StepBfs(),
                DinicPhase.DfsRunning => StepDfs(),
                _ => false
            };
        }

        private bool StartBfsPhase()
        {
            ActivePathEdges.Clear();
            LastBottleneck = 0;
            Iteration++;

            foreach (var node in _graph.Nodes)
            {
                node.Level = -1;
            }

            _bfsQueue.Clear();
            _graph.Source.Level = 0;
            _bfsQueue.Enqueue(_graph.Source);
            ActiveBfsNode = _graph.Source;
            Phase = DinicPhase.BfsRunning;

            LastActionDesc = $"[Iteration {Iteration} - BFS] Initialized Source {_graph.Source.Name} at Level 0. Enqueued {_graph.Source.Name}.";
            return true;
        }

        private bool StepBfs()
        {
            if (_bfsQueue.Count > 0)
            {
                Node u = _bfsQueue.Dequeue();
                ActiveBfsNode = u;

                var discovered = new List<string>();
                foreach (var edge in _graph.Adjacency[u.Id])
                {
                    if (edge.ResidualCapacity > 0 && edge.To.Level == -1)
                    {
                        edge.To.Level = u.Level + 1;
                        _bfsQueue.Enqueue(edge.To);
                        discovered.Add($"{edge.To.Name}(L{edge.To.Level})");
                    }
                }

                LastActionDesc = discovered.Count > 0
                    ? $"[BFS] Popped {u.Name} (L{u.Level}) -> Discovered: {string.Join(", ", discovered)}."
                    : $"[BFS] Popped {u.Name} (L{u.Level}) -> No new unvisited residual neighbors.";
                return true;
            }

            // BFS Queue is empty: check if Sink was reached
            ActiveBfsNode = null;
            if (_graph.Sink.Level == -1)
            {
                FinalizeMinCut();
                return false;
            }

            Array.Fill(_ptr, 0);
            Phase = DinicPhase.DfsRunning;
            LastActionDesc = $"[BFS Complete] Level graph built! Sink {_graph.Sink.Name} reached at Level {_graph.Sink.Level}. Starting DFS phase.";
            return true;
        }

        private bool StepDfs()
        {
            ActivePathEdges.Clear();
            var path = new List<Edge>();

            int pushed = DfsFindPath(_graph.Source, int.MaxValue, path);
            if (pushed > 0)
            {
                ActivePathEdges.AddRange(path);
                MaxFlow += pushed;
                LastBottleneck = pushed;

                string pathText = _graph.Source.Name + " -> " + string.Join(" -> ", path.Select(e => e.To.Name));
                LastActionDesc = $"[DFS Push] Augmenting path: {pathText} | Bottleneck: +{pushed} | Total Flow: {MaxFlow}";
                return true;
            }

            // No more augmenting paths in this level graph -> start next BFS phase
            LastBottleneck = 0;
            Phase = DinicPhase.BfsStart;
            LastActionDesc = $"[DFS Blocking Flow Done] No more paths in Level Graph {Iteration}. Preparing next BFS.";
            return true;
        }

        private int DfsFindPath(Node u, int pushed, List<Edge> path)
        {
            if (pushed == 0) return 0;
            if (u == _graph.Sink) return pushed;

            var adj = _graph.Adjacency[u.Id];
            for (; _ptr[u.Id] < adj.Count; _ptr[u.Id]++)
            {
                Edge edge = adj[_ptr[u.Id]];
                if (edge.To.Level != u.Level + 1 || edge.ResidualCapacity <= 0)
                    continue;

                int tr = DfsFindPath(edge.To, Math.Min(pushed, edge.ResidualCapacity), path);
                if (tr == 0) continue;

                edge.Flow += tr;
                edge.Reverse.Flow -= tr;
                path.Insert(0, edge);
                return tr;
            }

            return 0;
        }

        private void FinalizeMinCut()
        {
            MinCutCapacity = 0;
            foreach (var node in _graph.Nodes)
            {
                // Nodes with Level != -1 in the failed BFS belong to the S-side of the Min-Cut
                node.IsInMinCut = node.Level != -1;
            }

            var cutNames = new List<string>();
            foreach (var edge in _graph.ForwardEdges)
            {
                if (edge.IsMinCutEdge)
                {
                    MinCutCapacity += edge.Capacity;
                    cutNames.Add($"{edge.From.Name}->{edge.To.Name}({edge.Capacity})");
                }
            }

            Phase = DinicPhase.Completed;
            LastActionDesc = $"[Completed] Sink unreachable! Max Flow = {MaxFlow} | Min-Cut Capacity = {MinCutCapacity} | Cut Edges: {string.Join(", ", cutNames)}";
        }

        public void RunToCompletion()
        {
            while (Phase != DinicPhase.Completed)
            {
                Step();
            }
        }
    }
}