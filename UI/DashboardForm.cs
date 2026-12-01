using FamilyERP.Desktop.Data;
using FamilyERP.Desktop.Models;
using FamilyERP.Desktop.Services;
using System.Globalization;

namespace FamilyERP.Desktop.UI;

public sealed partial class DashboardForm : Form
{
    private readonly User user;
    private readonly Panel content = new() { Dock = DockStyle.Fill, BackColor = Theme.Bg };
    private readonly Label section = new()
    {
        Text = "Overview",
        AutoSize = true,
        Font = new Font("Segoe UI", 20, FontStyle.Bold),
        ForeColor = Theme.Navy
    };
    private readonly string month = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
    private static readonly string[] ExpenseCategories =
    { "Groceries", "Housing", "Utilities", "Transport", "Education", "Healthcare", "Entertainment", "Other" };
    private static readonly string[] IncomeCategories =
    { "Salary", "Business", "Investment", "Gift", "Other" };

    public DashboardForm(User user)
    {
        this.user = user;
        Text = "FamilyERP | Desktop Household Finance";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1000, 700);
        BackColor = Theme.Bg;

        var sidebar = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            Width = 222,
            BackColor = Theme.Navy,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(12, 22, 9, 15)
        };
        var brand = Theme.Text("  FAMILY ERP", 19, true);
        brand.ForeColor = Color.White;
        brand.Margin = new Padding(0, 0, 0, 34);
        sidebar.Controls.Add(brand);
        Nav(sidebar, "Overview", ShowOverview);
        Nav(sidebar, "Income & Expenses", ShowEntries);
        if (user.Role == "ADMIN")
        {
            Nav(sidebar, "Family Members", ShowMembers);
            Nav(sidebar, "Member Insights", ShowMemberInsights);
            Nav(sidebar, "Monthly Budgets", ShowBudgets);
        }
        Nav(sidebar, "Goals & Dreams", ShowGoals);
        Nav(sidebar, "Investment Planner", ShowInvestments);
        Nav(sidebar, "Analytics", ShowAnalytics);
        Nav(sidebar, "Reports", ShowReports);
        Nav(sidebar, "Log Out", (s, e) => Close());

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 85,
            BackColor = Color.White,
            Padding = new Padding(25, 16, 25, 10)
        };
        header.Controls.Add(section);
        section.Location = new Point(24, 17);
        var userLabel = Theme.Text($"{user.Name}  •  {user.Role}", 10, true);
        userLabel.Dock = DockStyle.Right;
        userLabel.TextAlign = ContentAlignment.MiddleRight;
        header.Controls.Add(userLabel);
        Controls.Add(content);
        Controls.Add(header);
        Controls.Add(sidebar);
        ShowOverview(this, EventArgs.Empty);
    }

    private static string Money(long cents) => "Rs. " + (cents / 100m).ToString("N2");
    private static long Cents(decimal amount) => checked((long)(amount * 100m));

    private static void Nav(FlowLayoutPanel panel, string caption, EventHandler click)
    {
        var b = Theme.Button(caption, click, false);
        b.Width = 187;
        b.BackColor = Theme.Navy;
        b.ForeColor = Color.White;
        b.MouseEnter += (_, _) => b.BackColor = Theme.Blue;
        b.MouseLeave += (_, _) => b.BackColor = Theme.Navy;
        b.TextAlign = ContentAlignment.MiddleLeft;
        panel.Controls.Add(b);
    }

    private FlowLayoutPanel Page(string title)
    {
        section.Text = title;
        content.Controls.Clear();
        var stack = Theme.Stack();
        content.Controls.Add(stack);
        return stack;
    }

    private void ShowOverview(object? s, EventArgs e)
    {
        var stack = Page("Household Dashboard");
        stack.Controls.Add(Theme.Text($"{DateTime.Now:MMMM yyyy}   |   Welcome, {user.Name}", 12));
        var entries = Database.Entries(user, month);
        long income = entries.Where(x => x.Type == "INCOME").Sum(x => x.AmountCents);
        long expense = entries.Where(x => x.Type == "EXPENSE").Sum(x => x.AmountCents);
        var cards = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Width = 1060,
            FlowDirection = FlowDirection.LeftToRight
        };
        AddCard(cards, "MONTHLY INCOME", Money(income));
        AddCard(cards, "MONTHLY EXPENSES", Money(expense));
        AddCard(cards, "NET BALANCE", Money(income - expense));
        AddCard(cards, "SAVINGS RATE", FinanceEngine.SavingsRate(income, expense).ToString("N1") + "%");
        stack.Controls.Add(cards);
        stack.Controls.Add(Theme.Text("Expenses by category", 15, true));
        var categoryPanel = new FlowLayoutPanel
        {
            Width = 1010,
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };
        var groups = entries.Where(x => x.Type == "EXPENSE")
            .GroupBy(x => x.Category).Select(x => new {
                Category = x.Key,
                Value = x.Sum(a => a.AmountCents)
            }).OrderByDescending(x => x.Value).ToList();
        if (groups.Count == 0) categoryPanel.Controls.Add(Theme.Text("No expenses recorded this month."));
        foreach (var g in groups)
        {
            var bar = new ProgressBar
            {
                Width = 560,
                Height = 16,
                Maximum = 100,
                Value = expense == 0 ? 0 : Math.Clamp((int)(g.Value * 100m / expense), 0, 100)
            };
            categoryPanel.Controls.Add(Theme.Text($"{g.Category}   {Money(g.Value)}", 10, true));
            categoryPanel.Controls.Add(bar);
        }
        stack.Controls.Add(categoryPanel);
        stack.Controls.Add(Theme.Text("Income and expense trend (last six months)", 15, true));
        stack.Controls.Add(new MonthlyChart(Database.Entries(user)) { Width = 890, Height = 280 });
        stack.Controls.Add(Theme.Text("Expense category distribution", 15, true));
        stack.Controls.Add(new ExpenseDonutChart(entries) { Width = 620, Height = 260 });
        stack.Controls.Add(Theme.Text("Recent transactions", 15, true));
        stack.Controls.Add(EntryGrid(entries.Take(12).ToList()));
    }

    private static void AddCard(FlowLayoutPanel cards, string title, string value)
    {
        var panel = Theme.Card();
        var label = Theme.Text(title, 10);
        label.ForeColor = Theme.Muted;
        label.Location = new Point(15, 15);
        var val = Theme.Text(value, 17, true);
        val.Location = new Point(15, 52);
        panel.Controls.Add(label);
        panel.Controls.Add(val);
        cards.Controls.Add(panel);
    }

    private static DataGridView EntryGrid(List<FinanceEntry> rows)
    {
        var grid = Theme.Grid();
        grid.Columns.Add("date", "Date");
        grid.Columns.Add("member", "Family member");
        grid.Columns.Add("type", "Type");
        grid.Columns.Add("category", "Category");
        grid.Columns.Add("amount", "Amount (LKR)");
        grid.Columns.Add("description", "Description");
        foreach (var x in rows)
            grid.Rows.Add(x.OccurredAt.ToString("yyyy-MM-dd"), x.MemberName,
                x.Type, x.Category, Money(x.AmountCents), x.Description);
        return grid;
    }

    private void ShowEntries(object? s, EventArgs e)
    {
        var stack = Page("Income & Expenses");
        var actions = new FlowLayoutPanel { Width = 980, Height = 54 };
        actions.Controls.Add(Theme.Button("+ New transaction", NewEntry));
        actions.Controls.Add(Theme.Button("Refresh", ShowEntries, false));
        stack.Controls.Add(actions);
        var filters = new FlowLayoutPanel { Width = 980, Height = 105, WrapContents = true };
        var from = new DateTimePicker { Width = 145, Value = DateTime.Today.AddMonths(-3) };
        var until = new DateTimePicker { Width = 145, Value = DateTime.Today };
        var member = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        member.Items.Add(new MemberOption(null, "All permitted members"));
        foreach (var m in Database.Members(user))
            member.Items.Add(new MemberOption(m.Id, m.Name));
        member.SelectedIndex = 0;
        var type = Combo("All", "INCOME", "EXPENSE"); type.Width = 130;
        var category = Combo("All", "Groceries", "Housing", "Utilities", "Transport",
            "Education", "Healthcare", "Entertainment", "Salary", "Business", "Investment", "Gift", "Other");
        category.Width = 145;
        var search = Theme.Input("Search description / category"); search.Width = 210;
        filters.Controls.AddRange(new Control[] { from, until, member, type, category, search });
        stack.Controls.Add(filters);
        var summary = Theme.Text("", 11, true);
        stack.Controls.Add(summary);
        var grid = EntryGrid(new List<FinanceEntry>());
        stack.Controls.Add(grid);
        void Refresh()
        {
            try
            {
                if (from.Value.Date > until.Value.Date)
                {
                    summary.Text = "Start date must be before end date.";
                    grid.Rows.Clear(); return;
                }
                var selected = (MemberOption)member.SelectedItem!;
                var filtered = ExpenseFilterService.Filter(
                    Database.Entries(user), from.Value.Date, until.Value.Date,
                    selected.Id, category.Text, type.Text, search.Text);
                grid.Rows.Clear();
                foreach (var x in filtered)
                    grid.Rows.Add(x.OccurredAt.ToString("yyyy-MM-dd"), x.MemberName,
                        x.Type, x.Category, Money(x.AmountCents), x.Description);
                long inc = filtered.Where(x => x.Type == "INCOME").Sum(x => x.AmountCents);
                long exp = filtered.Where(x => x.Type == "EXPENSE").Sum(x => x.AmountCents);
                summary.Text = $"{filtered.Count} records  |  Income: {Money(inc)}  |  Expenses: {Money(exp)}";
            }
            catch (Exception ex) { summary.Text = ex.Message; }
        }
        from.ValueChanged += (_, _) => Refresh();
        until.ValueChanged += (_, _) => Refresh();
        member.SelectedIndexChanged += (_, _) => Refresh();
        type.SelectedIndexChanged += (_, _) => Refresh();
        category.SelectedIndexChanged += (_, _) => Refresh();
        search.TextChanged += (_, _) => Refresh();
        Refresh();
    }

    private sealed record MemberOption(int? Id, string Label)
    {
        public override string ToString() => Label;
    }

    private void NewEntry(object? s, EventArgs e)
    {
        using var dialog = MakeDialog("Record income or expense", 570);
        var layout = Theme.Stack(); dialog.Controls.Add(layout);
        var choices = Database.Members(user);
        var member = new ComboBox
        {
            Width = 340,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DataSource = choices,
            DisplayMember = "Name"
        };
        var type = Combo("EXPENSE", "INCOME");
        var category = Combo(ExpenseCategories);
        var amount = AmountInput();
        var description = Theme.Input("Description (optional)");
        var date = new DateTimePicker
        {
            Width = 340,
            Format = DateTimePickerFormat.Short,
            MaxDate = DateTime.Today.AddYears(1)
        };
        type.SelectedIndexChanged += (a, b) =>
        {
            category.Items.Clear();
            category.Items.AddRange(type.Text == "INCOME" ? IncomeCategories : ExpenseCategories);
            category.SelectedIndex = 0;
        };
        layout.Controls.Add(Theme.Text("Family member")); layout.Controls.Add(member);
        layout.Controls.Add(Theme.Text("Type")); layout.Controls.Add(type);
        layout.Controls.Add(Theme.Text("Category")); layout.Controls.Add(category);
        layout.Controls.Add(Theme.Text("Amount (LKR)")); layout.Controls.Add(amount);
        layout.Controls.Add(description);
        layout.Controls.Add(Theme.Text("Date")); layout.Controls.Add(date);
        layout.Controls.Add(Theme.Button("Save transaction", (a, b) =>
        {
            try
            {
                Database.AddEntry(user, ((User)member.SelectedItem!).Id, type.Text,
                    category.Text, Cents(amount.Value), description.Text, date.Value.Date);
                dialog.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }));
        if (dialog.ShowDialog(this) == DialogResult.OK) ShowEntries(this, EventArgs.Empty);
    }

    private void ShowMembers(object? s, EventArgs e)
    {
        var stack = Page("Family Members");
        stack.Controls.Add(Theme.Button("+ Add family member", NewMember));
        var grid = Theme.Grid();
        grid.Columns.Add("name", "Name"); grid.Columns.Add("email", "Email");
        grid.Columns.Add("role", "Role"); grid.Columns.Add("relationship", "Relationship");
        foreach (var m in Database.Members(user))
            grid.Rows.Add(m.Name, m.Email, m.Role, m.Relationship);
        stack.Controls.Add(grid);
    }

    private void NewMember(object? s, EventArgs e)
    {
        using var dialog = MakeDialog("Add family account", 535);
        var layout = Theme.Stack(); dialog.Controls.Add(layout);
        var name = Theme.Input("Full name");
        var email = Theme.Input("Email");
        var relationship = Combo("Spouse", "Child", "Parent", "Sibling", "Other");
        var password = Theme.Input("Temporary password (minimum 12 characters)", true);
        layout.Controls.Add(name); layout.Controls.Add(email);
        layout.Controls.Add(Theme.Text("Relationship")); layout.Controls.Add(relationship);
        layout.Controls.Add(password);
        layout.Controls.Add(Theme.Button("Create member", (a, b) =>
        {
            try
            {
                if (name.Text.Trim().Length < 2 || !email.Text.Contains('@') || password.Text.Length < 12)
                    throw new ArgumentException("Enter a name, valid email, and 12+ character password.");
                Database.CreateMember(user, name.Text, email.Text, password.Text, relationship.Text);
                dialog.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }));
        if (dialog.ShowDialog(this) == DialogResult.OK) ShowMembers(this, EventArgs.Empty);
    }

    private void ShowBudgets(object? s, EventArgs e)
    {
        var stack = Page("Monthly Budgets");
        stack.Controls.Add(Theme.Text($"Household expense limits for {month}", 12));
        stack.Controls.Add(Theme.Button("Set category budget", NewBudget));
        var grid = Theme.Grid();
        grid.Columns.Add("category", "Category");
        grid.Columns.Add("limit", "Monthly limit");
        grid.Columns.Add("spent", "Spent");
        grid.Columns.Add("usage", "Utilization");
        foreach (var b in Database.Budgets(user, month))
            grid.Rows.Add(b.Category, Money(b.LimitCents), Money(b.SpentCents),
                FinanceEngine.BudgetUsage(b.SpentCents, b.LimitCents).ToString("N1") + "%");
        stack.Controls.Add(grid);
    }

    private void NewBudget(object? s, EventArgs e)
    {
        using var dialog = MakeDialog("Monthly category budget", 380);
        var layout = Theme.Stack(); dialog.Controls.Add(layout);
        var category = Combo(ExpenseCategories); var limit = AmountInput();
        layout.Controls.Add(Theme.Text("Category")); layout.Controls.Add(category);
        layout.Controls.Add(Theme.Text("Budget amount (LKR)")); layout.Controls.Add(limit);
        layout.Controls.Add(Theme.Button("Save budget", (a, b) =>
        {
            try
            {
                Database.SetBudget(user, month, category.Text, Cents(limit.Value));
                dialog.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }));
        if (dialog.ShowDialog(this) == DialogResult.OK) ShowBudgets(this, EventArgs.Empty);
    }

    private void ShowReports(object? s, EventArgs e)
    {
        var stack = Page("Financial Reports");
        stack.Controls.Add(Theme.Text("Monthly income, expenses and balance", 12));
        var data = Database.Entries(user);
        var grid = Theme.Grid();
        grid.Columns.Add("month", "Month"); grid.Columns.Add("income", "Income");
        grid.Columns.Add("expense", "Expenses"); grid.Columns.Add("balance", "Balance");
        foreach (var group in data.GroupBy(x => x.OccurredAt.ToString("yyyy-MM")).OrderByDescending(x => x.Key))
        {
            long inc = group.Where(x => x.Type == "INCOME").Sum(x => x.AmountCents);
            long exp = group.Where(x => x.Type == "EXPENSE").Sum(x => x.AmountCents);
            grid.Rows.Add(group.Key, Money(inc), Money(exp), Money(inc - exp));
        }
        stack.Controls.Add(grid);
    }

    private static ComboBox Combo(params string[] options)
    {
        var cb = new ComboBox
        {
            Width = 340,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 11),
            Margin = new Padding(2, 4, 2, 10)
        };
        cb.Items.AddRange(options);
        if (options.Length > 0) cb.SelectedIndex = 0;
        return cb;
    }

    private static NumericUpDown AmountInput() => new()
    {
        Width = 340,
        DecimalPlaces = 2,
        Minimum = 0.01m,
        Maximum = 1000000000m,
        Increment = 100m,
        ThousandsSeparator = true,
        Font = new Font("Segoe UI", 11)
    };

    private static Form MakeDialog(string title, int height) => new()
    {
        Text = title,
        Size = new Size(480, height),
        StartPosition = FormStartPosition.CenterParent,
        FormBorderStyle = FormBorderStyle.FixedDialog,
        MaximizeBox = false,
        MinimizeBox = false,
        BackColor = Theme.Bg
    };
}

