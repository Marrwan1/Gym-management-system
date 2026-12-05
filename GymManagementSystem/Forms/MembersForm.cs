using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    /// <summary>Page 3: Members Management (the Add / Edit window is at the bottom of this file).</summary>
    public class MembersForm : ShellForm
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly TextBox _search;
        private readonly Label _subtitle;

        public MembersForm() : base(AppPage.Members, "Members")
        {
            FlowLayoutPanel actions;
            Panel header = CreateHeader("Members Management", "", out actions, out _subtitle);

            Button add = AddAction(actions, "+  Add Member", ButtonKind.Primary, 150);
            Button edit = AddAction(actions, "Edit", ButtonKind.Secondary, 90);
            Button delete = AddAction(actions, "Delete", ButtonKind.Danger, 100);
            add.Click += (s, e) => { if (MemberDialog.ShowAdd(this)) LoadGrid(); };
            edit.Click += (s, e) => EditSelected();
            delete.Click += (s, e) => DeleteSelected();

            Button searchButton, resetButton;
            FlowLayoutPanel searchBar = CreateSearchBar("Search by name or ID:", out _search, out searchButton, out resetButton);
            _search.TextChanged += (s, e) => LoadGrid();
            _search.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { LoadGrid(); e.SuppressKeyPress = true; }
            };
            searchButton.Click += (s, e) => { LoadGrid(); _search.Focus(); };
            resetButton.Click += (s, e) => { _search.Clear(); _search.Focus(); };

            Ui.StyleGrid(_grid);
            Ui.AddColumn(_grid, "ID", 7);
            Ui.AddColumn(_grid, "Full Name", 18);
            Ui.AddColumn(_grid, "Phone Number", 16);
            Ui.AddColumn(_grid, "Age", 6);
            Ui.AddColumn(_grid, "Gender", 8);
            Ui.AddColumn(_grid, "Membership", 12);
            Ui.AddColumn(_grid, "Join Date", 12);
            Ui.AddColumn(_grid, "Expiry Date", 12);
            Ui.AddColumn(_grid, "Status", 10);
            Ui.ColorStatusColumn(_grid, 8);
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };

            TableLayoutPanel root = CreateLayout(
                new RowStyle(SizeType.Absolute, 78),
                new RowStyle(SizeType.Absolute, 64),
                new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(searchBar, 0, 1);
            root.Controls.Add(CreateGridCard(_grid), 0, 2);
            Content.Controls.Add(root);

            Shown += (s, e) => _grid.ClearSelection();
            LoadGrid();
        }

        private void LoadGrid()
        {
            DataStore data = DataStore.Instance;
            string query = _search.Text.Trim();

            var list = data.Members
                .Where(m => query.Length == 0
                            || m.FullName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                            || m.Id.ToString(CultureInfo.InvariantCulture).Contains(query))
                .OrderBy(m => m.Id)
                .ToList();

            _grid.Rows.Clear();
            foreach (Member m in list)
            {
                int index = _grid.Rows.Add(
                    m.Id.ToString(CultureInfo.InvariantCulture), m.FullName, m.Phone,
                    m.Age.ToString(CultureInfo.InvariantCulture), m.Gender, m.MembershipType,
                    Ui.Date(m.JoinDate), Ui.Date(m.ExpiryDate), m.Status);
                _grid.Rows[index].Tag = m.Id;
            }
            _grid.ClearSelection();

            _subtitle.Text = query.Length == 0
                ? data.Members.Count + " members registered"
                : "Showing " + list.Count + " of " + data.Members.Count + " members";
        }

        private Member SelectedMember(string actionText)
        {
            int id = Ui.SelectedTag(_grid);
            Member member = id < 0 ? null : DataStore.Instance.GetMember(id);
            if (member == null)
                Ui.Warn(this, "Please select a member from the table to " + actionText + ".", "No Member Selected");
            return member;
        }

        private void EditSelected()
        {
            Member member = SelectedMember("edit");
            if (member == null) return;

            using (MemberDialog dialog = new MemberDialog(member.Clone()))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                DataStore.Instance.UpdateMember(dialog.Result);
                LoadGrid();
                Ui.Info(this, "Member \"" + dialog.Result.FullName + "\" was updated successfully.", "Member Updated");
            }
        }

        private void DeleteSelected()
        {
            Member member = SelectedMember("delete");
            if (member == null) return;

            bool yes = Ui.Confirm(this,
                "Are you sure you want to delete \"" + member.FullName + "\" (ID " + member.Id + ")?\n\n" +
                "This cannot be undone. Existing payment records are kept.",
                "Delete Member");
            if (!yes) return;

            DataStore.Instance.DeleteMember(member.Id);
            LoadGrid();
            Ui.Info(this, "Member deleted successfully.", "Member Deleted");
        }
    }

    /// <summary>Add / Edit member window. Pass null to add, or a copy of a member to edit.</summary>
    public class MemberDialog : DarkDialog
    {
        private readonly Member _original;
        private readonly TextBox _name = new TextBox();
        private readonly TextBox _phone = new TextBox();
        private readonly NumericUpDown _age = new NumericUpDown();
        private readonly ComboBox _gender = new ComboBox();
        private readonly ComboBox _plan = new ComboBox();
        private readonly DateTimePicker _join = new DateTimePicker();
        private readonly DateTimePicker _expiry = new DateTimePicker();

        public Member Result { get; private set; }

        public MemberDialog(Member existing)
            : base(existing == null ? "Add New Member" : "Edit Member",
                   existing == null ? "Enter the member details below." : "Update the member details below.",
                   345,
                   existing == null ? "Add Member" : "Save Changes")
        {
            _original = existing;

            AddField("FULL NAME", _name, 0, 0, BodyWidth);
            AddField("PHONE NUMBER", _phone, 0, 70, BodyWidth);

            _age.Minimum = 12;
            _age.Maximum = 90;
            _age.Value = 25;
            AddField("AGE", _age, 0, 140, 210);

            _gender.Items.AddRange(new object[] { "Male", "Female" });
            AddField("GENDER", _gender, 230, 140, 210);

            foreach (MembershipPlan plan in DataStore.Instance.Plans)
                _plan.Items.Add(plan.Name);
            AddField("MEMBERSHIP TYPE", _plan, 0, 210, BodyWidth);

            AddField("JOIN DATE", _join, 0, 280, 210);
            AddField("EXPIRY DATE", _expiry, 230, 280, 210);

            if (existing != null)
            {
                _name.Text = existing.FullName;
                _phone.Text = existing.Phone;
                _age.Value = Math.Max(_age.Minimum, Math.Min(_age.Maximum, existing.Age));
                _gender.SelectedItem = existing.Gender;
                if (!_plan.Items.Contains(existing.MembershipType))
                    _plan.Items.Add(existing.MembershipType);
                _plan.SelectedItem = existing.MembershipType;
                _join.Value = existing.JoinDate;
                _expiry.Value = existing.ExpiryDate;
            }
            else
            {
                _gender.SelectedIndex = 0;
                if (_plan.Items.Count > 0) _plan.SelectedIndex = 0;
                _join.Value = DateTime.Today;
                UpdateExpiry();
            }

            // Expiry date = join date + plan duration (it can still be changed by hand).
            _plan.SelectedIndexChanged += (s, e) => UpdateExpiry();
            _join.ValueChanged += (s, e) => UpdateExpiry();
            Shown += (s, e) => _name.Focus();
        }

        private void UpdateExpiry()
        {
            MembershipPlan plan = DataStore.Instance.GetPlanByName(_plan.Text);
            if (plan != null)
                _expiry.Value = _join.Value.Date.AddMonths(plan.DurationMonths);
        }

        protected override bool TrySave()
        {
            string name = _name.Text.Trim();
            string phone = _phone.Text.Trim();

            if (name.Length < 3 || !name.Any(char.IsLetter))
            {
                Invalid("Please enter the member's full name (at least 3 characters).", _name);
                return false;
            }

            int digits = phone.Count(char.IsDigit);
            if (!Regex.IsMatch(phone, @"^[0-9+()\-\s]+$") || digits < 7 || digits > 15)
            {
                Invalid("Please enter a valid phone number (7 to 15 digits).", _phone);
                return false;
            }

            if (_gender.SelectedIndex < 0)
            {
                Invalid("Please select the member's gender.", _gender);
                return false;
            }

            if (_plan.SelectedIndex < 0)
            {
                Invalid("Please select a membership type.", _plan);
                return false;
            }

            if (_expiry.Value.Date < _join.Value.Date)
            {
                Invalid("The expiry date cannot be earlier than the join date.", _expiry);
                return false;
            }

            Result = new Member
            {
                Id = _original != null ? _original.Id : 0,
                FullName = name,
                Phone = phone,
                Age = (int)_age.Value,
                Gender = _gender.Text,
                MembershipType = _plan.Text,
                JoinDate = _join.Value.Date,
                ExpiryDate = _expiry.Value.Date
            };
            return true;
        }

        /// <summary>Shows the Add Member window and saves the new member. Returns true if one was added.</summary>
        public static bool ShowAdd(IWin32Window owner)
        {
            if (DataStore.Instance.Plans.Count == 0)
            {
                Ui.Warn(owner, "There are no membership plans yet.\nPlease create a plan first.", "Add Member");
                return false;
            }

            using (MemberDialog dialog = new MemberDialog(null))
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
                DataStore.Instance.AddMember(dialog.Result);
                Ui.Info(owner, "Member \"" + dialog.Result.FullName + "\" was added successfully.", "Member Added");
                return true;
            }
        }
    }
}
