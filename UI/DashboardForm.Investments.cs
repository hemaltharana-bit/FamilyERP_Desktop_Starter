using FamilyERP.Desktop.Data;

namespace FamilyERP.Desktop.UI;

public sealed partial class DashboardForm
{
    private void ShowInvestments(object? s, EventArgs e)
    {
        var stack = Page("Investment Planner");
        stack.Controls.Add(Theme.Text("Financial readiness and education — not investment advice", 12, true));
        stack.Controls.Add(Theme.Text("Uses your permitted financial records; scenarios are illustrative only."));
        var entries = Database.Entries(user, month);
        decimal income = entries.Where(x => x.Type == "INCOME").Sum(x => x.AmountCents) / 100m;
        decimal expense = entries.Where(x => x.Type == "EXPENSE").Sum(x => x.AmountCents) / 100m;
        var stats = new FlowLayoutPanel { AutoSize = true, Width = 900 };
        AddCard(stats, "RECORDED INCOME", Money((long)(income * 100)));
        AddCard(stats, "RECORDED EXPENSES", Money((long)(expense * 100)));
        stack.Controls.Add(stats);
        stack.Controls.Add(Theme.Text("Planning assumptions (adjust before calculating)", 14, true));
        var debt = AmountInput(); debt.Minimum = 0; debt.Value = 0;
        var reserve = AmountInput(); reserve.Minimum = 0; reserve.Value = 0;
        var months = new NumericUpDown { Width = 340, Minimum = 1, Maximum = 24, Value = 3 };
        var allocation = new NumericUpDown { Width = 340, Minimum = 0, Maximum = 100, Value = 25 };
        stack.Controls.Add(Theme.Text("Additional monthly debt obligations (LKR)")); stack.Controls.Add(debt);
        stack.Controls.Add(Theme.Text("Existing accessible emergency savings (LKR)")); stack.Controls.Add(reserve);
        stack.Controls.Add(Theme.Text("Emergency reserve months")); stack.Controls.Add(months);
        stack.Controls.Add(Theme.Text("Illustrative surplus allocation (%)")); stack.Controls.Add(allocation);
        var result = Theme.Text("", 12, true); stack.Controls.Add(result);
        stack.Controls.Add(Theme.Button("Calculate scenario", (_, _) => {
            decimal surplus = income - expense - debt.Value;
            decimal emergencyTarget = (expense + debt.Value) * months.Value;
            decimal gap = Math.Max(0, emergencyTarget - reserve.Value);
            decimal investmentScenario = Math.Max(0, surplus) * allocation.Value / 100m;
            result.Text = $"Monthly surplus: Rs. {surplus:N2}    |    Emergency reserve gap: Rs. {gap:N2}\n" +
                $"Illustrative allocation: Rs. {investmentScenario:N2} per month";
        }));
        stack.Controls.Add(Theme.Text("Explore: Fixed deposits • Treasury securities • Unit trusts • Equities", 11, true));
        stack.Controls.Add(Theme.Text("Review fees, liquidity and risks. No investments are bought or recommended automatically."));
    }
}
