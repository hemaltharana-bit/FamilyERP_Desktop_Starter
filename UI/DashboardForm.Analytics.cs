using FamilyERP.Desktop.Data;
using FamilyERP.Desktop.Models;
using FamilyERP.Desktop.Services;
using System.Drawing;

namespace FamilyERP.Desktop.UI;

public sealed partial class DashboardForm
{
    private void ShowAnalytics(object? sender, EventArgs e)
    {
        var stack = Page("Financial Analytics");
        stack.Controls.Add(Theme.Text("Income, spending patterns and permitted member transactions", 12));
        // Authorization is enforced in Database.Entries and Database.Members.
        var allEntries = Database.Entries(user);
        var permittedMembers = Database.Members(user);
        var filters = new FilterPanelControl(permittedMembers, allEntries.Select(x => x.Category));
        stack.Controls.Add(filters);
        var summary = new FlowLayoutPanel { Width = 1030, Height = 145, WrapContents = true };
        stack.Controls.Add(summary);
        var count = Theme.Text("", 10, true);
        stack.Controls.Add(count);
        var chartHost = new FlowLayoutPanel
        {
            Width = 1050,
            Height = 322,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = true
        };
        stack.Controls.Add(Theme.Text("Financial trend and expense distribution", 14, true));
        stack.Controls.Add(chartHost);
        stack.Controls.Add(Theme.Text("Filtered transactions", 14, true));
        var grid = EntryGrid(new List<FinanceEntry>());
        grid.Width = 1030;
        grid.Height = 310;
        stack.Controls.Add(grid);
        void Refresh()
        {
            var filtered = filters.Apply(allEntries);
            long income = filtered.Where(x => x.Type == "INCOME").Sum(x => x.AmountCents);
            long expense = filtered.Where(x => x.Type == "EXPENSE").Sum(x => x.AmountCents);
            summary.Controls.Clear();
            AddCard(summary, "INCOME", Money(income));
            AddCard(summary, "EXPENSES", Money(expense));
            AddCard(summary, "NET CASH FLOW", Money(income - expense));
            count.Text = $"{filtered.Count} matching transactions";
            chartHost.Controls.Clear();
            chartHost.Controls.Add(new MonthlyChart(filtered) { Width = 540, Height = 290 });
            chartHost.Controls.Add(new ExpenseDonutChart(filtered) { Width = 450, Height = 290 });
            grid.Rows.Clear();
            foreach (var x in filtered)
                grid.Rows.Add(x.OccurredAt.ToString("yyyy-MM-dd"), x.MemberName,
                    x.Type, x.Category, Money(x.AmountCents), x.Description);
        }
        filters.FiltersChanged += (_, _) => Refresh();
        Refresh();
        stack.Controls.Add(Theme.Text(
            "Charts and results are based on local records, not bank-verified balances.", 10));
    }
}
