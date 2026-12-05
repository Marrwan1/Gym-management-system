using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    /// <summary>Page 5: Payments Management (the Add window is at the bottom of this file).</summary>
    public class PaymentsForm : ShellForm
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly TextBox _search;
        private readonly Label _subtitle;
        private Label _collected, _pending, _count;

        public PaymentsForm() : base(AppPage.Payments, "Payments")
        {
            FlowLayoutPanel actions;
            Panel header = CreateHeader("Payments Management", "", out actions, out _subtitle);
            Button add = AddAction(actions, "+  Add Payment", ButtonKind.Primary, 160);
            Button delete = AddAction(actions, "Delete", ButtonKind.Danger, 100);
            add.Click += (s, e) => { if (PaymentDialog.ShowAdd(this)) LoadGrid(); };
            delete.Click += (s, e) => DeleteSelected();

            // ---- summary cards
            TableLayoutPanel summary = new TableLayoutPanel();
            summary.Dock = DockStyle.Fill;
            summary.Margin = Padding.Empty;
            summary.BackColor = Theme.Background;
            summary.RowCount = 1;
            summary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            summary.ColumnCount = 3;
            for (int i = 0; i < 3; i++) summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));

            RoundedPanel c1 = Ui.StatCard("Total Collected Revenue", Theme.Success, out _collected);
            RoundedPanel c2 = Ui.StatCard("Pending Payments", Theme.Warning, out _pending);
            RoundedPanel c3 = Ui.StatCard("Total Transactions", Theme.Info, out _count);
            c1.Margin = new Padding(0, 0, 16, 14);
            c2.Margin = new Padding(0, 0, 16, 14);
            c3.Margin = new Padding(0, 0, 0, 14);
            summary.Controls.Add(c1, 0, 0);
            summary.Controls.Add(c2, 1, 0);
            summary.Controls.Add(c3, 2, 0);

            // ---- search
            Button searchButton, resetButton;
            FlowLayoutPanel searchBar = CreateSearchBar("Search payments:", out _search, out searchButton, out resetButton);
            _search.TextChanged += (s, e) => LoadGrid();
            _search.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { LoadGrid(); e.SuppressKeyPress = true; }
            };
            searchButton.Click += (s, e) => { LoadGrid(); _search.Focus(); };
            resetButton.Click += (s, e) => { _search.Clear(); _search.Focus(); };

            // ---- table
            Ui.StyleGrid(_grid);
            Ui.AddColumn(_grid, "Payment ID", 12);
            Ui.AddColumn(_grid, "Member Name", 24);
            Ui.AddColumn(_grid, "Amount", 14);
            Ui.AddColumn(_grid, "Payment Date", 16);
            Ui.AddColumn(_grid, "Method", 16);
            Ui.AddColumn(_grid, "Status", 12);
            Ui.ColorStatusColumn(_grid, 5);

            TableLayoutPanel root = CreateLayout(
                new RowStyle(SizeType.Absolute, 78),
                new RowStyle(SizeType.Absolute, 128),
                new RowStyle(SizeType.Absolute, 64),
                new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(summary, 0, 1);
            root.Controls.Add(searchBar, 0, 2);
            root.Controls.Add(CreateGridCard(_grid), 0, 3);
            Content.Controls.Add(root);

            Shown += (s, e) => _grid.ClearSelection();
            LoadGrid();
        }

        private static string Code(Payment p)
        {
            return "PAY-" + p.Id.ToString(CultureInfo.InvariantCulture);
        }

        private void LoadGrid()
        {
            DataStore data = DataStore.Instance;
            string query = _search.Text.Trim();

            var list = data.Payments
                .Where(p => query.Length == 0 ||
                            (Code(p) + " " + p.MemberName + " " + p.Method + " " + p.Status + " " +
                             p.Amount.ToString("0.##", CultureInfo.InvariantCulture) + " " + Ui.Date(p.PaymentDate))
                            .IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderByDescending(p => p.PaymentDate)
                .ThenByDescending(p => p.Id)
                .ToList();

            _grid.Rows.Clear();
            foreach (Payment p in list)
            {
                int index = _grid.Rows.Add(Code(p), p.MemberName, Ui.Money(p.Amount),
                    Ui.Date(p.PaymentDate), p.Method, p.Status);
                _grid.Rows[index].Tag = p.Id;
            }
            _grid.ClearSelection();

            _collected.Text = Ui.Money(data.TotalRevenue);
            _pending.Text = Ui.Money(data.PendingAmount);
            _count.Text = data.Payments.Count.ToString(CultureInfo.InvariantCulture);

            _subtitle.Text = query.Length == 0
                ? data.Payments.Count + " payment records"
                : "Showing " + list.Count + " of " + data.Payments.Count + " payment records";
        }

        private void DeleteSelected()
        {
            int id = Ui.SelectedTag(_grid);
            Payment payment = DataStore.Instance.Payments.FirstOrDefault(p => p.Id == id);
            if (payment == null)
            {
                Ui.Warn(this, "Please select a payment from the table to delete.", "No Payment Selected");
                return;
            }

            bool yes = Ui.Confirm(this,
                "Are you sure you want to delete payment " + Code(payment) + " (" + Ui.Money(payment.Amount) +
                " from " + payment.MemberName + ")?\n\nThis cannot be undone.",
                "Delete Payment");
            if (!yes) return;

            DataStore.Instance.DeletePayment(payment.Id);
            LoadGrid();
            Ui.Info(this, "Payment deleted successfully.", "Payment Deleted");
        }
    }

    /// <summary>Window used to record a new payment.</summary>
    public class PaymentDialog : DarkDialog
    {
        private sealed class MemberItem
        {
            public Member Member;
            public override string ToString() { return "#" + Member.Id + "   " + Member.FullName; }
        }

        private readonly ComboBox _member = new ComboBox();
        private readonly NumericUpDown _amount = new NumericUpDown();
        private readonly DateTimePicker _date = new DateTimePicker();
        private readonly ComboBox _method = new ComboBox();
        private readonly ComboBox _status = new ComboBox();

        public Payment Result { get; private set; }

        public PaymentDialog()
            : base("Add Payment", "Record a payment received from a member.", 215, "Save Payment")
        {
            foreach (Member m in DataStore.Instance.Members)
                _member.Items.Add(new MemberItem { Member = m });
            AddField("MEMBER", _member, 0, 0, BodyWidth);

            _amount.Minimum = 0;
            _amount.Maximum = 100000;
            _amount.DecimalPlaces = 2;
            _amount.Increment = 5;
            AddField("AMOUNT ($)", _amount, 0, 70, 210);

            AddField("PAYMENT DATE", _date, 230, 70, 210);

            _method.Items.AddRange(Payment.Methods);
            AddField("PAYMENT METHOD", _method, 0, 140, 210);

            _status.Items.AddRange(Payment.Statuses);
            AddField("STATUS", _status, 230, 140, 210);

            _method.SelectedIndex = 0;
            _status.SelectedIndex = 0;
            _date.Value = DateTime.Today;

            // Choosing a member pre-fills the price of their membership plan.
            _member.SelectedIndexChanged += (s, e) =>
            {
                MemberItem item = _member.SelectedItem as MemberItem;
                if (item == null) return;
                MembershipPlan plan = DataStore.Instance.GetPlanByName(item.Member.MembershipType);
                if (plan != null && plan.Price <= _amount.Maximum)
                    _amount.Value = plan.Price;
            };
        }

        protected override bool TrySave()
        {
            MemberItem item = _member.SelectedItem as MemberItem;
            if (item == null)
            {
                Invalid("Please select the member who made the payment.", _member);
                return false;
            }

            if (_amount.Value <= 0)
            {
                Invalid("The amount must be greater than zero.", _amount);
                return false;
            }

            Result = new Payment
            {
                MemberId = item.Member.Id,
                MemberName = item.Member.FullName,
                Amount = _amount.Value,
                PaymentDate = _date.Value.Date,
                Method = _method.Text,
                Status = _status.Text
            };
            return true;
        }

        /// <summary>Shows the Add Payment window and saves the payment. Returns true if one was added.</summary>
        public static bool ShowAdd(IWin32Window owner)
        {
            if (DataStore.Instance.Members.Count == 0)
            {
                Ui.Warn(owner, "There are no members yet.\nPlease add a member before recording a payment.", "Add Payment");
                return false;
            }

            using (PaymentDialog dialog = new PaymentDialog())
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
                DataStore.Instance.AddPayment(dialog.Result);
                Ui.Info(owner, "Payment of " + Ui.Money(dialog.Result.Amount) + " from " + dialog.Result.MemberName + " was recorded.", "Payment Added");
                return true;
            }
        }
    }
}
