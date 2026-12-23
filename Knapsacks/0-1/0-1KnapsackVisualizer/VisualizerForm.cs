using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ZeroOneKnapsackVisualizer
{
    /// <summary>
    /// Knapsack Drawer Main GUI Window
    /// GUI Visualizer based on Windows Form, refecence on external Internet sources.
    /// https://zetcode.com/csharp/windowsforms/
    /// </summary>
    public class VisualizerForm : Form
    {
        private List<Item> _items = null!;
        private KnapsackContainer _knapsack = null!;
        private ZeroOneKnapsackSolver _solver = null!;

        private readonly Button _btnStep;
        private readonly Button _btnAutoPlay;
        private readonly Button _btnFinish;
        private readonly Button _btnReset;
        private readonly Button _btnRandomize;
        private readonly Label _lblStatus;
        private readonly System.Windows.Forms.Timer _autoTimer;

        private readonly Random _rng = new Random();

        private static readonly Color[] Palette =
        {
            Color.FromArgb(52, 152, 219),  // Blue
            Color.FromArgb(46, 204, 113),  // Green
            Color.FromArgb(155, 89, 182),  // Purple
            Color.FromArgb(230, 126, 34),  // Orange
            Color.FromArgb(231, 76, 60),   // Red
            Color.FromArgb(26, 188, 156),  // Cyan
            Color.FromArgb(241, 196, 15)   // Yellow
        };

        /// <summary>
        /// Initializes the main window, control bar, status bar, auto-play timer.
        /// </summary>
        public VisualizerForm()
        {
            Text = "(0-1 Knapsack) - Dynamic Programming Status Visualizer";
            Size = new Size(1220, 720);
            MinimumSize = new Size(1100, 660);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            DoubleBuffered = true;

            // Top Control Bar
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

            // Bottom Bar
            _lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 15, 0)
            };

            Controls.Add(topPanel);
            Controls.Add(_lblStatus);

            _autoTimer = new System.Windows.Forms.Timer { Interval = 220 };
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
                Font = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        /// <summary>
        /// Loads the default Item List, initializes the Knapsack solver, and refreshes the UI.
        /// </summary>
        /// <returns>void</returns>
        private void LoadDefaultScenario()
        {
            _items = new List<Item>
            {
                new Item(1, "Item A", 2, 3, Palette[0]),
                new Item(2, "Item B", 3, 4, Palette[1]),
                new Item(3, "Item C", 4, 5, Palette[2]),
                new Item(4, "Item D", 5, 8, Palette[3]),
                new Item(5, "Item E", 1, 2, Palette[4])
            };
            _knapsack = new KnapsackContainer(10);
            _solver = new ZeroOneKnapsackSolver(_items, _knapsack);
            UpdateUI();
        }

        private void OnRandomizeClick(object? sender, EventArgs e)
        {
            StopAutoPlay();
            int count = _rng.Next(4, 7);
            _items = new List<Item>();

            for (int i = 0; i < count; i++)
            {
                int w = _rng.Next(1, 6);
                int v = _rng.Next(2, 12);
                _items.Add(new Item(i + 1, $"Item {(char)('A' + i)}", w, v, Palette[i % Palette.Length]));
            }

            int cap = _rng.Next(8, 13);
            _knapsack = new KnapsackContainer(cap);
            _solver = new ZeroOneKnapsackSolver(_items, _knapsack);
            UpdateUI();
        }

        private void OnStepClick(object? sender, EventArgs e)
        {
            StopAutoPlay();
            _solver.Step();
            UpdateUI();
        }

        private void OnFinishClick(object? sender, EventArgs e)
        {
            StopAutoPlay();
            _solver.RunToCompletion();
            UpdateUI();
        }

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

        private void StopAutoPlay()
        {
            _autoTimer.Stop();
            _btnAutoPlay.Text = "Auto";
            _btnAutoPlay.BackColor = Color.FromArgb(39, 174, 96);
        }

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

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int panelTop = 80;
            int panelHeight = Math.Max(480, ClientSize.Height - 145);

            DrawAllItemsPanel(g, new Rectangle(20, panelTop, 235, panelHeight));
            DrawDPTablePanel(g, new Rectangle(270, panelTop, ClientSize.Width - 560, panelHeight));
            DrawKnapsackPanel(g, new Rectangle(ClientSize.Width - 275, panelTop, 255, panelHeight));
        }

        private void DrawAllItemsPanel(Graphics g, Rectangle bounds)
        {
            DrawCardBackground(g, bounds, "1. Item List (Taking 0 or 1)");

            using var fontTitle = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            using var fontSub = new Font("Microsoft YaHei UI", 8.5F);
            using var badgeFont = new Font("Microsoft YaHei UI", 8F, FontStyle.Bold);

            int y = bounds.Top + 48;
            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                var card = new Rectangle(bounds.Left + 12, y, bounds.Width - 24, 62);
                bool isActiveRow = _solver.Phase == SolverPhase.FillingTable && _solver.CurrentI == i + 1;
                bool isSelected = item.IsSelected;

                Color bgColor = isSelected
                    ? Color.FromArgb(232, 248, 245)
                    : (isActiveRow ? Color.FromArgb(254, 249, 231) : Color.FromArgb(248, 249, 250));
                Color borderColor = isSelected
                    ? Color.FromArgb(39, 174, 96)
                    : (isActiveRow ? Color.Orange : Color.LightGray);

                using (var bgBrush = new SolidBrush(bgColor))
                using (var borderPen = new Pen(borderColor, (isSelected || isActiveRow) ? 2f : 1f))
                {
                    g.FillRectangle(bgBrush, card);
                    g.DrawRectangle(borderPen, card);
                }

                using (var colorBrush = new SolidBrush(item.DisplayColor))
                {
                    g.FillRectangle(colorBrush, card.Left + 7, card.Top + 8, 10, card.Height - 16);
                }

                g.DrawString($"#{i + 1} {item.Name}", fontTitle, Brushes.Black, card.Left + 24, card.Top + 8);
                g.DrawString($"Weight W={item.Weight}  |  Value V={item.Value}", fontSub, Brushes.DimGray, card.Left + 24, card.Top + 32);

                if (isSelected)
                {
                    using var tagBrush = new SolidBrush(Color.FromArgb(39, 174, 96));
                    g.DrawString("✔ Selected", badgeFont, tagBrush, card.Right - 88, card.Top + 9);
                }

                y += 72;
            }
        }

        private void DrawDPTablePanel(Graphics g, Rectangle bounds)
        {
            string phaseTag = _solver.Phase switch
            {
                SolverPhase.FillingTable => "Filling up table",
                SolverPhase.Backtracking => "Backtracking table",
                _ => "Solver complete"
            };
            DrawCardBackground(g, bounds, $"2. DP Subproblem Matrix DP[i][j]  —  [{phaseTag}]");

            int rows = _solver.ItemCount + 1;
            int cols = _solver.Capacity + 1;

            int gridLeft = bounds.Left + 58;
            int gridTop = bounds.Top + 76;
            int availW = bounds.Width - 76;
            int availH = bounds.Height - 140;

            int cellW = Math.Max(28, availW / cols);
            int cellH = Math.Max(30, Math.Min(54, availH / rows));

            using var headerFont = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold);
            using var cellFont = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            // Draw Column
            using (var capLabelBrush = new SolidBrush(Color.FromArgb(52, 73, 94)))
            {
                g.DrawString("Capacity j →", headerFont, capLabelBrush, gridLeft, bounds.Top + 44);
                for (int j = 0; j < cols; j++)
                {
                    var colRect = new Rectangle(gridLeft + j * cellW, gridTop - 24, cellW, 22);
                    g.DrawString(j.ToString(), headerFont, capLabelBrush, colRect, sfCenter);
                }
            }

            // Data
            for (int i = 0; i < rows; i++)
            {
                string rowLabel = i == 0 ? "i = 0 (Empty)" : $"i = {i} (W:{_items[i - 1].Weight})";
                var rowRect = new Rectangle(bounds.Left + 6, gridTop + i * cellH, 50, cellH);
                g.DrawString(rowLabel, headerFont, Brushes.DarkSlateGray, rowRect, sfCenter);

                for (int j = 0; j < cols; j++)
                {
                    var rect = new Rectangle(gridLeft + j * cellW, gridTop + i * cellH, cellW, cellH);
                    bool computed = _solver.Computed[i, j];
                    bool isInBacktrack = _solver.BacktrackPath.Contains((i, j));
                    bool isCurrentBacktrack = _solver.Phase == SolverPhase.Backtracking && _solver.CurrentI == i && _solver.CurrentJ == j;
                    bool isDepSkip = _solver.DepSkip.HasValue && _solver.DepSkip.Value == (i, j);
                    bool isDepTake = _solver.DepTake.HasValue && _solver.DepTake.Value == (i, j);
                    bool isKeep = computed && i > 0 && _solver.KeepTable[i, j];

                    Color fill = Color.White;
                    Color border = Color.FromArgb(210, 215, 220);
                    float borderW = 1f;

                    if (!computed)
                    {
                        fill = Color.FromArgb(245, 246, 248);
                    }
                    else if (i == 0 || j == 0)
                    {
                        fill = Color.FromArgb(236, 240, 241);
                    }
                    else if (isKeep)
                    {
                        fill = Color.FromArgb(232, 248, 245); // Green BG means slected.
                    }

                    // Dep Hightlight
                    if (isDepSkip)
                    {
                        fill = Color.FromArgb(214, 234, 248); // Blue means not taking
                        border = Color.FromArgb(41, 128, 185);
                        borderW = 2f;
                    }
                    if (isDepTake)
                    {
                        fill = Color.FromArgb(235, 222, 240); // Purple means taking
                        border = Color.FromArgb(142, 68, 173);
                        borderW = 2f;
                    }

                    // Backtrack path Highlight
                    if (isInBacktrack)
                    {
                        fill = Color.FromArgb(254, 243, 199);
                        border = Color.FromArgb(217, 119, 6);
                        borderW = 2.5f;
                    }

                    // Focus Highlight
                    if (isCurrentBacktrack || (_solver.Phase == SolverPhase.FillingTable && i == _solver.CurrentI && j == _solver.CurrentJ))
                    {
                        border = Color.FromArgb(231, 76, 60);
                        borderW = 2.5f;
                    }

                    using (var fillBrush = new SolidBrush(fill))
                    using (var pen = new Pen(border, borderW))
                    {
                        g.FillRectangle(fillBrush, rect);
                        g.DrawRectangle(pen, rect);
                    }

                    if (computed)
                    {
                        string valText = _solver.DPTable[i, j].ToString();
                        Brush txtBrush = isInBacktrack ? Brushes.DarkRed : Brushes.Black;
                        g.DrawString(valText, cellFont, txtBrush, rect, sfCenter);
                    }
                }
            }

            // Bottom Bar
            int legendY = gridTop + rows * cellH + 18;
            if (legendY + 20 < bounds.Bottom)
            {
                DrawLegendItem(g, bounds.Left + 20, legendY, Color.FromArgb(214, 234, 248), Color.FromArgb(41, 128, 185), "Skip Path DP[i - 1][j]");
                DrawLegendItem(g, bounds.Left + 175, legendY, Color.FromArgb(235, 222, 240), Color.FromArgb(142, 68, 173), "Selected Path DP[i - 1][j - w]");
                DrawLegendItem(g, bounds.Left + 365, legendY, Color.FromArgb(254, 243, 199), Color.FromArgb(217, 119, 6), "Backtrack Path");
            }
        }

        private void DrawLegendItem(Graphics g, int x, int y, Color fill, Color border, string text)
        {
            using var brush = new SolidBrush(fill);
            using var pen = new Pen(border, 1.5f);
            using var font = new Font("Microsoft YaHei UI", 8.5F);
            g.FillRectangle(brush, x, y, 16, 16);
            g.DrawRectangle(pen, x, y, 16, 16);
            g.DrawString(text, font, Brushes.DarkSlateGray, x + 22, y);
        }

        private void DrawKnapsackPanel(Graphics g, Rectangle bounds)
        {
            DrawCardBackground(g, bounds, $"3. Knapsack Container (Capacity: {_knapsack.MaxCapacity})");

            using var fontBold = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            using var fontItem = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold);
            using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            int tankHeight = Math.Max(220, bounds.Height - 170);
            var tankRect = new Rectangle(bounds.Left + 42, bounds.Top + 55, bounds.Width - 84, tankHeight);

            using (var tankBg = new SolidBrush(Color.FromArgb(236, 240, 241)))
            using (var tankPen = new Pen(Color.FromArgb(52, 73, 94), 3f))
            {
                g.FillRectangle(tankBg, tankRect);
                g.DrawRectangle(tankPen, tankRect);
            }

            // From bottom to top, Draw the Items.
            int currentBottom = tankRect.Bottom;
            foreach (var item in _knapsack.PackedItems)
            {
                double ratio = (double)item.Weight / _knapsack.MaxCapacity;
                int itemH = Math.Max(22, (int)Math.Round(tankRect.Height * ratio));
                if (currentBottom - itemH < tankRect.Top) itemH = currentBottom - tankRect.Top;

                var itemRect = new Rectangle(tankRect.Left + 2, currentBottom - itemH, tankRect.Width - 4, itemH);
                using (var brush = new SolidBrush(item.DisplayColor))
                {
                    g.FillRectangle(brush, itemRect);
                }
                g.DrawRectangle(Pens.White, itemRect);

                string label = $"{item.Name} (W:{item.Weight}, V:{item.Value})";
                g.DrawString(label, fontItem, Brushes.White, itemRect, sfCenter);
                currentBottom -= itemH;
            }

            // Bottom Summary Bar
            int statsY = tankRect.Bottom + 18;
            g.DrawString($"Current Weight: {_knapsack.CurrentWeight} / {_knapsack.MaxCapacity}",
                fontBold, Brushes.DarkSlateGray, bounds.Left + 26, statsY);
            g.DrawString($"Final Value: {_knapsack.CurrentValue}",
                fontBold, Brushes.ForestGreen, bounds.Left + 26, statsY + 28);
        }

        /// <summary>
        /// Draws a white card container with a light border, header title, and horizontal divider line.
        /// </summary>
        /// <returns>void</returns>
        private void DrawCardBackground(Graphics g, Rectangle bounds, string title)
        {
            using var bgBrush = new SolidBrush(Color.White);
            using var borderPen = new Pen(Color.FromArgb(220, 224, 230), 1.5f);
            using var headerFont = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            using var titleBrush = new SolidBrush(Color.FromArgb(44, 62, 80));

            g.FillRectangle(bgBrush, bounds);
            g.DrawRectangle(borderPen, bounds);
            g.DrawString(title, headerFont, titleBrush, bounds.Left + 14, bounds.Top + 12);
            g.DrawLine(borderPen, bounds.Left, bounds.Top + 38, bounds.Right, bounds.Top + 38);
        }
    }
}