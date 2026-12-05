using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using GymManagementSystem.Forms;

namespace GymManagementSystem.Services
{
    // ====================================================================== theme
    public static class Theme
    {
        public static readonly Color Background = ColorTranslator.FromHtml("#171923");
        public static readonly Color Sidebar    = ColorTranslator.FromHtml("#202431");
        public static readonly Color Card       = ColorTranslator.FromHtml("#212637");
        public static readonly Color CardAlt    = ColorTranslator.FromHtml("#1B1F2D");
        public static readonly Color RowAlt     = ColorTranslator.FromHtml("#252B3E");
        public static readonly Color Input      = ColorTranslator.FromHtml("#2B3145");
        public static readonly Color Border     = ColorTranslator.FromHtml("#303751");
        public static readonly Color Selection  = ColorTranslator.FromHtml("#4B2733");
        public static readonly Color NavHover   = ColorTranslator.FromHtml("#2A3046");

        public static readonly Color Primary      = ColorTranslator.FromHtml("#E63946");
        public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#F24E5B");
        public static readonly Color DangerBg     = ColorTranslator.FromHtml("#7C2631");
        public static readonly Color DangerHover  = ColorTranslator.FromHtml("#A02F3D");
        public static readonly Color SecondaryHover = ColorTranslator.FromHtml("#383F5A");

        public static readonly Color Text    = Color.White;
        public static readonly Color Muted   = ColorTranslator.FromHtml("#9AA3B8");
        public static readonly Color Success = ColorTranslator.FromHtml("#2ECC71");
        public static readonly Color Warning = ColorTranslator.FromHtml("#F5A623");
        public static readonly Color Info    = ColorTranslator.FromHtml("#4EA8DE");

        public static readonly Font Body      = new Font("Segoe UI", 10F);
        public static readonly Font BodyBold  = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font Small     = new Font("Segoe UI", 9F);
        public static readonly Font SmallBold = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font Heading   = new Font("Segoe UI", 13F, FontStyle.Bold);
        public static readonly Font Title     = new Font("Segoe UI", 21F, FontStyle.Bold);
        public static readonly Font InputFont = new Font("Segoe UI", 11F);
        public static readonly Font BigNumber = new Font("Segoe UI", 20F, FontStyle.Bold);
    }

    public enum ButtonKind { Primary, Secondary, Danger }

    public enum AppPage { Login, Dashboard, Members, Plans, Payments }

    // ====================================================================== rounded card
    public class RoundedPanel : Panel
    {
        public int Radius { get; set; } = 16;
        public Color OuterColor { get; set; } = Theme.Background;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Theme.Card;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(OuterColor);
            if (Width < 3 || Height < 3) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
            using (SolidBrush fill = new SolidBrush(BackColor))
            using (Pen pen = new Pen(Theme.Border))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    // ====================================================================== helpers
    public static class Ui
    {
        public static string Money(decimal value) { return "$" + value.ToString("N2", CultureInfo.InvariantCulture); }
        public static string Date(DateTime value) { return value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture); }

        public static void Info(IWin32Window owner, string text, string title)
        {
            MessageBox.Show(owner, text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warn(IWin32Window owner, string text, string title)
        {
            MessageBox.Show(owner, text, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Error(IWin32Window owner, string text, string title)
        {
            MessageBox.Show(owner, text, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirm(IWin32Window owner, string text, string title)
        {
            return MessageBox.Show(owner, text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Label MakeLabel(string text, Font font, Color color)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = font;
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.AutoSize = true;
            return label;
        }

        public static Button MakeButton(string text, ButtonKind kind, int width, int height)
        {
            Button b = new Button();
            b.Text = text;
            b.Size = new Size(width, height);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.UseVisualStyleBackColor = false;
            b.Font = Theme.BodyBold;
            b.ForeColor = Theme.Text;
            b.Cursor = Cursors.Hand;

            if (kind == ButtonKind.Primary)
            {
                b.BackColor = Theme.Primary;
                b.FlatAppearance.MouseOverBackColor = Theme.PrimaryHover;
            }
            else if (kind == ButtonKind.Danger)
            {
                b.BackColor = Theme.DangerBg;
                b.FlatAppearance.MouseOverBackColor = Theme.DangerHover;
            }
            else
            {
                b.BackColor = Theme.Input;
                b.FlatAppearance.MouseOverBackColor = Theme.SecondaryHover;
            }
            return b;
        }

        public static TextBox MakeTextBox(int width)
        {
            TextBox box = new TextBox();
            box.Width = width;
            box.Font = Theme.InputFont;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.BackColor = Theme.Input;
            box.ForeColor = Theme.Text;
            return box;
        }

        /// <summary>A small statistic card with a caption and a big coloured number.</summary>
        public static RoundedPanel StatCard(string caption, Color accent, out Label value)
        {
            RoundedPanel card = new RoundedPanel();
            card.Dock = DockStyle.Fill;

            Label captionLabel = MakeLabel(caption, Theme.Body, Theme.Muted);
            captionLabel.Location = new Point(20, 18);

            value = MakeLabel("0", Theme.BigNumber, accent);
            value.Location = new Point(16, 46);

            card.Controls.Add(captionLabel);
            card.Controls.Add(value);
            return card;
        }

        // ------------------------------------------------------------------ grids
        public static void StyleGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Theme.Card;
            grid.GridColor = Theme.Border;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 44;
            grid.RowTemplate.Height = 42;
            grid.ScrollBars = ScrollBars.Vertical;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.CardAlt;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Muted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.CardAlt;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Muted;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.SmallBold;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            grid.DefaultCellStyle.BackColor = Theme.Card;
            grid.DefaultCellStyle.ForeColor = Theme.Text;
            grid.DefaultCellStyle.SelectionBackColor = Theme.Selection;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            grid.DefaultCellStyle.Font = Theme.Body;

            grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.RowAlt;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.Selection;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
        }

        public static void AddColumn(DataGridView grid, string header, float weight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.HeaderText = header;
            column.Name = "col" + grid.Columns.Count;
            column.FillWeight = weight;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.Columns.Add(column);
        }

        /// <summary>Colours a status column (Active / Expired / Paid / Pending / Failed).</summary>
        public static void ColorStatusColumn(DataGridView grid, int columnIndex)
        {
            grid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex != columnIndex || e.RowIndex < 0 || e.Value == null) return;
                string text = e.Value.ToString();
                Color color = Theme.Primary;
                if (text == "Active" || text == "Paid") color = Theme.Success;
                else if (text == "Pending") color = Theme.Warning;
                e.CellStyle.ForeColor = color;
                e.CellStyle.SelectionForeColor = color;
                e.CellStyle.Font = Theme.BodyBold;
            };
        }

        public static int SelectedTag(DataGridView grid)
        {
            if (grid.SelectedRows.Count == 0 || grid.SelectedRows[0].Tag == null) return -1;
            return (int)grid.SelectedRows[0].Tag;
        }
    }

    // ====================================================================== navigation
    /// <summary>Switches between the five forms (the ApplicationContext keeps the program running).</summary>
    public static class Navigator
    {
        public static readonly ApplicationContext Context = new ApplicationContext();

        public static void Start()
        {
            Context.MainForm = new LoginForm();
        }

        public static void Go(AppPage page)
        {
            Form old = Context.MainForm;
            Form next = Create(page);

            // Keep the window where the user left it when moving between the main pages.
            if (old is ShellForm && next is ShellForm)
            {
                next.StartPosition = FormStartPosition.Manual;
                if (old.WindowState == FormWindowState.Maximized)
                {
                    next.Location = old.RestoreBounds.Location;
                    next.WindowState = FormWindowState.Maximized;
                }
                else
                {
                    next.Location = old.Location;
                }
            }

            Context.MainForm = next;
            next.Show();
            if (old != null) old.Close();
        }

        private static Form Create(AppPage page)
        {
            switch (page)
            {
                case AppPage.Dashboard: return new DashboardForm();
                case AppPage.Members: return new MembersForm();
                case AppPage.Plans: return new MembershipPlansForm();
                case AppPage.Payments: return new PaymentsForm();
                default: return new LoginForm();
            }
        }
    }

    // ====================================================================== base page (sidebar)
    /// <summary>Base class of Dashboard / Members / Plans / Payments: fixed sidebar + content area.</summary>
    public abstract class ShellForm : Form
    {
        private readonly AppPage _page;
        private readonly Panel _sidebar = new Panel();
        protected readonly Panel Content = new Panel();

        protected ShellForm(AppPage page, string title)
        {
            _page = page;

            Text = "IronPulse Gym  |  " + title;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            ClientSize = new Size(1200, 680);
            MinimumSize = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;

            BuildSidebar();

            Content.Dock = DockStyle.Fill;
            Content.Padding = new Padding(28, 24, 28, 24);
            Content.BackColor = Theme.Background;

            // The control added last is docked first, so the sidebar takes its strip
            // and the content area fills the rest.
            Controls.Add(Content);
            Controls.Add(_sidebar);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            // Make sure the window fits on small / highly scaled screens.
            if (WindowState != FormWindowState.Normal) return;
            Rectangle area = Screen.FromControl(this).WorkingArea;
            if (Width > area.Width) Width = area.Width;
            if (Height > area.Height) Height = area.Height;
            Location = new Point(Math.Max(area.Left, Math.Min(Left, area.Right - Width)),
                                 Math.Max(area.Top, Math.Min(Top, area.Bottom - Height)));
        }

        private void BuildSidebar()
        {
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Width = 240;
            _sidebar.BackColor = Theme.Sidebar;

            // logo placeholder
            RoundedPanel logo = new RoundedPanel();
            logo.Radius = 12;
            logo.BackColor = Theme.Primary;
            logo.OuterColor = Theme.Sidebar;
            logo.Size = new Size(44, 44);
            logo.Location = new Point(24, 26);
            Label letter = Ui.MakeLabel("G", Theme.Heading, Color.White);
            letter.AutoSize = false;
            letter.Dock = DockStyle.Fill;
            letter.TextAlign = ContentAlignment.MiddleCenter;
            logo.Controls.Add(letter);

            Label brand = Ui.MakeLabel("IronPulse", Theme.Heading, Theme.Text);
            brand.Location = new Point(78, 24);
            Label tagline = Ui.MakeLabel("Gym Manager", Theme.Small, Theme.Muted);
            tagline.Location = new Point(80, 50);

            _sidebar.Controls.Add(logo);
            _sidebar.Controls.Add(brand);
            _sidebar.Controls.Add(tagline);

            AddNav("Dashboard", AppPage.Dashboard, 110);
            AddNav("Members", AppPage.Members, 164);
            AddNav("Membership Plans", AppPage.Plans, 218);
            AddNav("Payments", AppPage.Payments, 272);

            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 104;
            bottom.BackColor = Theme.Sidebar;

            Label user = Ui.MakeLabel("Signed in as " + AuthService.CurrentUser, Theme.Small, Theme.Muted);
            user.Location = new Point(24, 8);

            Button logout = Ui.MakeButton("Logout", ButtonKind.Secondary, 208, 44);
            logout.Location = new Point(16, 40);
            logout.Click += (s, e) =>
            {
                if (Ui.Confirm(this, "Are you sure you want to log out?", "Logout"))
                    Navigator.Go(AppPage.Login);
            };

            bottom.Controls.Add(user);
            bottom.Controls.Add(logout);
            _sidebar.Controls.Add(bottom);
        }

        private void AddNav(string text, AppPage target, int y)
        {
            bool active = (target == _page);

            Button b = new Button();
            b.Text = text;
            b.Size = new Size(208, 46);
            b.Location = new Point(16, y);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.UseVisualStyleBackColor = false;
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(16, 0, 0, 0);
            b.Font = Theme.BodyBold;
            b.Cursor = Cursors.Hand;
            b.BackColor = active ? Theme.Primary : Theme.Sidebar;
            b.ForeColor = active ? Color.White : Theme.Muted;
            b.FlatAppearance.MouseOverBackColor = active ? Theme.Primary : Theme.NavHover;
            if (!active)
            {
                b.MouseEnter += (s, e) => b.ForeColor = Color.White;
                b.MouseLeave += (s, e) => b.ForeColor = Theme.Muted;
            }
            b.Click += (s, e) =>
            {
                if (!active) Navigator.Go(target);
            };
            _sidebar.Controls.Add(b);
        }

        // ------------------------------------------------------------------ layout helpers used by the pages
        protected TableLayoutPanel CreateLayout(params RowStyle[] rows)
        {
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.BackColor = Theme.Background;
            table.Margin = Padding.Empty;
            table.ColumnCount = 1;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            table.RowCount = rows.Length;
            foreach (RowStyle row in rows) table.RowStyles.Add(row);
            return table;
        }

        /// <summary>Page title + subtitle on the left and a strip for action buttons on the right.</summary>
        protected Panel CreateHeader(string title, string subtitle, out FlowLayoutPanel actions, out Label subtitleLabel)
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Theme.Background;
            header.Margin = Padding.Empty;

            Label titleLabel = Ui.MakeLabel(title, Theme.Title, Theme.Text);
            titleLabel.Location = new Point(0, 0);

            subtitleLabel = Ui.MakeLabel(subtitle, Theme.Body, Theme.Muted);
            subtitleLabel.Location = new Point(3, 46);

            actions = new FlowLayoutPanel();
            actions.Dock = DockStyle.Right;
            actions.AutoSize = true;
            actions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            actions.WrapContents = false;
            actions.BackColor = Theme.Background;
            actions.Padding = new Padding(0, 6, 0, 0);

            header.Controls.Add(actions);
            header.Controls.Add(titleLabel);
            header.Controls.Add(subtitleLabel);
            return header;
        }

        protected Button AddAction(FlowLayoutPanel actions, string text, ButtonKind kind, int width)
        {
            Button b = Ui.MakeButton(text, kind, width, 44);
            b.Margin = new Padding(10, 0, 0, 0);
            actions.Controls.Add(b);
            return b;
        }

        protected RoundedPanel CreateGridCard(DataGridView grid)
        {
            RoundedPanel card = new RoundedPanel();
            card.Dock = DockStyle.Fill;
            card.Margin = Padding.Empty;
            card.Padding = new Padding(10);
            card.Controls.Add(grid);
            return card;
        }

        /// <summary>Row with a search box + Search / Reset buttons (used by Members and Payments).</summary>
        protected FlowLayoutPanel CreateSearchBar(string caption, out TextBox box, out Button search, out Button reset)
        {
            FlowLayoutPanel bar = new FlowLayoutPanel();
            bar.Dock = DockStyle.Fill;
            bar.Margin = Padding.Empty;
            bar.BackColor = Theme.Background;
            bar.WrapContents = false;
            bar.Padding = new Padding(0, 8, 0, 0);

            Label label = Ui.MakeLabel(caption, Theme.Body, Theme.Muted);
            label.Margin = new Padding(0, 10, 10, 0);

            box = Ui.MakeTextBox(300);
            box.Margin = new Padding(0, 6, 10, 0);

            search = Ui.MakeButton("Search", ButtonKind.Secondary, 90, 42);
            search.Margin = new Padding(0, 0, 8, 0);
            reset = Ui.MakeButton("Reset", ButtonKind.Secondary, 80, 42);
            reset.Margin = new Padding(0);

            bar.Controls.Add(label);
            bar.Controls.Add(box);
            bar.Controls.Add(search);
            bar.Controls.Add(reset);
            return bar;
        }
    }

    // ====================================================================== base dialog (Add / Edit windows)
    public abstract class DarkDialog : Form
    {
        protected const int BodyWidth = 440;

        protected readonly Panel Body = new Panel();
        protected readonly Button BtnSave;
        protected readonly Button BtnCancel;

        protected DarkDialog(string title, string subtitle, int bodyHeight, string saveText)
        {
            Text = title;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(496, 96 + bodyHeight + 84);

            Label titleLabel = Ui.MakeLabel(title, new Font("Segoe UI", 16F, FontStyle.Bold), Theme.Text);
            titleLabel.Location = new Point(28, 20);
            Label subtitleLabel = Ui.MakeLabel(subtitle, Theme.Body, Theme.Muted);
            subtitleLabel.Location = new Point(30, 56);

            Body.BackColor = Theme.Background;
            Body.Location = new Point(28, 96);
            Body.Size = new Size(BodyWidth, bodyHeight);

            int buttonY = 96 + bodyHeight + 20;
            BtnSave = Ui.MakeButton(saveText, ButtonKind.Primary, 140, 44);
            BtnSave.Location = new Point(496 - 28 - 140, buttonY);
            BtnSave.Click += (s, e) =>
            {
                if (TrySave()) DialogResult = DialogResult.OK;
            };

            BtnCancel = Ui.MakeButton("Cancel", ButtonKind.Secondary, 110, 44);
            BtnCancel.Location = new Point(496 - 28 - 140 - 12 - 110, buttonY);
            BtnCancel.DialogResult = DialogResult.Cancel;

            Controls.Add(titleLabel);
            Controls.Add(subtitleLabel);
            Controls.Add(Body);
            Controls.Add(BtnSave);
            Controls.Add(BtnCancel);

            AcceptButton = BtnSave;
            CancelButton = BtnCancel;
        }

        /// <summary>Validate the input and store the result. Return false to keep the window open.</summary>
        protected abstract bool TrySave();

        protected T AddField<T>(string caption, T control, int x, int y, int width) where T : Control
        {
            Label label = Ui.MakeLabel(caption, Theme.SmallBold, Theme.Muted);
            label.Location = new Point(x, y);

            control.Font = Theme.InputFont;
            control.Location = new Point(x, y + 24);
            control.Width = width;
            StyleInput(control);

            Body.Controls.Add(label);
            Body.Controls.Add(control);
            return control;
        }

        private static void StyleInput(Control control)
        {
            TextBox textBox = control as TextBox;
            if (textBox != null)
            {
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = Theme.Input;
                textBox.ForeColor = Theme.Text;
                return;
            }

            ComboBox combo = control as ComboBox;
            if (combo != null)
            {
                combo.DropDownStyle = ComboBoxStyle.DropDownList;
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = Theme.Input;
                combo.ForeColor = Theme.Text;
                return;
            }

            NumericUpDown numeric = control as NumericUpDown;
            if (numeric != null)
            {
                numeric.BorderStyle = BorderStyle.FixedSingle;
                numeric.BackColor = Theme.Input;
                numeric.ForeColor = Theme.Text;
                return;
            }

            DateTimePicker date = control as DateTimePicker;
            if (date != null)
            {
                date.Format = DateTimePickerFormat.Custom;
                date.CustomFormat = "dd MMM yyyy";
                date.CalendarMonthBackground = Theme.Card;
                date.CalendarForeColor = Theme.Text;
                date.CalendarTitleBackColor = Theme.Primary;
                date.CalendarTitleForeColor = Color.White;
            }
        }

        protected void Invalid(string message, Control focus)
        {
            Ui.Warn(this, message, "Validation");
            if (focus != null) focus.Focus();
        }
    }
}
