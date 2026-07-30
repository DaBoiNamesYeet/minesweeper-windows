using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MinesweeperGame
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    internal sealed class Difficulty
    {
        public readonly string Name;
        public readonly int Width;
        public readonly int Height;
        public readonly int Mines;

        public Difficulty(string name, int width, int height, int mines)
        {
            Name = name;
            Width = width;
            Height = height;
            Mines = mines;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    internal sealed class MainForm : Form
    {
        private readonly Color background = Color.FromArgb(19, 25, 38);
        private readonly Color panel = Color.FromArgb(28, 37, 54);
        private readonly Color accent = Color.FromArgb(79, 140, 255);
        private readonly BoardControl board;
        private readonly ComboBox difficultyBox;
        private readonly Button newGameButton;
        private readonly Label minesValue;
        private readonly Label timeValue;
        private readonly Label statusLabel;
        private readonly Timer timer;
        private DateTime startedAt;
        private bool timerStarted;
        private GameStatus previousStatus;

        public MainForm()
        {
            Text = "Minesweeper";
            BackColor = background;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            Icon = SystemIcons.Application;

            Label title = new Label();
            title.Text = "MINESWEEPER";
            title.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.AutoSize = true;
            title.Location = new Point(24, 18);
            Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Clear the field without touching a mine.";
            subtitle.ForeColor = Color.FromArgb(151, 164, 187);
            subtitle.AutoSize = true;
            subtitle.Location = new Point(27, 55);
            Controls.Add(subtitle);

            difficultyBox = new ComboBox();
            difficultyBox.DropDownStyle = ComboBoxStyle.DropDownList;
            difficultyBox.FlatStyle = FlatStyle.Flat;
            difficultyBox.Font = new Font("Segoe UI", 10F);
            difficultyBox.Items.Add(new Difficulty("Beginner  ·  9 × 9  ·  10 mines", 9, 9, 10));
            difficultyBox.Items.Add(new Difficulty("Intermediate  ·  16 × 16  ·  40 mines", 16, 16, 40));
            difficultyBox.Items.Add(new Difficulty("Expert  ·  30 × 16  ·  99 mines", 30, 16, 99));
            difficultyBox.SelectedIndex = 0;
            difficultyBox.Size = new Size(258, 32);
            difficultyBox.Location = new Point(24, 91);
            difficultyBox.SelectedIndexChanged += delegate { StartNewGame(); };
            Controls.Add(difficultyBox);

            newGameButton = new Button();
            newGameButton.Text = "🙂";
            newGameButton.Font = new Font("Segoe UI Emoji", 17F);
            newGameButton.FlatStyle = FlatStyle.Flat;
            newGameButton.FlatAppearance.BorderColor = Color.FromArgb(68, 82, 107);
            newGameButton.BackColor = panel;
            newGameButton.ForeColor = Color.White;
            newGameButton.Size = new Size(52, 42);
            newGameButton.Location = new Point(300, 86);
            newGameButton.Cursor = Cursors.Hand;
            newGameButton.Click += delegate { StartNewGame(); };
            newGameButton.TabStop = false;
            Controls.Add(newGameButton);

            Panel stats = new Panel();
            stats.BackColor = panel;
            stats.Location = new Point(370, 86);
            stats.Size = new Size(222, 42);
            Controls.Add(stats);

            Label minesLabel = MakeStatLabel("MINES", new Point(14, 5));
            stats.Controls.Add(minesLabel);
            minesValue = MakeStatValue("10", new Point(66, 7));
            stats.Controls.Add(minesValue);

            Panel divider = new Panel();
            divider.BackColor = Color.FromArgb(65, 77, 98);
            divider.Location = new Point(111, 8);
            divider.Size = new Size(1, 26);
            stats.Controls.Add(divider);

            Label timeLabel = MakeStatLabel("TIME", new Point(126, 5));
            stats.Controls.Add(timeLabel);
            timeValue = MakeStatValue("0", new Point(173, 7));
            stats.Controls.Add(timeValue);

            board = new BoardControl();
            board.Location = new Point(24, 150);
            board.GameChanged += BoardGameChanged;
            Controls.Add(board);

            statusLabel = new Label();
            statusLabel.AutoSize = false;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.ForeColor = Color.FromArgb(151, 164, 187);
            statusLabel.Location = new Point(24, 0);
            Controls.Add(statusLabel);

            timer = new Timer();
            timer.Interval = 250;
            timer.Tick += delegate { UpdateTimer(); };

            KeyDown += MainFormKeyDown;
            Shown += delegate { StartNewGame(); };
        }

        private Label MakeStatLabel(string text, Point location)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(130, 145, 170);
            label.AutoSize = true;
            label.Location = location;
            return label;
        }

        private Label MakeStatValue(string text, Point location)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Consolas", 16F, FontStyle.Bold);
            label.ForeColor = Color.White;
            label.AutoSize = true;
            label.Location = location;
            return label;
        }

        private void StartNewGame()
        {
            if (difficultyBox.SelectedItem == null)
                return;

            Difficulty selected = (Difficulty)difficultyBox.SelectedItem;
            board.StartGame(selected.Width, selected.Height, selected.Mines);
            timer.Stop();
            timerStarted = false;
            previousStatus = GameStatus.Ready;
            timeValue.Text = "0";
            minesValue.Text = selected.Mines.ToString();
            newGameButton.Text = "🙂";
            statusLabel.Text = "Left-click to reveal  •  Right-click to flag  •  N starts a new game";
            statusLabel.ForeColor = Color.FromArgb(151, 164, 187);

            int contentWidth = Math.Max(568, board.Width);
            board.Left = 24 + (contentWidth - board.Width) / 2;
            statusLabel.Location = new Point(24, board.Bottom + 12);
            statusLabel.Size = new Size(contentWidth, 32);
            ClientSize = new Size(contentWidth + 48, statusLabel.Bottom + 16);

            stats.Left = ClientSize.Width - stats.Width - 24;
            CenterToScreen();
        }

        private Panel stats
        {
            get
            {
                foreach (Control control in Controls)
                    if (control is Panel && control.Size == new Size(222, 42))
                        return (Panel)control;
                return null;
            }
        }

        private void BoardGameChanged(object sender, EventArgs e)
        {
            GameStatus current = board.Engine.Status;
            minesValue.Text = Math.Max(0, board.Engine.MineCount - board.Engine.FlagCount).ToString();

            if (!timerStarted && current == GameStatus.Playing)
            {
                startedAt = DateTime.Now;
                timerStarted = true;
                timer.Start();
            }

            if (current == GameStatus.Won && previousStatus != GameStatus.Won)
            {
                timer.Stop();
                UpdateTimer();
                newGameButton.Text = "😎";
                statusLabel.Text = "Field cleared! You won — press N to play again.";
                statusLabel.ForeColor = Color.FromArgb(61, 220, 151);
                minesValue.Text = "0";
            }
            else if (current == GameStatus.Lost && previousStatus != GameStatus.Lost)
            {
                timer.Stop();
                UpdateTimer();
                newGameButton.Text = "😵";
                statusLabel.Text = "A mine got you. Press N and give it another try.";
                statusLabel.ForeColor = Color.FromArgb(255, 104, 122);
            }

            previousStatus = current;
        }

        private void UpdateTimer()
        {
            if (!timerStarted)
                return;
            int seconds = (int)(DateTime.Now - startedAt).TotalSeconds;
            timeValue.Text = Math.Min(999, seconds).ToString();
        }

        private void MainFormKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.N || e.KeyCode == Keys.F2)
            {
                StartNewGame();
                e.Handled = true;
            }
        }
    }

    internal sealed class BoardControl : Control
    {
        private const int CellSize = 28;
        private readonly Color hidden = Color.FromArgb(52, 66, 91);
        private readonly Color hiddenHover = Color.FromArgb(67, 84, 114);
        private readonly Color revealed = Color.FromArgb(33, 43, 61);
        private readonly Color grid = Color.FromArgb(23, 31, 46);
        private int hoverX = -1;
        private int hoverY = -1;

        public GameEngine Engine { get; private set; }
        public event EventHandler GameChanged;

        public BoardControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint, true);
            BackColor = grid;
            Cursor = Cursors.Hand;
            MouseMove += BoardMouseMove;
            MouseLeave += delegate { hoverX = hoverY = -1; Invalidate(); };
            MouseDown += BoardMouseDown;
        }

        public void StartGame(int width, int height, int mines)
        {
            Engine = new GameEngine(width, height, mines);
            Size = new Size(width * CellSize, height * CellSize);
            hoverX = hoverY = -1;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Engine == null)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(grid);

            for (int x = 0; x < Engine.Width; x++)
            {
                for (int y = 0; y < Engine.Height; y++)
                    DrawCell(e.Graphics, x, y, Engine.GetCell(x, y));
            }
        }

        private void DrawCell(Graphics graphics, int x, int y, Cell cell)
        {
            Rectangle rect = new Rectangle(x * CellSize + 1, y * CellSize + 1, CellSize - 2, CellSize - 2);
            Color fill = cell.IsRevealed
                ? revealed
                : (x == hoverX && y == hoverY ? hiddenHover : hidden);

            using (SolidBrush brush = new SolidBrush(fill))
                graphics.FillRectangle(brush, rect);

            if (cell.IsFlagged && !cell.IsRevealed)
            {
                DrawFlag(graphics, rect);
                return;
            }

            if (!cell.IsRevealed)
                return;

            if (cell.IsMine)
            {
                using (SolidBrush danger = new SolidBrush(Color.FromArgb(231, 72, 95)))
                    graphics.FillRectangle(danger, rect);
                DrawMine(graphics, rect);
            }
            else if (cell.AdjacentMines > 0)
            {
                Color[] numberColors = {
                    Color.Transparent,
                    Color.FromArgb(92, 155, 255),
                    Color.FromArgb(58, 211, 151),
                    Color.FromArgb(255, 102, 122),
                    Color.FromArgb(179, 127, 255),
                    Color.FromArgb(255, 169, 77),
                    Color.FromArgb(69, 209, 222),
                    Color.FromArgb(233, 238, 247),
                    Color.FromArgb(161, 171, 190)
                };
                using (Font numberFont = new Font("Segoe UI Semibold", 11F, FontStyle.Bold))
                using (SolidBrush numberBrush = new SolidBrush(numberColors[cell.AdjacentMines]))
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    graphics.DrawString(cell.AdjacentMines.ToString(), numberFont, numberBrush, rect, format);
                }
            }
        }

        private void DrawFlag(Graphics graphics, Rectangle rect)
        {
            int cx = rect.Left + rect.Width / 2;
            using (Pen pole = new Pen(Color.FromArgb(225, 232, 243), 2F))
            using (SolidBrush flag = new SolidBrush(Color.FromArgb(255, 92, 118)))
            {
                graphics.DrawLine(pole, cx - 2, rect.Top + 7, cx - 2, rect.Bottom - 6);
                Point[] triangle = {
                    new Point(cx - 1, rect.Top + 7),
                    new Point(cx + 8, rect.Top + 11),
                    new Point(cx - 1, rect.Top + 15)
                };
                graphics.FillPolygon(flag, triangle);
                graphics.DrawLine(pole, cx - 7, rect.Bottom - 6, cx + 5, rect.Bottom - 6);
            }
        }

        private void DrawMine(Graphics graphics, Rectangle rect)
        {
            int cx = rect.Left + rect.Width / 2;
            int cy = rect.Top + rect.Height / 2;
            using (Pen pen = new Pen(Color.White, 2F))
            using (SolidBrush brush = new SolidBrush(Color.White))
            {
                graphics.DrawLine(pen, cx - 9, cy, cx + 9, cy);
                graphics.DrawLine(pen, cx, cy - 9, cx, cy + 9);
                graphics.DrawLine(pen, cx - 6, cy - 6, cx + 6, cy + 6);
                graphics.DrawLine(pen, cx + 6, cy - 6, cx - 6, cy + 6);
                graphics.FillEllipse(brush, cx - 6, cy - 6, 12, 12);
            }
        }

        private void BoardMouseMove(object sender, MouseEventArgs e)
        {
            int x = e.X / CellSize;
            int y = e.Y / CellSize;
            if (x != hoverX || y != hoverY)
            {
                hoverX = x;
                hoverY = y;
                Invalidate();
            }
        }

        private void BoardMouseDown(object sender, MouseEventArgs e)
        {
            if (Engine == null)
                return;
            int x = e.X / CellSize;
            int y = e.Y / CellSize;
            if (x < 0 || x >= Engine.Width || y < 0 || y >= Engine.Height)
                return;

            bool changed;
            if (e.Button == MouseButtons.Right)
                changed = Engine.ToggleFlag(x, y);
            else if (e.Button == MouseButtons.Left && Engine.GetCell(x, y).IsRevealed)
                changed = Engine.Chord(x, y);
            else
                changed = e.Button == MouseButtons.Left && Engine.Reveal(x, y);

            if (changed)
            {
                Invalidate();
                if (GameChanged != null)
                    GameChanged(this, EventArgs.Empty);
            }
        }
    }
}
