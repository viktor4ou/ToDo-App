using ToDo_App.Models;
using ToDo_App.ViewModels;

namespace ToDo_App.Views
{
    public class MainForm : Form
    {
        private readonly TodoViewModel _viewModel;

        private readonly Panel _toolbarPanel;
        private readonly Button _addButton;
        private readonly Button _undoButton;
        private readonly Button _redoButton;

        private readonly FlowLayoutPanel _todoPanel;
        private readonly FlowLayoutPanel _inProgressPanel;
        private readonly FlowLayoutPanel _donePanel;

        private readonly Label _todoHeader;
        private readonly Label _inProgressHeader;
        private readonly Label _doneHeader;

        private int _todoCount;
        private int _inProgressCount;
        private int _doneCount;

        private readonly StatusStrip _statusStrip;
        private readonly ToolStripStatusLabel _statusLabel;

        public MainForm(TodoViewModel viewModel)
        {
            _viewModel = viewModel;

            Text = "Task Board";
            Size = new Size(1100, 720);
            MinimumSize = new Size(900, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(243, 244, 246);
            Font = new Font("Segoe UI", 9);
            DoubleBuffered = true;

            // --- Toolbar (plain Panel, no z-order issues) ---
            _toolbarPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.White,
                Padding = new Padding(16, 0, 16, 0)
            };

            var appTitle = new Label
            {
                Text = "Task Board",
                Font = new Font("Segoe UI Semibold", 14),
                ForeColor = Color.FromArgb(33, 37, 41),
                AutoSize = true,
                Location = new Point(16, 14)
            };

            _addButton = new Button
            {
                Text = "+ New Task",
                Font = new Font("Segoe UI Semibold", 9.5f),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(33, 150, 243),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 34),
                Location = new Point(180, 9),
                Cursor = Cursors.Hand
            };
            _addButton.FlatAppearance.BorderSize = 0;
            _addButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 118, 210);
            _addButton.Click += OnAddItem;

            _undoButton = new Button
            {
                Text = "\u21A9 Undo",
                Font = new Font("Segoe UI", 9),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(80, 34),
                Location = new Point(310, 9),
                Enabled = false,
                BackColor = Color.FromArgb(241, 243, 245),
                Cursor = Cursors.Hand
            };
            _undoButton.FlatAppearance.BorderSize = 1;
            _undoButton.FlatAppearance.BorderColor = Color.FromArgb(206, 212, 218);
            _undoButton.Click += (s, e) => _viewModel.Undo();

            _redoButton = new Button
            {
                Text = "\u21AA Redo",
                Font = new Font("Segoe UI", 9),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(80, 34),
                Location = new Point(396, 9),
                Enabled = false,
                BackColor = Color.FromArgb(241, 243, 245),
                Cursor = Cursors.Hand
            };
            _redoButton.FlatAppearance.BorderSize = 1;
            _redoButton.FlatAppearance.BorderColor = Color.FromArgb(206, 212, 218);
            _redoButton.Click += (s, e) => _viewModel.Redo();

            _toolbarPanel.Controls.AddRange(new Control[] { appTitle, _addButton, _undoButton, _redoButton });

            // Toolbar bottom border
            var toolbarBorder = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(222, 226, 230)
            };

            // --- Column headers (simple Labels with Text set directly) ---
            _todoHeader = CreateColumnHeader("TO DO", Color.FromArgb(255, 179, 0));
            _inProgressHeader = CreateColumnHeader("IN PROGRESS", Color.FromArgb(33, 150, 243));
            _doneHeader = CreateColumnHeader("DONE", Color.FromArgb(56, 176, 0));

            // --- Column panels ---
            _todoPanel = CreateColumnPanel();
            _inProgressPanel = CreateColumnPanel();
            _donePanel = CreateColumnPanel();

            // --- Status bar ---
            _statusStrip = new StatusStrip { BackColor = Color.White };
            _statusLabel = new ToolStripStatusLabel("Ready.")
            {
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(108, 117, 125)
            };
            _statusStrip.Items.Add(_statusLabel);

            // --- Main layout ---
            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(16, 12, 16, 12),
                BackColor = Color.Transparent
            };
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            mainPanel.Controls.Add(_todoHeader, 0, 0);
            mainPanel.Controls.Add(_inProgressHeader, 1, 0);
            mainPanel.Controls.Add(_doneHeader, 2, 0);
            mainPanel.Controls.Add(_todoPanel, 0, 1);
            mainPanel.Controls.Add(_inProgressPanel, 1, 1);
            mainPanel.Controls.Add(_donePanel, 2, 1);

            // Add in correct order: top-docked first, then fill, then bottom
            Controls.Add(_statusStrip);
            Controls.Add(mainPanel);
            Controls.Add(toolbarBorder);
            Controls.Add(_toolbarPanel);

            // --- ViewModel binding ---
            _viewModel.DataChanged += RefreshBoard;
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(TodoViewModel.CanUndo))
                    _undoButton.Enabled = _viewModel.CanUndo;
                if (e.PropertyName == nameof(TodoViewModel.CanRedo))
                    _redoButton.Enabled = _viewModel.CanRedo;
            };

            // --- Keyboard shortcuts ---
            KeyPreview = true;
            KeyDown += OnKeyDown;

            Load += (s, e) =>
            {
                try
                {
                    _viewModel.LoadItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Database connection error:\n\n{ex.Message}\n\n" +
                        "Please make sure PostgreSQL is running and the connection string is correct.",
                        "Connection Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }

        private static Label CreateColumnHeader(string text, Color accentColor)
        {
            return new Label
            {
                Text = "  " + text,
                Font = new Font("Segoe UI Semibold", 10.5f),
                ForeColor = Color.White,
                BackColor = accentColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(6, 0, 6, 4)
            };
        }

        private FlowLayoutPanel CreateColumnPanel()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.FromArgb(248, 249, 250),
                Margin = new Padding(6, 0, 6, 0),
                Padding = new Padding(6),
                AllowDrop = true,
                BorderStyle = BorderStyle.None
            };

            panel.DragEnter += OnColumnDragEnter;
            panel.DragDrop += OnColumnDragDrop;
            panel.DragOver += OnColumnDragOver;

            return panel;
        }

        private void RefreshBoard()
        {
            if (InvokeRequired)
            {
                Invoke(RefreshBoard);
                return;
            }

            PopulateColumn(_todoPanel, TodoStatus.Todo);
            PopulateColumn(_inProgressPanel, TodoStatus.InProgress);
            PopulateColumn(_donePanel, TodoStatus.Done);

            _todoCount = _viewModel.GetItemsByStatus(TodoStatus.Todo).Count;
            _inProgressCount = _viewModel.GetItemsByStatus(TodoStatus.InProgress).Count;
            _doneCount = _viewModel.GetItemsByStatus(TodoStatus.Done).Count;
            var total = _viewModel.TodoItems.Count;

            _todoHeader.Text = $"  TO DO  ({_todoCount})";
            _inProgressHeader.Text = $"  IN PROGRESS  ({_inProgressCount})";
            _doneHeader.Text = $"  DONE  ({_doneCount})";

            _statusLabel.Text = $"Total: {total}  |  To Do: {_todoCount}  |  In Progress: {_inProgressCount}  |  Done: {_doneCount}";
        }

        private void PopulateColumn(FlowLayoutPanel panel, TodoStatus status)
        {
            panel.SuspendLayout();
            panel.Controls.Clear();

            foreach (var item in _viewModel.GetItemsByStatus(status))
            {
                var card = new TodoCardControl(item);
                card.EditRequested += OnEditItem;
                card.DeleteRequested += OnDeleteItem;
                panel.Controls.Add(card);
            }

            panel.ResumeLayout();
        }

        private void OnAddItem(object? sender, EventArgs e)
        {
            using var form = new TodoEditForm();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _viewModel.AddItem(form.ResultItem);
                _statusLabel.Text = "Task added successfully.";
            }
        }

        private void OnEditItem(TodoItem item)
        {
            var snapshot = item.Clone();
            using var form = new TodoEditForm(item);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _viewModel.UpdateItem(form.ResultItem, snapshot);
                _statusLabel.Text = "Task updated successfully.";
            }
        }

        private void OnDeleteItem(TodoItem item)
        {
            _viewModel.DeleteItem(item);
            _statusLabel.Text = "Task deleted.";
        }

        private void OnColumnDragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = e.Data?.GetDataPresent(typeof(TodoItem)) == true
                ? DragDropEffects.Move
                : DragDropEffects.None;
        }

        private void OnColumnDragOver(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetDataPresent(typeof(TodoItem)) == true)
                e.Effect = DragDropEffects.Move;
        }

        private void OnColumnDragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(typeof(TodoItem)) is not TodoItem item) return;

            var newStatus = GetStatusForPanel(sender as FlowLayoutPanel);
            if (newStatus.HasValue && item.Status != newStatus.Value)
            {
                _viewModel.MoveItem(item, newStatus.Value);
                _statusLabel.Text = $"Moved \"{item.Title}\" to {GetStatusName(newStatus.Value)}.";
            }
        }

        private TodoStatus? GetStatusForPanel(FlowLayoutPanel? panel)
        {
            if (panel == _todoPanel) return TodoStatus.Todo;
            if (panel == _inProgressPanel) return TodoStatus.InProgress;
            if (panel == _donePanel) return TodoStatus.Done;
            return null;
        }

        private static string GetStatusName(TodoStatus status) => status switch
        {
            TodoStatus.Todo => "To Do",
            TodoStatus.InProgress => "In Progress",
            TodoStatus.Done => "Done",
            _ => status.ToString()
        };

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.N:
                        OnAddItem(this, EventArgs.Empty);
                        e.Handled = true;
                        break;
                    case Keys.Z:
                        _viewModel.Undo();
                        e.Handled = true;
                        break;
                    case Keys.Y:
                        _viewModel.Redo();
                        e.Handled = true;
                        break;
                }
            }
        }
    }
}
