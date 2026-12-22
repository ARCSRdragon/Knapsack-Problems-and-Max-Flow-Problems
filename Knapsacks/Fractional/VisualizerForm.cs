using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FractionalKnapsackVisualizer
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
        private FractionalKnapsackSolver _solver = null!;

        private readonly Button _btnStep;
        private readonly Button _btnAutoPlay;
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
            Text = "Fractional Knapsack Visualizer";
            Size = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            DoubleBuffered = true; // Anti Flashing, by the C# library reference.

            // Initialize the top components.
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(15, 12, 15, 10)
            };

            _btnStep = CreateStyledButton("Step", Color.FromArgb(41, 128, 185), 15);
            _btnAutoPlay = CreateStyledButton("Auto", Color.FromArgb(39, 174, 96), 165);
            _btnReset = CreateStyledButton("Reset", Color.FromArgb(127, 140, 141), 315);
            _btnRandomize = CreateStyledButton("Randomize", Color.FromArgb(142, 68, 173), 465);

            _btnStep.Click += OnStepClick;
            _btnAutoPlay.Click += OnAutoPlayClick;
            _btnReset.Click += OnResetClick;
            _btnRandomize.Click += OnRandomizeClick;

            topPanel.Controls.AddRange(new Control[] { _btnStep, _btnAutoPlay, _btnReset, _btnRandomize });

            // Initialize the bottom components.
            _lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 15, 0)
            };

            Controls.Add(topPanel);
            Controls.Add(_lblStatus);

            _autoTimer = new System.Windows.Forms.Timer { Interval = 1100 };
            _autoTimer.Tick += (s, e) =>
            {
                if (!_solver.Step())
                {
                    StopAutoPlay();
                }
                UpdateUI();
            };

            // Load default example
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
                new Item(1, "A (Gold)", 10, 60, Palette[0]),
                new Item(2, "B (CPU)", 20, 100, Palette[1]),
                new Item(3, "C (Gold Ore)", 30, 120, Palette[2]),
                new Item(4, "D (Aluminium)", 15, 45, Palette[3]),
                new Item(5, "E (Scraps)", 25, 50, Palette[4])
            };
            _knapsack = new KnapsackContainer(50.0);
            _solver = new FractionalKnapsackSolver(_items, _knapsack);
            UpdateUI();
        }

        private void OnRandomizeClick(object? sender, EventArgs e)
        {
            StopAutoPlay();
            int count = _rng.Next(5, 8);
            _items = new List<Item>();
            double totalWeight = 0;

            for (int i = 0; i < count; i++)
            {
                double w = _rng.Next(8, 32);
                double v = _rng.Next(20, 150);
                totalWeight += w;
                _items.Add(new Item(i + 1, $"Item {(char)('A' + i)}", w, v, Palette[i % Palette.Length]));
            }

            double cap = Math.Round(totalWeight * 0.55);

            _knapsack = new KnapsackContainer(cap);
            _solver = new FractionalKnapsackSolver(_items, _knapsack);
            UpdateUI();
        }

        private void OnStepClick(object? sender, EventArgs e)
        {
            StopAutoPlay();
            _solver.Step();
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
                _btnAutoPlay.BackColor = Color.FromArgb(211, 84, 0);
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
            _lblStatus.Text = "  " + _solver.LastAction;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawAllItemsPanel(g, new Rectangle(25, 80, 300, 520));
            DrawPriorityQueuePanel(g, new Rectangle(350, 80, 310, 520));
            DrawKnapsackPanel(g, new Rectangle(685, 80, 300, 520));
        }

        private void DrawAllItemsPanel(Graphics g, Rectangle bounds)
        {
            DrawCardBackground(g, bounds, "1. Original Items List (in ID order)");

            using var fontTitle = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            using var fontSub = new Font("Microsoft YaHei UI", 8.5F);

            int y = bounds.Top + 45;
            foreach (var item in _items)
            {
                var card = new Rectangle(bounds.Left + 15, y, bounds.Width - 30, 62);
                bool isInspecting = _solver.CurrentInspectingItem == item;

                using (var bgBrush = new SolidBrush(isInspecting ? Color.FromArgb(254, 249, 231) : Color.FromArgb(248, 249, 250)))
                using (var borderPen = new Pen(isInspecting ? Color.Orange : Color.LightGray, isInspecting ? 2f : 1f))
                {
                    g.FillRectangle(bgBrush, card);
                    g.DrawRectangle(borderPen, card);
                }

                // Color Block
                using (var colorBrush = new SolidBrush(item.DisplayColor))
                {
                    g.FillRectangle(colorBrush, card.Left + 8, card.Top + 8, 12, card.Height - 16);
                }

                // Text
                g.DrawString($"{item.Name}  [Density: {item.ValueDensity:F2}]", fontTitle, Brushes.Black, card.Left + 28, card.Top + 7);
                g.DrawString($"Weight: {item.Weight:F1} | Value: {item.Value:F1} | Taken: {item.PackedFraction * 100:F0}%",
                    fontSub, Brushes.DimGray, card.Left + 28, card.Top + 28);

                // Consume Bar
                var barBg = new Rectangle(card.Left + 28, card.Top + 48, card.Width - 40, 6);
                g.FillRectangle(Brushes.Gainsboro, barBg);
                if (item.PackedFraction > 0)
                {
                    var barFill = new Rectangle(barBg.Left, barBg.Top, (int)(barBg.Width * item.PackedFraction), barBg.Height);
                    using var fillBrush = new SolidBrush(item.DisplayColor);
                    g.FillRectangle(fillBrush, barFill);
                }

                y += 70;
            }
        }

        private void DrawPriorityQueuePanel(Graphics g, Rectangle bounds)
        {
            DrawCardBackground(g, bounds, "2. PriorityQueue");

            var orderedQueue = _solver.GetOrderedQueueSnapshot();
            using var fontTitle = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            using var fontSub = new Font("Microsoft YaHei UI", 8.5F);

            if (orderedQueue.Count == 0)
            {
                g.DrawString("Empty", fontTitle, Brushes.Gray, bounds.Left + 75, bounds.Top + 240);
                return;
            }

            int y = bounds.Top + 45;
            for (int i = 0; i < orderedQueue.Count; i++)
            {
                var item = orderedQueue[i];
                var nodeRect = new Rectangle(bounds.Left + 20, y, bounds.Width - 40, 56);
                bool isHead = (i == 0);

                using (var bgBrush = new SolidBrush(isHead ? Color.FromArgb(232, 248, 245) : Color.White))
                using (var pen = new Pen(isHead ? Color.FromArgb(26, 188, 156) : Color.Silver, isHead ? 2f : 1f))
                {
                    g.FillRectangle(bgBrush, nodeRect);
                    g.DrawRectangle(pen, nodeRect);
                }

                string tag = isHead ? "Next" : $"#{i + 1}";
                g.DrawString($"{tag}: {item.Name}", fontTitle, Brushes.Black, nodeRect.Left + 10, nodeRect.Top + 7);
                g.DrawString($"V/W Density = {item.ValueDensity:F2}  (W:{item.Weight:F0}, V:{item.Value:F0})",
                    fontSub, Brushes.DarkSlateGray, nodeRect.Left + 10, nodeRect.Top + 30);

                y += 66;
            }
        }

        private void DrawKnapsackPanel(Graphics g, Rectangle bounds)
        {
            DrawCardBackground(g, bounds, $"3. Knapsack (Max Capacity: {_knapsack.MaxCapacity:F1})");

            using var fontBold = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            using var fontSlice = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold);

            // Frame
            var tankRect = new Rectangle(bounds.Left + 45, bounds.Top + 55, bounds.Width - 90, 360);
            using (var tankBgBrush = new SolidBrush(Color.FromArgb(236, 240, 241)))
            using (var tankPen = new Pen(Color.FromArgb(52, 73, 94), 3f))
            {
                g.FillRectangle(tankBgBrush, tankRect);
                g.DrawRectangle(tankPen, tankRect);
            }

            // Item slices
            int currentBottom = tankRect.Bottom;
            foreach (var slice in _knapsack.Slices)
            {
                double ratio = slice.TakenWeight / _knapsack.MaxCapacity;
                int sliceHeight = Math.Max(18, (int)Math.Round(tankRect.Height * ratio));
                if (currentBottom - sliceHeight < tankRect.Top)
                    sliceHeight = currentBottom - tankRect.Top;

                var sliceRect = new Rectangle(tankRect.Left + 2, currentBottom - sliceHeight, tankRect.Width - 4, sliceHeight);

                using (var brush = new SolidBrush(slice.SourceItem.DisplayColor))
                {
                    g.FillRectangle(brush, sliceRect);
                }
                g.DrawRectangle(Pens.White, sliceRect);

                // Draw a dash line if sliced
                string sliceLabel = slice.Fraction < 0.999
                    ? $"{slice.SourceItem.Name} [{slice.Fraction * 100:F0}% Slices] (+{slice.TakenValue:F1})"
                    : $"{slice.SourceItem.Name} [100%] (+{slice.TakenValue:F1})";

                g.DrawString(sliceLabel, fontSlice, Brushes.White, sliceRect.Left + 6, sliceRect.Top + (sliceHeight / 2) - 7);
                currentBottom -= sliceHeight;
            }

            // Summary
            int statsY = tankRect.Bottom + 18;
            g.DrawString($"Current Weight: {_knapsack.CurrentWeight:F1} / {_knapsack.MaxCapacity:F1}",
                fontBold, Brushes.DarkSlateGray, bounds.Left + 30, statsY);
            g.DrawString($"Current Value: {_knapsack.CurrentValue:F2}",
                fontBold, Brushes.ForestGreen, bounds.Left + 30, statsY + 28);
        }

        private void DrawCardBackground(Graphics g, Rectangle bounds, string title)
        {
            using var bgBrush = new SolidBrush(Color.White);
            using var borderPen = new Pen(Color.FromArgb(220, 224, 230), 1.5f);
            using var headerFont = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
            using var titleBrush = new SolidBrush(Color.FromArgb(44, 62, 80));

            g.FillRectangle(bgBrush, bounds);
            g.DrawRectangle(borderPen, bounds);
            g.DrawString(title, headerFont, titleBrush, bounds.Left + 15, bounds.Top + 12);
            g.DrawLine(borderPen, bounds.Left, bounds.Top + 38, bounds.Right, bounds.Top + 38);
        }
    }
}