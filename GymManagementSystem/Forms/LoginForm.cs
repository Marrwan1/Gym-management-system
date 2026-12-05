using System;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.Services;

namespace GymManagementSystem.Forms
{
    /// <summary>Page 1: Login.</summary>
    public class LoginForm : Form
    {
        private readonly TextBox _txtUser = Ui.MakeTextBox(340);
        private readonly TextBox _txtPass = Ui.MakeTextBox(340);
        private readonly Panel _right = new Panel();
        private readonly Panel _box = new Panel();

        public LoginForm()
        {
            Text = "IronPulse Fitness  |  Login";
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(900, 560);

            // ---------------------------------------------------------- left: gym name + logo placeholder
            Panel left = new Panel();
            left.Dock = DockStyle.Left;
            left.Width = 360;
            left.BackColor = Theme.Primary;

            RoundedPanel logo = new RoundedPanel();
            logo.Radius = 16;
            logo.BackColor = Color.White;
            logo.OuterColor = Theme.Primary;
            logo.Size = new Size(72, 72);
            logo.Location = new Point(44, 70);
            Label letter = Ui.MakeLabel("G", new Font("Segoe UI", 28F, FontStyle.Bold), Theme.Primary);
            letter.AutoSize = false;
            letter.Dock = DockStyle.Fill;
            letter.TextAlign = ContentAlignment.MiddleCenter;
            logo.Controls.Add(letter);

            Label name = Ui.MakeLabel("IronPulse", new Font("Segoe UI", 30F, FontStyle.Bold), Color.White);
            name.Location = new Point(38, 160);
            Label club = Ui.MakeLabel("FITNESS CLUB", new Font("Segoe UI", 12F, FontStyle.Bold), Color.FromArgb(255, 214, 217));
            club.Location = new Point(44, 220);
            Label blurb = Ui.MakeLabel("Manage members, plans and payments in one place.", new Font("Segoe UI", 12F), Color.White);
            blurb.AutoSize = false;
            blurb.Size = new Size(270, 70);
            blurb.Location = new Point(44, 280);

            left.Controls.Add(logo);
            left.Controls.Add(name);
            left.Controls.Add(club);
            left.Controls.Add(blurb);

            // ---------------------------------------------------------- right: login form
            _right.Dock = DockStyle.Fill;
            _right.BackColor = Theme.Background;

            _box.Size = new Size(340, 390);
            _box.BackColor = Theme.Background;

            Label title = Ui.MakeLabel("Welcome Back", new Font("Segoe UI", 24F, FontStyle.Bold), Theme.Text);
            title.Location = new Point(0, 0);
            Label subtitle = Ui.MakeLabel("Sign in to open your dashboard", Theme.Body, Theme.Muted);
            subtitle.Location = new Point(2, 52);

            Label userCaption = Ui.MakeLabel("Username", Theme.SmallBold, Theme.Muted);
            userCaption.Location = new Point(0, 108);
            _txtUser.Location = new Point(0, 132);

            Label passCaption = Ui.MakeLabel("Password", Theme.SmallBold, Theme.Muted);
            passCaption.Location = new Point(0, 182);
            _txtPass.Location = new Point(0, 206);
            _txtPass.UseSystemPasswordChar = true;

            CheckBox show = new CheckBox();
            show.Text = "Show password";
            show.ForeColor = Theme.Muted;
            show.BackColor = Theme.Background;
            show.AutoSize = true;
            show.Location = new Point(0, 248);
            show.CheckedChanged += (s, e) => _txtPass.UseSystemPasswordChar = !show.Checked;

            Button login = Ui.MakeButton("LOGIN", ButtonKind.Primary, 340, 48);
            login.Location = new Point(0, 292);
            login.Click += (s, e) => DoLogin();

            Label hint = Ui.MakeLabel("Default login:  admin  /  1234", Theme.Small, Theme.Muted);
            hint.AutoSize = false;
            hint.TextAlign = ContentAlignment.MiddleCenter;
            hint.Size = new Size(340, 24);
            hint.Location = new Point(0, 352);

            _box.Controls.Add(title);
            _box.Controls.Add(subtitle);
            _box.Controls.Add(userCaption);
            _box.Controls.Add(_txtUser);
            _box.Controls.Add(passCaption);
            _box.Controls.Add(_txtPass);
            _box.Controls.Add(show);
            _box.Controls.Add(login);
            _box.Controls.Add(hint);

            _right.Controls.Add(_box);
            _right.Resize += (s, e) => CenterBox();

            Controls.Add(_right);
            Controls.Add(left);

            AcceptButton = login;
            Shown += (s, e) => { CenterBox(); _txtUser.Focus(); };
        }

        private void CenterBox()
        {
            _box.Location = new Point(Math.Max(0, (_right.Width - _box.Width) / 2),
                                      Math.Max(0, (_right.Height - _box.Height) / 2));
        }

        private void DoLogin()
        {
            string user = _txtUser.Text.Trim();
            string pass = _txtPass.Text;

            if (user.Length == 0)
            {
                Ui.Warn(this, "Please enter your username.", "Login");
                _txtUser.Focus();
                return;
            }
            if (pass.Length == 0)
            {
                Ui.Warn(this, "Please enter your password.", "Login");
                _txtPass.Focus();
                return;
            }
            if (!AuthService.Login(user, pass))
            {
                Ui.Error(this, "Invalid username or password.\nPlease try again.", "Login Failed");
                _txtPass.Clear();
                _txtPass.Focus();
                return;
            }

            Navigator.Go(AppPage.Dashboard);
        }
    }
}
