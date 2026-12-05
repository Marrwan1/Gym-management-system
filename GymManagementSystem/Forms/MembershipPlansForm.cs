using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    /// <summary>Page 4: Membership Plans shown as cards (the Add / Edit window is at the bottom of this file).</summary>
    public class MembershipPlansForm : ShellForm
    {
        private readonly FlowLayoutPanel _flow = new FlowLayoutPanel();
        private readonly Label _subtitle;

        public MembershipPlansForm() : base(AppPage.Plans, "Membership Plans")
        {
            FlowLayoutPanel actions;
            Panel header = CreateHeader("Membership Plans", "", out actions, out _subtitle);
            Button add = AddAction(actions, "+  Add Plan", ButtonKind.Primary, 150);
            add.Click += (s, e) => AddPlan();

            _flow.Dock = DockStyle.Fill;
            _flow.Margin = Padding.Empty;
            _flow.BackColor = Theme.Background;
            _flow.AutoScroll = true;
            _flow.WrapContents = true;
            _flow.Padding = new Padding(0, 4, 0, 0);

            TableLayoutPanel root = CreateLayout(
                new RowStyle(SizeType.Absolute, 78),
                new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(_flow, 0, 1);
            Content.Controls.Add(root);

            LoadCards();
        }

        private void LoadCards()
        {
            DataStore data = DataStore.Instance;

            _flow.SuspendLayout();
            Control[] old = _flow.Controls.Cast<Control>().ToArray();
            _flow.Controls.Clear();
            foreach (Control c in old) c.Dispose();

            foreach (MembershipPlan plan in data.Plans)
                _flow.Controls.Add(CreateCard(plan));

            if (data.Plans.Count == 0)
            {
                Label empty = Ui.MakeLabel("No plans yet. Click \"+ Add Plan\" to create one.", Theme.Body, Theme.Muted);
                empty.Margin = new Padding(4, 20, 0, 0);
                _flow.Controls.Add(empty);
            }

            _flow.ResumeLayout(true);
            _subtitle.Text = data.Plans.Count + (data.Plans.Count == 1 ? " plan available" : " plans available");
        }

        private RoundedPanel CreateCard(MembershipPlan plan)
        {
            int members = DataStore.Instance.MemberCountForPlan(plan.Name);

            RoundedPanel card = new RoundedPanel();
            card.Size = new Size(290, 360);
            card.Margin = new Padding(0, 0, 24, 24);
            card.Radius = 18;

            Label name = Ui.MakeLabel(plan.Name, new Font("Segoe UI", 16F, FontStyle.Bold), Theme.Text);
            name.AutoSize = false;
            name.AutoEllipsis = true;
            name.Size = new Size(240, 34);
            name.Location = new Point(24, 24);

            Label price = Ui.MakeLabel(Ui.Money(plan.Price), new Font("Segoe UI", 26F, FontStyle.Bold), Theme.Primary);
            price.AutoSize = false;
            price.AutoEllipsis = true;
            price.Size = new Size(250, 50);
            price.Location = new Point(22, 66);

            Label duration = Ui.MakeLabel("Duration: " + plan.DurationText, Theme.BodyBold, Theme.Muted);
            duration.Location = new Point(26, 122);

            Label description = Ui.MakeLabel(plan.Description, Theme.Body, Color.FromArgb(205, 210, 224));
            description.AutoSize = false;
            description.Size = new Size(240, 90);
            description.Location = new Point(26, 162);

            Label count = Ui.MakeLabel(members == 1 ? "1 member on this plan" : members + " members on this plan",
                Theme.SmallBold, Theme.Muted);
            count.Location = new Point(26, 262);

            Button edit = Ui.MakeButton("Edit", ButtonKind.Secondary, 118, 42);
            edit.Location = new Point(24, 300);
            edit.Click += (s, e) => EditPlan(plan);

            Button delete = Ui.MakeButton("Delete", ButtonKind.Danger, 118, 42);
            delete.Location = new Point(148, 300);
            delete.Click += (s, e) => DeletePlan(plan);

            card.Controls.Add(name);
            card.Controls.Add(price);
            card.Controls.Add(duration);
            card.Controls.Add(description);
            card.Controls.Add(count);
            card.Controls.Add(edit);
            card.Controls.Add(delete);
            return card;
        }

        // Rebuild after the click handler finished (the clicked card is disposed during a rebuild).
        private void ReloadLater()
        {
            BeginInvoke(new Action(LoadCards));
        }

        private void AddPlan()
        {
            using (PlanDialog dialog = new PlanDialog(null))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                DataStore.Instance.AddPlan(dialog.Result);
                LoadCards();
                Ui.Info(this, "Plan \"" + dialog.Result.Name + "\" was added successfully.", "Plan Added");
            }
        }

        private void EditPlan(MembershipPlan plan)
        {
            using (PlanDialog dialog = new PlanDialog(plan.Clone()))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                DataStore.Instance.UpdatePlan(dialog.Result);
                ReloadLater();
                Ui.Info(this, "Plan \"" + dialog.Result.Name + "\" was updated successfully.", "Plan Updated");
            }
        }

        private void DeletePlan(MembershipPlan plan)
        {
            int members = DataStore.Instance.MemberCountForPlan(plan.Name);
            string message = "Are you sure you want to delete the \"" + plan.Name + "\" plan?";
            if (members > 0)
                message += "\n\n" + members + (members == 1 ? " member is" : " members are") +
                           " on this plan. They keep their membership, but the plan will no longer be available.";

            if (!Ui.Confirm(this, message, "Delete Plan")) return;

            DataStore.Instance.DeletePlan(plan.Id);
            ReloadLater();
            Ui.Info(this, "Plan deleted successfully.", "Plan Deleted");
        }
    }

    /// <summary>Add / Edit plan window.</summary>
    public class PlanDialog : DarkDialog
    {
        private readonly MembershipPlan _original;
        private readonly TextBox _name = new TextBox();
        private readonly NumericUpDown _months = new NumericUpDown();
        private readonly NumericUpDown _price = new NumericUpDown();
        private readonly TextBox _description = new TextBox();

        public MembershipPlan Result { get; private set; }

        public PlanDialog(MembershipPlan existing)
            : base(existing == null ? "Add Membership Plan" : "Edit Membership Plan",
                   existing == null ? "Create a new plan for your members." : "Update the plan details below.",
                   272,
                   existing == null ? "Add Plan" : "Save Changes")
        {
            _original = existing;

            AddField("PLAN NAME", _name, 0, 0, BodyWidth);

            _months.Minimum = 1;
            _months.Maximum = 36;
            _months.Value = 1;
            AddField("DURATION (MONTHS)", _months, 0, 70, 210);

            _price.Minimum = 0;
            _price.Maximum = 100000;
            _price.DecimalPlaces = 2;
            _price.Increment = 5;
            AddField("PRICE ($)", _price, 230, 70, 210);

            AddField("DESCRIPTION", _description, 0, 140, BodyWidth);
            _description.Multiline = true;
            _description.AcceptsReturn = true;
            _description.ScrollBars = ScrollBars.Vertical;
            _description.Height = 100;

            if (existing != null)
            {
                _name.Text = existing.Name;
                _months.Value = Math.Max(_months.Minimum, Math.Min(_months.Maximum, existing.DurationMonths));
                _price.Value = Math.Max(_price.Minimum, Math.Min(_price.Maximum, existing.Price));
                _description.Text = existing.Description;
            }

            Shown += (s, e) => _name.Focus();
        }

        protected override bool TrySave()
        {
            string name = _name.Text.Trim();
            string description = _description.Text.Trim();
            int id = _original != null ? _original.Id : 0;

            if (name.Length < 2)
            {
                Invalid("Please enter a plan name (at least 2 characters).", _name);
                return false;
            }

            if (DataStore.Instance.Plans.Any(p => p.Id != id && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                Invalid("A plan named \"" + name + "\" already exists. Please choose a different name.", _name);
                return false;
            }

            if (_price.Value <= 0)
            {
                Invalid("The price must be greater than zero.", _price);
                return false;
            }

            if (description.Length == 0)
            {
                Invalid("Please enter a short description for the plan.", _description);
                return false;
            }

            Result = new MembershipPlan
            {
                Id = id,
                Name = name,
                DurationMonths = (int)_months.Value,
                Price = _price.Value,
                Description = description
            };
            return true;
        }
    }
}
