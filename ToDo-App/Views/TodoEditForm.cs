using ToDo_App.Models;

namespace ToDo_App.Views
{
    public class TodoEditForm : Form
    {
        public TodoItem ResultItem { get; private set; }

        private readonly TextBox _titleTextBox;
        private readonly RichTextBox _descriptionRichTextBox;
        private readonly ComboBox _statusComboBox;
        private readonly Button _saveButton;
        private readonly Button _cancelButton;
        private readonly bool _isEdit;

        public TodoEditForm(TodoItem? existingItem = null)
        {
            _isEdit = existingItem != null;
            ResultItem = existingItem?.Clone() ?? new TodoItem();

            Text = _isEdit ? "Edit Task" : "New Task";
            Size = new Size(540, 580);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(250, 251, 252);

            // --- Header ---
            var headerLabel = new Label
            {
                Text = _isEdit ? "Edit Task" : "Create New Task",
                Font = new Font("Segoe UI Semibold", 14),
                ForeColor = Color.FromArgb(33, 37, 41),
                BackColor = Color.White,
                Location = new Point(0, 0),
                Size = new Size(540, 52),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };

            var separator = new Panel
            {
                Location = new Point(0, 52),
                Size = new Size(540, 1),
                BackColor = Color.FromArgb(222, 226, 230)
            };

            // --- Title ---
            var titleLabel = new Label
            {
                Text = "Title",
                Font = new Font("Segoe UI Semibold", 9.5f),
                ForeColor = Color.FromArgb(73, 80, 87),
                Location = new Point(20, 68),
                AutoSize = true
            };

            _titleTextBox = new TextBox
            {
                Text = ResultItem.Title,
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 90),
                Size = new Size(484, 30),
                MaxLength = 200,
                BorderStyle = BorderStyle.FixedSingle
            };

            // --- Description ---
            var descLabel = new Label
            {
                Text = "Description",
                Font = new Font("Segoe UI Semibold", 9.5f),
                ForeColor = Color.FromArgb(73, 80, 87),
                Location = new Point(20, 132),
                AutoSize = true
            };

            // Format toolbar (Panel with Buttons)
            var formatBar = new Panel
            {
                Location = new Point(20, 154),
                Size = new Size(484, 30),
                BackColor = Color.FromArgb(241, 243, 245),
                BorderStyle = BorderStyle.FixedSingle
            };

            var boldBtn = CreateFormatButton("B", new Font("Segoe UI", 9, FontStyle.Bold), 2);
            var italicBtn = CreateFormatButton("I", new Font("Segoe UI", 9, FontStyle.Italic), 36);
            var underlineBtn = CreateFormatButton("U", new Font("Segoe UI", 9, FontStyle.Underline), 70);

            var colorBtn = new Button
            {
                Text = "Color",
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(110, 2),
                Size = new Size(54, 24),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 243, 245),
                Cursor = Cursors.Hand
            };
            colorBtn.FlatAppearance.BorderColor = Color.FromArgb(206, 212, 218);

            formatBar.Controls.AddRange(new Control[] { boldBtn, italicBtn, underlineBtn, colorBtn });

            _descriptionRichTextBox = new RichTextBox
            {
                Location = new Point(20, 186),
                Size = new Size(484, 186),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                AcceptsTab = true,
                BackColor = Color.White
            };

            if (!string.IsNullOrEmpty(ResultItem.Description))
            {
                try
                {
                    if (ResultItem.Description.TrimStart().StartsWith(@"{\rtf"))
                        _descriptionRichTextBox.Rtf = ResultItem.Description;
                    else
                        _descriptionRichTextBox.Text = ResultItem.Description;
                }
                catch
                {
                    _descriptionRichTextBox.Text = ResultItem.Description;
                }
            }

            boldBtn.Click += (s, e) => ToggleStyle(FontStyle.Bold);
            italicBtn.Click += (s, e) => ToggleStyle(FontStyle.Italic);
            underlineBtn.Click += (s, e) => ToggleStyle(FontStyle.Underline);
            colorBtn.Click += (s, e) =>
            {
                using var cd = new ColorDialog();
                if (cd.ShowDialog() == DialogResult.OK)
                    _descriptionRichTextBox.SelectionColor = cd.Color;
            };

            // --- Status ---
            var statusLabel = new Label
            {
                Text = "Status",
                Font = new Font("Segoe UI Semibold", 9.5f),
                ForeColor = Color.FromArgb(73, 80, 87),
                Location = new Point(20, 386),
                AutoSize = true
            };

            _statusComboBox = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 408),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _statusComboBox.Items.AddRange(new object[] { "To Do", "In Progress", "Done" });
            _statusComboBox.SelectedIndex = (int)ResultItem.Status;

            // --- Buttons ---
            _saveButton = new Button
            {
                Text = "Save",
                Font = new Font("Segoe UI Semibold", 10),
                Size = new Size(110, 38),
                Location = new Point(274, 494),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _saveButton.FlatAppearance.BorderSize = 0;
            _saveButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 118, 210);
            _saveButton.Click += OnSave;

            _cancelButton = new Button
            {
                Text = "Cancel",
                Font = new Font("Segoe UI", 10),
                Size = new Size(110, 38),
                Location = new Point(394, 494),
                BackColor = Color.FromArgb(241, 243, 245),
                ForeColor = Color.FromArgb(73, 80, 87),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _cancelButton.FlatAppearance.BorderSize = 1;
            _cancelButton.FlatAppearance.BorderColor = Color.FromArgb(206, 212, 218);
            _cancelButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(222, 226, 230);
            _cancelButton.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.AddRange(new Control[]
            {
                headerLabel, separator,
                titleLabel, _titleTextBox,
                descLabel, formatBar, _descriptionRichTextBox,
                statusLabel, _statusComboBox,
                _saveButton, _cancelButton
            });

            AcceptButton = _saveButton;
            CancelButton = _cancelButton;
        }

        private static Button CreateFormatButton(string text, Font font, int x)
        {
            var btn = new Button
            {
                Text = text,
                Font = font,
                Location = new Point(x, 2),
                Size = new Size(32, 24),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 243, 245),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(206, 212, 218);
            return btn;
        }

        private void ToggleStyle(FontStyle style)
        {
            var currentFont = _descriptionRichTextBox.SelectionFont ?? _descriptionRichTextBox.Font;
            var newStyle = currentFont.Style.HasFlag(style)
                ? currentFont.Style & ~style
                : currentFont.Style | style;
            _descriptionRichTextBox.SelectionFont = new Font(currentFont, newStyle);
            _descriptionRichTextBox.Focus();
        }

        private void OnSave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_titleTextBox.Text))
            {
                MessageBox.Show("Please enter a title.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _titleTextBox.Focus();
                return;
            }

            ResultItem.Title = _titleTextBox.Text.Trim();
            ResultItem.Description = _descriptionRichTextBox.Rtf ?? _descriptionRichTextBox.Text;
            ResultItem.Status = (TodoStatus)_statusComboBox.SelectedIndex;
            ResultItem.UpdatedAt = DateTime.UtcNow;

            if (!_isEdit)
                ResultItem.CreatedAt = DateTime.UtcNow;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
