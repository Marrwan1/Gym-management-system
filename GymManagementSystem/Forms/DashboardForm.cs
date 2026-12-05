using System;
using System.Globalization;
using System.Windows.Forms;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    /// <summary>Page 2: Dashboard.</summary>
    public class DashboardForm : ShellForm
    {
        private Label _total, _active, _expired, _revenue;
        private readonly DataGridView _grid = new DataGridView();

        public DashboardForm() : base(AppPage.Dashboard, "Dashboard")
        {
            FlowLayoutPanel actions;
            Label subtitle;
            Panel header = CreateHeader("Welcome back, " + AuthService.CurrentUser,
                DateTime.Now.ToString("dddd, dd MMMM yyyy", CultureInfo.InvariantCulture), out actions, out subtitle);

            TableLayoutPanel root = CreateLayout(
                new RowStyle(SizeType.Absolute, 78),
                new RowStyle(SizeType.Absolute, 130),
                new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(BuildCards(), 0, 1);
            root.Controls.Add(BuildBottom(), 0, 2);
            Content.Controls.Add(root);

            // The numbers refresh automatically whenever data changes.
            DataStore.Instance.Changed += OnDataChanged;
            FormClosed += (s, e) => DataStore.Instance.Changed -= OnDataChanged;
            Shown += (s, e) => _grid.ClearSelection();

            RefreshData();
        }

        private Control BuildCards()
        {
            TableLayoutPanel row = new TableLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.Margin = Padding.Empty;
            row.BackColor = Theme.Background;
            row.RowCount = 1;
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            row.ColumnCount = 4;
            for (int i = 0; i < 4; i++) row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            row.Controls.Add(Card("Total Members", Theme.Info, out _total, 0), 0, 0);
            row.Controls.Add(Card("Active Members", Theme.Success, out _active, 1), 1, 0);
            row.Controls.Add(Card("Expired Memberships", Theme.Primary, out _expired, 2), 2, 0);
            row.Controls.Add(Card("Total Revenue", Theme.Warning, out _revenue, 3), 3, 0);
            return row;
        }

        private static RoundedPanel Card(string caption, System.Drawing.Color color, out Label value, int index)
        {
            RoundedPanel card = Ui.StatCard(caption, color, out value);
            card.Margin = new Padding(0, 0, index == 3 ? 0 : 16, 18);
            return card;
        }

        private Control BuildBottom()
        {
            TableLayoutPanel row = new TableLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.Margin = Padding.Empty;
            row.BackColor = Theme.Background;
            row.RowCount = 1;
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            row.ColumnCount = 2;
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));

            // ---- recent members table
            Ui.StyleGrid(_grid);
            Ui.AddColumn(_grid, "ID", 10);
            Ui.AddColumn(_grid, "Full Name", 30);
            Ui.AddColumn(_grid, "Membership", 20);
            Ui.AddColumn(_grid, "Join Date", 22);
            Ui.AddColumn(_grid, "Status", 18);
            Ui.ColorStatusColumn(_grid, 4);

            RoundedPanel recent = new RoundedPanel();
            recent.Dock = DockStyle.Fill;
            recent.Margin = new Padding(0, 0, 16, 0);
            recent.Padding = new Padding(20, 16, 20, 14);
            Label recentTitle = Ui.MakeLabel("Recent Members", Theme.Heading, Theme.Text);
            recentTitle.AutoSize = false;
            recentTitle.Dock = DockStyle.Top;
            recentTitle.Height = 40;
            recent.Controls.Add(_grid);
            recent.Controls.Add(recentTitle);

            // ---- quick navigation buttons
            RoundedPanel quick = new RoundedPanel();
            quick.Dock = DockStyle.Fill;
            quick.Margin = Padding.Empty;
            quick.Padding = new Padding(20, 16, 20, 8);
            Label quickTitle = Ui.MakeLabel("Quick Actions", Theme.Heading, Theme.Text);
            quickTitle.AutoSize = false;
            quickTitle.Dock = DockStyle.Top;
            quickTitle.Height = 40;

            TableLayoutPanel buttons = new TableLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.BackColor = Theme.Card;
            buttons.ColumnCount = 1;
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            buttons.RowCount = 5;
            for (int i = 0; i < 5; i++) buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

            AddQuick(buttons, 0, "+  Add New Member", ButtonKind.Primary, (s, e) => MemberDialog.ShowAdd(this));
            AddQuick(buttons, 1, "Record Payment", ButtonKind.Secondary, (s, e) => PaymentDialog.ShowAdd(this));
            AddQuick(buttons, 2, "Members", ButtonKind.Secondary, (s, e) => Navigator.Go(AppPage.Members));
            AddQuick(buttons, 3, "Membership Plans", ButtonKind.Secondary, (s, e) => Navigator.Go(AppPage.Plans));
            AddQuick(buttons, 4, "Payments", ButtonKind.Secondary, (s, e) => Navigator.Go(AppPage.Payments));

            quick.Controls.Add(buttons);
            quick.Controls.Add(quickTitle);

            row.Controls.Add(recent, 0, 0);
            row.Controls.Add(quick, 1, 0);
            return row;
        }

        private static void AddQuick(TableLayoutPanel table, int row, string text, ButtonKind kind, EventHandler onClick)
        {
            Button button = Ui.MakeButton(text, kind, 100, 44);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0, 0, 0, 10);
            button.Click += onClick;
            table.Controls.Add(button, 0, row);
        }

        private void OnDataChanged(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void RefreshData()
        {
            DataStore data = DataStore.Instance;

            _total.Text = data.TotalMembers.ToString(CultureInfo.InvariantCulture);
            _active.Text = data.ActiveMembers.ToString(CultureInfo.InvariantCulture);
            _expired.Text = data.ExpiredMembers.ToString(CultureInfo.InvariantCulture);
            _revenue.Text = Ui.Money(data.TotalRevenue);

            _grid.Rows.Clear();
            foreach (Member m in data.RecentMembers(6))
            {
                int index = _grid.Rows.Add(m.Id.ToString(CultureInfo.InvariantCulture), m.FullName,
                    m.MembershipType, Ui.Date(m.JoinDate), m.Status);
                _grid.Rows[index].Tag = m.Id;
            }
            _grid.ClearSelection();
        }
    }
}
