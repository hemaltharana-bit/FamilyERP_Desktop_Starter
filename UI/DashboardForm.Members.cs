using FamilyERP.Desktop.Data;
using FamilyERP.Desktop.Models;
using System.Drawing;

namespace FamilyERP.Desktop.UI;

public sealed partial class DashboardForm
{
    // This method intentionally has a different name from the existing ShowMembers().
    private void ShowMemberInsights(object? sender, EventArgs e)
    {
        var stack = Page("Family Member Insights");
        stack.Controls.Add(Theme.Text("Household and member-specific financial summaries", 12));
        var members = Database.Members(user); // permission-filtered by Database
        var entries = Database.Entries(user, month);
        var picker = new ComboBox
        {
            Width = 320,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 11)
        };
        if (user.Role == "ADMIN") picker.Items.Add("All permitted members");
        foreach (var item in members) picker.Items.Add(new MemberChoice(item));
        if (picker.Items.Count > 0) picker.SelectedIndex = 0;
        stack.Controls.Add(Theme.Text("Select family member", 10, true));
        stack.Controls.Add(picker);
        var summary = new FlowLayoutPanel { Width = 1030, Height = 150, WrapContents = true };
        stack.Controls.Add(summary);
        var grid = EntryGrid(new List<FinanceEntry>());
        grid.Width = 1040;
        stack.Controls.Add(grid);
        void Refresh()
        {
            var selected = picker.SelectedItem as MemberChoice;
            var visible = selected == null ? entries : entries.Where(x => x.UserId == selected.Member.Id).ToList();
            long income = visible.Where(x => x.Type == "INCOME").Sum(x => x.AmountCents);
            long expense = visible.Where(x => x.Type == "EXPENSE").Sum(x => x.AmountCents);
            summary.Controls.Clear();
            AddCard(summary, "MONTHLY INCOME", Money(income));
            AddCard(summary, "MONTHLY EXPENSE", Money(expense));
            AddCard(summary, "MONTHLY BALANCE", Money(income - expense));
            grid.Rows.Clear();
            foreach (var x in visible.OrderByDescending(x => x.OccurredAt))
                grid.Rows.Add(x.OccurredAt.ToString("yyyy-MM-dd"), x.MemberName, x.Type,
                    x.Category, Money(x.AmountCents), x.Description);
        }
        picker.SelectedIndexChanged += (_, _) => Refresh();
        Refresh();
        if (user.Role == "ADMIN")
            stack.Controls.Add(Theme.Button("Manage Accounts", ShowMembers, false));
    }

    private sealed record MemberChoice(User Member)
    {
        public override string ToString() => $"{Member.Name} ({Member.Relationship})";
    }
}
