using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace ZeroOneKnapsackVisualizer
{
    public enum SolverPhase
    {
        FillingTable,
        Backtracking,
        Completed
    }

    public class ZeroOneKnapsackSolver
    {
        private readonly List<Item> _items;
        private readonly KnapsackContainer _knapsack;

        public int ItemCount => _items.Count;
        public int Capacity => _knapsack.MaxCapacity;

        public int[,] DPTable { get; private set; } = null!;
        
        public bool[,] KeepTable { get; private set; } = null!;

        public bool[,] Computed { get; private set; } = null!;

        public SolverPhase Phase { get; private set; }
        public int CurrentI { get; private set; }
        public int CurrentJ { get; private set; }

        public (int i, int j)? DepSkip { get; private set; }
        public (int i, int j)? DepTake { get; private set; }

        public HashSet<(int i, int j)> BacktrackPath { get; } = new HashSet<(int i, int j)>();

        public string LastActionDesc { get; private set; } = string.Empty;
        public bool IsCompleted => Phase == SolverPhase.Completed;

        public ZeroOneKnapsackSolver(IEnumerable<Item> items, KnapsackContainer knapsack)
        {
            _items = items.ToList();
            _knapsack = knapsack;
            Reset();
        }

        public void Reset()
        {
            _knapsack.Reset();
            foreach (var item in _items) item.Reset();

            int n = _items.Count;
            int w = _knapsack.MaxCapacity;

            DPTable =   new int[n + 1, w + 1];
            KeepTable = new bool[n + 1, w + 1];
            Computed =  new bool[n + 1, w + 1];
            BacktrackPath.Clear();

            for (int i = 0; i < n; i++)
            {
                Computed[i, 0] = true;
            }

            for (int j = 0; j < w; j++)
            {
                Computed[0, j] = true;
            }

            Phase = SolverPhase.FillingTable;
            CurrentI = 1;
            CurrentJ = 1;
            DepSkip = null;
            DepTake = null;

            LastActionDesc = "Initialize Complete. Row 0 and Column 0 are filled with 0's. Ready to fill in DP table.";
        }

        public bool Step()
        {
            if (Phase == SolverPhase.Completed) return false;

            if (Phase == SolverPhase.FillingTable)
            {
                return StepFillTable();
            }

            if (Phase == SolverPhase.Backtracking)
            {
                return StepBacktrack();
            }

            return false;
        }

        public bool StepFillTable()
        {
            int n = _items.Count;
            int cap = _knapsack.MaxCapacity;
            Item item = _items[CurrentI - 1];

            int i = CurrentI;
            int j = CurrentJ;

            DepSkip = (i - 1, j);
            int skipVal = DPTable[i - 1, j];

            if (j >= item.Weight)
            {
                DepTake = (i - 1, j - item.Weight);
                int takeVal = DPTable[i - 1, j - item.Weight] + item.Value;

                if (takeVal > skipVal)
                {
                    DPTable[i, j] = takeVal;
                    KeepTable[i, j] = true;
                    LastActionDesc = $"dp[{i},{j}] ({item.Name}, w={item.Weight}, v={item.Value}): (To Take = {takeVal}) > (To Skip = {skipVal}) → To Take {takeVal} [✔ Take]";
                }
                else
                {
                    DPTable[i, j] = skipVal;
                    KeepTable[i, j] = false;
                    LastActionDesc = $"dp[{i},{j}] ({item.Name}, w={item.Weight}, v={item.Value}): (To Take = {takeVal}) ≤ (To Skip = {skipVal}) → To Sikp {skipVal} [✖ Skip]";
                }
            }
            else
            {
                DepTake = null;
                DPTable[i, j] = skipVal;
                KeepTable[i, j] = false;
                LastActionDesc = $"dp[{i},{j}] ({item.Name}): Remaining Capacity: {j} < Item Weight: {item.Weight}, Can't be taken. Keeping the DP State[{i - 1},{j}] = {skipVal}";
            }

            Computed[i, j] = true;

            CurrentJ++;
            if (CurrentJ > cap)
            {
                CurrentJ = 1;
                CurrentI++;
            }

            if (CurrentI > n)
            {
                Phase = SolverPhase.Backtracking;
                CurrentI = n;
                CurrentJ = cap;
                DepSkip = null;
                DepTake = null;
                LastActionDesc += "| Table Filled! Starting from bottom right cornor again.";                
            }

            return true;
        }

        private bool StepBacktrack()
        {
            BacktrackPath.Add((CurrentI, CurrentJ));

            if (CurrentI == 0 || CurrentJ == 0)
            {
                Phase = SolverPhase.Completed;
                LastActionDescription = $"Backtracking Completed! 0-1 Knapsack Max Value: {_knapsack.CurrentValue}, Total Weight: {_knapsack.CurrentWeight}/{_knapsack.MaxCapacity}, Selected {_knapsack.PackedItems.Count} count Items.";
                return false;
            }

            Item item = _items[CurrentI - 1];
            if (KeepTable[CurrentI, CurrentJ])
            {
                _knapsack.TryAddItem(item);
                LastActionDescription = $"Backtracking ({CurrentI},{CurrentJ}): Keep = True, Select [{item.Name}] (W:{item.Weight}, V:{item.Value}), moving to ({CurrentI - 1},{CurrentJ - item.Weight})";
                CurrentJ -= item.Weight;
            }
            else
            {
                LastActionDescription = $"Backtracking ({CurrentI},{CurrentJ}): Keep = False, Skip [{item.Name}], moving upward ({CurrentI - 1},{CurrentJ})";
            }

            CurrentI--;
            if (CurrentI == 0 || CurrentJ == 0)
            {
                BacktrackPath.Add((CurrentI, CurrentJ));
                Phase = SolverPhase.Completed;
                LastActionDescription += $" | Solver successfully completed! Final Max Value: {_knapsack.CurrentValue}。";
            }

            return true;
        }

        public void RunToCompletion()
        {
            while (Phase != SolverPhase.Completed)
            {
                Step();
            }
        }
    }
}