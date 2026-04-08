using ToDo_App.Models;

namespace ToDo_App.Views
{
    public class TodoCardControl : UserControl
    {
        public TodoItem TodoItem { get; }
        public event Action<TodoItem>? EditRequested;
        public event Action<TodoItem>? DeleteRequested;

        private readonly Label _titleLabel;
        private readonly Label _dateLabel;
        private readonly Label _statusBadge;
        private readonly Button _editButton;
        private readonly Button _deleteButton;
        private readonly ToolTip _toolTip;
        private bool _isDragging;
        private Point _dragStartPoint;

        private static readonly Color CardBackground = Color.White;
        private static readonly Color CardBorder = Color.FromArgb(222, 226, 230);
        private static readonly Color ShadowColor = Color.FromArgb(30, 0, 0, 0);

        public TodoCardControl(TodoItem item)
        {
            TodoItem = item;

            Width = 260;
            Height = 110;
            Margin = new Padding(6, 6, 6, 2);
            BackColor = CardBackground;
            Cursor = Cursors.Hand;
            Padding = new Padding(12);
            DoubleBuffered = true;

            // Card paint with rounded border and subtle shadow
            Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Shadow
                using var shadowBrush = new SolidBrush(ShadowColor);
                var shadowRect = new Rectangle(2, 2, Width - 3, Height - 3);
                g.FillRectangle(shadowBrush, shadowRect);

                // Card background
                var cardRect = new Rectangle(0, 0, Width - 3, Height - 3);
                using var bgBrush = new SolidBrush(CardBackground);
                g.FillRectangle(bgBrush, cardRect);

                // Left accent bar
                var accentColor = GetAccentColor(item.Status);
                using var accentBrush = new SolidBrush(accentColor);
                g.FillRectangle(accentBrush, 0, 0, 4, Height - 3);

                // Border
                using var pen = new Pen(CardBorder, 1);
                g.DrawRectangle(pen, cardRect);
            };

            _titleLabel = new Label
            {
                Text = item.Title,
                Font = new Font("Segoe UI Semibold", 10.5f),
                ForeColor = Color.FromArgb(33, 37, 41),
                Location = new Point(14, 10),
                Size = new Size(195, 24),
                AutoEllipsis = true,
                BackColor = Color.Transparent
            };

            _statusBadge = new Label
            {
                Text = GetStatusLabel(item.Status),
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = GetAccentColor(item.Status),
                Location = new Point(14, 38),
                AutoSize = true,
                Padding = new Padding(4, 1, 4, 1)
            };

            _dateLabel = new Label
            {
                Text = item.UpdatedAt.ToLocalTime().ToString("MMM dd, yyyy  HH:mm"),
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.FromArgb(134, 142, 150),
                Location = new Point(14, Height - 28),
                Size = new Size(160, 16),
                BackColor = Color.Transparent
            };

            _editButton = new Button
            {
                Text = "\u270E",
                Font = new Font("Segoe UI", 10),
                Size = new Size(32, 30),
                Location = new Point(Width - 74, Height - 38),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(232, 245, 253),
                ForeColor = Color.FromArgb(33, 150, 243)
            };
            _editButton.FlatAppearance.BorderSize = 0;
            _editButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(187, 222, 251);
            _editButton.Click += (s, e) => EditRequested?.Invoke(TodoItem);

            _deleteButton = new Button
            {
                Text = "\u2716",
                Font = new Font("Segoe UI", 10),
                Size = new Size(32, 30),
                Location = new Point(Width - 38, Height - 38),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(253, 232, 232),
                ForeColor = Color.FromArgb(220, 53, 69)
            };
            _deleteButton.FlatAppearance.BorderSize = 0;
            _deleteButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 200, 200);
            _deleteButton.Click += (s, e) =>
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete \"{TodoItem.Title}\"?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                    DeleteRequested?.Invoke(TodoItem);
            };

            _toolTip = new ToolTip { AutoPopDelay = 5000, InitialDelay = 500 };
            if (!string.IsNullOrWhiteSpace(item.Description))
            {
                _toolTip.SetToolTip(this, StripRtf(item.Description));
                _toolTip.SetToolTip(_titleLabel, StripRtf(item.Description));
            }

            Controls.Add(_titleLabel);
            Controls.Add(_statusBadge);
            Controls.Add(_dateLabel);
            Controls.Add(_editButton);
            Controls.Add(_deleteButton);

            _titleLabel.MouseDown += OnDragMouseDown;
            _titleLabel.MouseMove += OnDragMouseMove;
            _dateLabel.MouseDown += OnDragMouseDown;
            _dateLabel.MouseMove += OnDragMouseMove;
            _statusBadge.MouseDown += OnDragMouseDown;
            _statusBadge.MouseMove += OnDragMouseMove;
            MouseDown += OnDragMouseDown;
            MouseMove += OnDragMouseMove;
        }

        private static Color GetAccentColor(TodoStatus status) => status switch
        {
            TodoStatus.Todo => Color.FromArgb(255, 179, 0),
            TodoStatus.InProgress => Color.FromArgb(33, 150, 243),
            TodoStatus.Done => Color.FromArgb(56, 176, 0),
            _ => Color.Gray
        };

        private static string GetStatusLabel(TodoStatus status) => status switch
        {
            TodoStatus.Todo => "TO DO",
            TodoStatus.InProgress => "IN PROGRESS",
            TodoStatus.Done => "DONE",
            _ => status.ToString()
        };

        private void OnDragMouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = true;
                _dragStartPoint = e.Location;
            }
        }

        private void OnDragMouseMove(object? sender, MouseEventArgs e)
        {
            if (_isDragging && e.Button == MouseButtons.Left)
            {
                if (Math.Abs(e.X - _dragStartPoint.X) > 5 || Math.Abs(e.Y - _dragStartPoint.Y) > 5)
                {
                    _isDragging = false;
                    DoDragDrop(TodoItem, DragDropEffects.Move);
                }
            }
        }

        private static string StripRtf(string rtf)
        {
            if (!rtf.TrimStart().StartsWith(@"{\rtf")) return rtf;
            using var rtb = new RichTextBox();
            rtb.Rtf = rtf;
            return rtb.Text;
        }
    }
}
