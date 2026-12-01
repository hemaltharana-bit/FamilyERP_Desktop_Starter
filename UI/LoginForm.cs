using FamilyERP.Desktop.Data;
using System.Net.Mail;

namespace FamilyERP.Desktop.UI;

public sealed class LoginForm : Form
{
    private readonly TextBox name = Theme.Input("Full name");
    private readonly TextBox email = Theme.Input("Email address");
    private readonly TextBox password = Theme.Input("Password (at least 12 characters)", true);
    private readonly TextBox confirm = Theme.Input("Confirm password", true);
    private readonly bool setup;

    public LoginForm()
    {
        setup = !Database.HasUsers();
        Text = "FamilyERP - " + (setup ? "First-run setup" : "Login");
        BackColor = Theme.Bg;
        ClientSize = new Size(530, setup ? 570 : 410);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var outer = Theme.Stack();
        outer.Padding = new Padding(100, 45, 50, 15);
        Controls.Add(outer);
        outer.Controls.Add(Theme.Text("FAMILY ERP", 25, true));
        outer.Controls.Add(Theme.Text(setup ? "Create the family administrator" : "Sign in to your household", 11));
        outer.Controls.Add(Theme.Text("Offline • Windows desktop • LKR", 9));
        if (setup) outer.Controls.Add(name);
        outer.Controls.Add(email);
        outer.Controls.Add(password);
        if (setup) outer.Controls.Add(confirm);
        var submit = Theme.Button(setup ? "Create admin account" : "Sign in", Submit);
        outer.Controls.Add(submit);
        AcceptButton = submit;
    }

    private void Submit(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email.Text) ||
                string.IsNullOrEmpty(password.Text))
                throw new ArgumentException("Enter email and password.");
            if (setup)
            {
                if (name.Text.Trim().Length < 2) throw new ArgumentException("Enter a full name.");
                _ = new MailAddress(email.Text.Trim());
                if (password.Text.Length < 12) throw new ArgumentException("Use at least 12 password characters.");
                if (password.Text != confirm.Text) throw new ArgumentException("Passwords do not match.");
                if (!Database.CreateFirstAdmin(name.Text, email.Text, password.Text))
                    throw new InvalidOperationException("Administrator already exists.");
                MessageBox.Show("Administrator created. Sign in using your new credentials.");
                Hide();
                using var login = new LoginForm();
                login.ShowDialog();
                Close();
                return;
            }
            var user = Database.Authenticate(email.Text, password.Text);
            if (user == null)
            {
                MessageBox.Show("Invalid email or password.", "Sign-in failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Hide();
            using (var app = new DashboardForm(user)) app.ShowDialog();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "FamilyERP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
