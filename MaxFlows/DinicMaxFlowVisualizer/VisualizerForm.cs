using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace DinicMaxFlowVisualizer
{
    /// <summary>
    /// Dinic Max-Flow / Min-Cut Main GUI Window
    /// GUI Visualizer based on Windows Form, refecence on external Internet sources.
    /// https://zetcode.com/csharp/windowsforms/
    /// </summary>
    public class VisualizerForm : Form
    {
        private FlowGraph _graph = null!;
        private DinicSolver _solver = null!;

        private readonly Button _btnStep;
        private readonly Button _btnAutoPlay;
        private readonly Button _btnFinish;
        private readonly Button _btnReset;
        private readonly Button _btnRandomize;
        private readonly Label _lblStatus;
        private readonly System.Windows.Forms.Timer _autoTimer;

        private readonly Random _rng = new Random();

        /// <summary>
        /// Initializes the main window, control bar, status bar, auto-play timer, and loads the default flow network.
        /// </summary>
        public VisualizerForm()
        {
            Text = "Max-Flow / Min-Cut Visualizer";
            Size = new Size(1240, 740);
            MinimumSize = new Size(1100, 660);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            DoubleBuffered = true;

            // Top Control Bar (same layout & styling as previous VisualizerForm)
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(15, 12, 15, 10)
            };

            _btnStep = CreateStyledButton("Step", Color.FromArgb(41, 128, 185), 15);
            _btnAutoPlay = CreateStyledButton("Auto", Color.FromArgb(39, 174, 96), 165);
            _btnFinish = CreateStyledButton("Finish", Color.FromArgb(211, 84, 0), 315);
            _btnReset = CreateStyledButton("Reset", Color.FromArgb(127, 140, 141), 465);
            _btnRandomize = CreateStyledButton("Randomize", Color.FromArgb(142, 68, 173), 615);

            _btnStep.Click += OnStepClick;
            _btnAutoPlay.Click += OnAutoPlayClick;
            _btnFinish.Click += OnFinishClick;
            _btnReset.Click += OnResetClick;
            _btnRandomize.Click += OnRandomizeClick;

            topPanel.Controls.AddRange(new Control[] { _btnStep, _btnAutoPlay, _btnFinish, _btnReset, _btnRandomize });

            // Bottom Status Bar
            _lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 15, 0)
            };

            Controls.Add(topPanel);
            Controls.Add(_lblStatus);

            _autoTimer = new System.Windows.Forms.Timer { Interval = 750 };
            _autoTimer.Tick += (s, e) =>
            {
                if (!_solver.Step())
                {
                    StopAutoPlay();
                }
                UpdateUI();
            };

            LoadDefaultScenario();
        }

        /// <summary>
        /// Creates a styled flat button with consistent dimensions, font, and colors for the top control bar.
        /// </summary>
        /// <returns>A configured <see cref="Button"/> instance.</returns>
        private Button CreateStyledButton(string text, Color backColor, int left)
        {
            return new Button
            {
                Text = text,
                Left = left,
                Top = 12,
                Width = 138,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        /// <summary>
        /// Loads the default flow network, initializes the Dinic solver, and refreshes the UI.
        /// </summary>
        /// <returns>void</returns>
        private void LoadDefaultScenario()
        {
            _graph = FlowGraph.CreateDefaultGraph();
            _solver = new DinicSolver(_graph);
            UpdateUI();
        }

        /// <summary>
        /// Stops auto-play, generates a random layered flow network, resets the solver, and refreshes the UI.
        /// </summary>
        /// <returns>void</returns>
        private void OnRandomizeClick(object? sender, EventArgs e)
        {
            StopAutoPlay();
            _graph = FlowGraph.CreateRandomGraph(_rng);
            _solver = new DinicSolver(_graph);
            UpdateUI();
        }

        /// <summary>
        /// Stops auto-play, advances Dinic's algorithm by one step, and refreshes the UI.
        /// </summary>
        /// <returns>void</returns>
        private void OnStepClick(object? sender, EventArgs e)
        {
            StopAutoPlay();
            _solver.Step();
            UpdateUI();
        }

        /// <summary>
        /// Stops auto-play, runs Dinic's algorithm to completion, and refreshes the UI.
        /// </summary>
        /// <returns>void</returns>
        private void OnFinishClick(object? sender, EventArgs e)
        {
            StopAutoPlay();
            _solver.RunToCompletion();
            UpdateUI();
        }

        /// <summary>
        /// Toggles automatic step-by-step playback. Resets the solver first if the algorithm has already completed.
        /// </summary>
        /// <returns>void</returns>
        private void OnAutoPlayClick(object? sender, EventArgs e)
        {
            if (_autoTimer.Enabled)
            {
                StopAutoPlay();
            }
            else
            {
                if (_solver.IsCompleted) _solver.Reset();
                _autoTimer.Start();
                _btnAutoPlay.Text = "Pause";
                _btnAutoPlay.BackColor = Color.FromArgb(192, 57, 43);
            }
        }

        /// <summary>
        /// Stops the auto-play timer and restores the Auto button text and color.
        /// </summary>
        /// <returns>void</returns>
        private void StopAutoPlay()
        {
            _autoTimer.Stop();
            _btnAutoPlay.Text = "Auto";
            _btnAutoPlay.BackColor = Color.FromArgb(39, 174, 96);
        }

        /// <summary>
        /// Stops auto-play, resets the solver and graph flows to their initial state, and refreshes the UI.
        /// </summary>
        /// <returns>void</returns>
        private void OnResetClick(object? sender, EventArgs e)
        {
            StopAutoPlay();
            _solver.Reset();
            UpdateUI();
        }

        /// <summary>
        /// Updates the bottom status label with the latest solver message and triggers a window repaint.
        /// </summary>
        /// <returns>void</returns>
        private void UpdateUI()
        {
            _lblStatus.Text = "  " + _solver.LastActionDesc;
            Invalidate();
        }

        /// <summary>
        /// Enables anti-aliasing, computes responsive panel bounds, and draws all three UI panels.
        /// </summary>
        /// <returns>void</returns>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int panelTop = 80;
            int panelHeight = Math.Max(480, ClientSize.Height - 145);

            DrawStatusPanel(g, new Rectangle(20, panelTop, 250, panelHeight));
            DrawNetworkPanel(g, new Rectangle(285, panelTop, ClientSize.Width - 575, panelHeight));
            DrawEdgeTablePanel(g, new Rectangle(ClientSize.Width - 275, panelTop, 255, panelHeight));
        }

        /// <summary>
        /// Draws the left panel showing the current iteration, phase, max flow, min-cut capacity, BFS queue, and node levels.
        /// </summary>
        /// <returns>void</returns>
        private void DrawStatusPanel(Graphics g, Rectangle bounds)
        {
            DrawCardBackground(g, bounds, "1. Dinic State & BFS Queue");

            using var fontLabel = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using var fontVal = new Font("Segoe UI", 10F);
            using var fontSmall = new Font("Segoe UI", 8.5F);

            int x = bounds.Left + 15;
            int y = bounds.Top + 52;

            string phaseText = _solver.Phase switch
            {
                DinicPhase.BfsStart => "BFS Ready",
                DinicPhase.BfsRunning => "BFS Layering",
                DinicPhase.DfsRunning => "DFS Blocking Flow",
                _ => "Completed (Min-Cut)"
            };

            g.DrawString($"Iteration: {_solver.Iteration}", fontLabel, Brushes.DarkSlateGray, x, y);
            y += 26;
            g.DrawString($"Phase: {phaseText}", fontLabel, Brushes.RoyalBlue, x, y);
            y += 26;
            g.DrawString($"Current Max Flow: {_solver.MaxFlow}", fontLabel, Brushes.ForestGreen, x, y);
            y += 26;

            if (_solver.LastBottleneck > 0)
            {
                g.DrawString($"Last Bottleneck: +{_solver.LastBottleneck}", fontLabel, Brushes.DarkOrange, x, y);
                y += 26;
            }

            if (_solver.IsCompleted)
            {
                g.DrawString($"Min-Cut Capacity: {_solver.MinCutCapacity}", fontLabel, Brushes.Crimson, x, y);
                y += 26;
            }

            y += 12;
            g.DrawString("BFS Queue:", fontLabel, Brushes.Black, x, y);
            y += 24;

            var queue = _solver.BfsQueueSnapshot;
            string queueText = queue.Count > 0 ? string.Join(" → ", queue.Select(n => n.Name)) : "(Empty)";
            var qRect = new Rectangle(x, y, bounds.Width - 30, 38);
            using (var bg = new SolidBrush(Color.FromArgb(232, 244, 253)))
            using (var pen = new Pen(Color.FromArgb(41, 128, 185), 1.5f))
            {
                g.FillRectangle(bg, qRect);
                g.DrawRectangle(pen, qRect);
            }
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(queueText, fontVal, Brushes.DarkBlue, qRect, sf);
            }

            y += 56;
            g.DrawString("Node Levels (BFS):", fontLabel, Brushes.Black, x, y);
            y += 24;

            foreach (var node in _graph.Nodes)
            {
                string lvlText = node.Level >= 0 ? $"Level {node.Level}" : "Unreachable (-1)";
                string cutTag = _solver.IsCompleted ? (node.IsInMinCut ? " [S-side]" : " [T-side]") : "";
                Brush b = node.Level >= 0 ? Brushes.DarkSlateGray : Brushes.Gray;
                if (_solver.IsCompleted && node.IsInMinCut) b = Brushes.DarkBlue;

                g.DrawString($"• {node.Name}: {lvlText}{cutTag}", fontSmall, b, x + 4, y);
                y += 22;
            }
        }

        /// <summary>
        /// Draws the center panel containing the flow network graph, node levels, edge states, and color legend.
        /// </summary>
        /// <returns>void</returns>
        private void DrawNetworkPanel(Graphics g, Rectangle bounds)
        {
            DrawCardBackground(g, bounds, "2. Flow Network (Level Graph & Residual Edges)");

            var canvas = new Rectangle(bounds.Left + 24, bounds.Top + 56, bounds.Width - 48, bounds.Height - 120);
            int nodeRadius = 24;

            PointF GetScreenPos(Node n) => new PointF(
                canvas.Left + n.NormalizedPos.X * canvas.Width,
                canvas.Top + n.NormalizedPos.Y * canvas.Height
            );

            // Draw directed edges first
            foreach (var edge in _graph.ForwardEdges)
            {
                PointF p1 = GetScreenPos(edge.From);
                PointF p2 = GetScreenPos(edge.To);

                bool isOnActivePath = _solver.ActivePathEdges.Contains(edge);
                bool isMinCut = _solver.IsCompleted && edge.IsMinCutEdge;
                bool isLevelEdge = edge.From.Level >= 0 && edge.To.Level == edge.From.Level + 1 && edge.ResidualCapacity > 0;

                Color edgeColor = Color.FromArgb(149, 165, 166);
                float width = 2f;
                DashStyle dash = DashStyle.Solid;

                if (isMinCut)
                {
                    edgeColor = Color.FromArgb(192, 57, 43);
                    width = 3.5f;
                    dash = DashStyle.Dash;
                }
                else if (isOnActivePath)
                {
                    edgeColor = Color.FromArgb(230, 126, 34);
                    width = 3.8f;
                }
                else if (edge.IsSaturated)
                {
                    edgeColor = Color.FromArgb(52, 73, 94);
                    width = 2.5f;
                }
                else if (isLevelEdge)
                {
                    edgeColor = Color.FromArgb(41, 128, 185);
                    width = 2.5f;
                }

                DrawDirectedEdge(g, p1, p2, nodeRadius, $"{edge.Flow}/{edge.Capacity}", edgeColor, width, dash, isMinCut);
            }

            // Draw nodes
            using var nodeFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            using var lvlFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            foreach (var node in _graph.Nodes)
            {
                PointF p = GetScreenPos(node);
                var rect = new RectangleF(p.X - nodeRadius, p.Y - nodeRadius, nodeRadius * 2, nodeRadius * 2);

                Color fill = Color.White;
                Color border = Color.FromArgb(127, 140, 141);
                float borderW = 2f;

                if (_solver.IsCompleted)
                {
                    fill = node.IsInMinCut ? Color.FromArgb(214, 234, 248) : Color.FromArgb(250, 219, 216);
                    border = node.IsInMinCut ? Color.FromArgb(41, 128, 185) : Color.FromArgb(192, 57, 43);
                    borderW = 2.5f;
                }
                else if (node == _solver.ActiveBfsNode)
                {
                    fill = Color.FromArgb(254, 243, 199);
                    border = Color.FromArgb(217, 119, 6);
                    borderW = 3f;
                }
                else if (node.Role == NodeRole.Source)
                {
                    fill = Color.FromArgb(212, 239, 223);
                    border = Color.FromArgb(39, 174, 96);
                    borderW = 2.5f;
                }
                else if (node.Role == NodeRole.Sink)
                {
                    fill = Color.FromArgb(235, 222, 240);
                    border = Color.FromArgb(142, 68, 173);
                    borderW = 2.5f;
                }
                else if (node.Level >= 0)
                {
                    fill = Color.FromArgb(235, 245, 251);
                    border = Color.FromArgb(41, 128, 185);
                }

                using (var fillBrush = new SolidBrush(fill))
                using (var pen = new Pen(border, borderW))
                {
                    g.FillEllipse(fillBrush, rect);
                    g.DrawEllipse(pen, rect);
                }

                g.DrawString(node.Name, nodeFont, Brushes.Black, rect, sfCenter);

                if (node.Level >= 0)
                {
                    var badge = new RectangleF(p.X - 18, p.Y - nodeRadius - 18, 36, 16);
                    using var badgeBrush = new SolidBrush(Color.FromArgb(44, 62, 80));
                    g.FillRectangle(badgeBrush, badge);
                    g.DrawString($"L={node.Level}", lvlFont, Brushes.White, badge, sfCenter);
                }
            }

            // Legend bar
            int legendY = bounds.Bottom - 40;
            DrawLegendItem(g, bounds.Left + 20, legendY, Color.FromArgb(41, 128, 185), Color.FromArgb(41, 128, 185), "Level Graph Edge");
            DrawLegendItem(g, bounds.Left + 155, legendY, Color.FromArgb(230, 126, 34), Color.FromArgb(230, 126, 34), "Active DFS Path");
            DrawLegendItem(g, bounds.Left + 285, legendY, Color.FromArgb(52, 73, 94), Color.FromArgb(52, 73, 94), "Saturated");
            DrawLegendItem(g, bounds.Left + 385, legendY, Color.FromArgb(192, 57, 43), Color.FromArgb(192, 57, 43), "Min-Cut Edge");
        }

        /// <summary>
        /// Draws a single directed edge with an arrowhead and an offset flow/capacity label.
        /// </summary>
        /// <returns>void</returns>
        private void DrawDirectedEdge(Graphics g, PointF p1, PointF p2, float radius, string label, Color color, float width, DashStyle dash, bool isMinCut)
        {
            float dx = p2.X - p1.X;
            float dy = p2.Y - p1.Y;
            float dist = MathF.Sqrt(dx * dx + dy * dy);
            if (dist < 1f) return;

            float ux = dx / dist;
            float uy = dy / dist;

            PointF start = new PointF(p1.X + ux * radius, p1.Y + uy * radius);
            PointF end = new PointF(p2.X - ux * radius, p2.Y - uy * radius);

            using (var pen = new Pen(color, width) { DashStyle = dash })
            {
                pen.CustomEndCap = new AdjustableArrowCap(4.5f, 5.5f, true);
                g.DrawLine(pen, start, end);
            }

            // Place label slightly offset from midpoint
            PointF mid = new PointF((start.X + end.X) / 2f, (start.Y + end.Y) / 2f);
            float perpX = -uy * 13f;
            float perpY = ux * 13f;
            PointF labelCenter = new PointF(mid.X + perpX, mid.Y + perpY);

            string text = isMinCut ? $"{label} [CUT]" : label;
            using var font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            SizeF size = g.MeasureString(text, font);
            var bgRect = new RectangleF(labelCenter.X - size.Width / 2f - 2, labelCenter.Y - size.Height / 2f, size.Width + 4, size.Height);

            using (var bgBrush = new SolidBrush(Color.White))
            using (var textBrush = new SolidBrush(isMinCut ? Color.Crimson : Color.FromArgb(44, 62, 80)))
            {
                g.FillRectangle(bgBrush, bgRect);
                g.DrawString(text, font, textBrush, bgRect.Left + 2, bgRect.Top);
            }
        }

        /// <summary>
        /// Draws the right panel listing every forward edge's flow, capacity, and current status.
        /// </summary>
        /// <returns>void</returns>
        private void DrawEdgeTablePanel(Graphics g, Rectangle bounds)
        {
            DrawCardBackground(g, bounds, "3. Edge Flow & Min-Cut");

            using var fontRow = new Font("Segoe UI", 9F, FontStyle.Bold);
            using var fontSub = new Font("Segoe UI", 8.5F);

            int y = bounds.Top + 48;
            foreach (var edge in _graph.ForwardEdges)
            {
                var rowRect = new Rectangle(bounds.Left + 12, y, bounds.Width - 24, 34);
                bool isMinCut = _solver.IsCompleted && edge.IsMinCutEdge;
                bool isActive = _solver.ActivePathEdges.Contains(edge);

                Color bg = isMinCut
                    ? Color.FromArgb(253, 237, 236)
                    : (isActive ? Color.FromArgb(254, 245, 231) : Color.FromArgb(248, 249, 250));
                Color border = isMinCut
                    ? Color.FromArgb(192, 57, 43)
                    : (isActive ? Color.Orange : Color.LightGray);

                using (var bgBrush = new SolidBrush(bg))
                using (var pen = new Pen(border, (isMinCut || isActive) ? 1.8f : 1f))
                {
                    g.FillRectangle(bgBrush, rowRect);
                    g.DrawRectangle(pen, rowRect);
                }

                string status = isMinCut ? "CUT" : (edge.IsSaturated ? "FULL" : $"rem {edge.ResidualCapacity}");
                g.DrawString($"{edge.From.Name} → {edge.To.Name}", fontRow, Brushes.Black, rowRect.Left + 10, rowRect.Top + 7);
                g.DrawString($"{edge.Flow}/{edge.Capacity}  ({status})", fontSub,
                    isMinCut ? Brushes.Crimson : Brushes.DarkSlateGray, rowRect.Right - 108, rowRect.Top + 8);

                y += 42;
            }
        }

        /// <summary>
        /// Draws a single color swatch and label entry for the graph legend.
        /// </summary>
        /// <returns>void</returns>
        private void DrawLegendItem(Graphics g, int x, int y, Color fill, Color border, string text)
        {
            using var brush = new SolidBrush(fill);
            using var pen = new Pen(border, 1.5f);
            using var font = new Font("Segoe UI", 8.5F);
            g.FillRectangle(brush, x, y, 16, 16);
            g.DrawRectangle(pen, x, y, 16, 16);
            g.DrawString(text, font, Brushes.DarkSlateGray, x + 22, y);
        }

        /// <summary>
        /// Draws a white card container with a light border, header title, and horizontal divider line.
        /// </summary>
        /// <returns>void</returns>
        private void DrawCardBackground(Graphics g, Rectangle bounds, string title)
        {
            using var bgBrush = new SolidBrush(Color.White);
            using var borderPen = new Pen(Color.FromArgb(220, 224, 230), 1.5f);
            using var headerFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            using var titleBrush = new SolidBrush(Color.FromArgb(44, 62, 80));

            g.FillRectangle(bgBrush, bounds);
            g.DrawRectangle(borderPen, bounds);
            g.DrawString(title, headerFont, titleBrush, bounds.Left + 14, bounds.Top + 12);
            g.DrawLine(borderPen, bounds.Left, bounds.Top + 38, bounds.Right, bounds.Top + 38);
        }
    }
}
