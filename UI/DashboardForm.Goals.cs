using FamilyERP.Desktop.Data;
using FamilyERP.Desktop.Models;
using System.Globalization;

namespace FamilyERP.Desktop.UI;

public sealed partial class DashboardForm
{
    private void ShowGoals(object? s, EventArgs e)
    {
        var stack = Page("Goals & Dreams");
        stack.Controls.Add(Theme.Text("Personal dreams and shared family goals", 12));
        var actions = new FlowLayoutPanel { Width = 900, Height = 55 };
        actions.Controls.Add(Theme.Button("+ Create goal", NewGoal));
        actions.Controls.Add(Theme.Button("Refresh", ShowGoals, false));
        stack.Controls.Add(actions);
        var goals = Database.Goals(user);
        long saved = goals.Sum(g => g.SavedCents);
        long target = goals.Sum(g => g.TargetCents);
        var summary = new FlowLayoutPanel { AutoSize = true, Width = 1040, WrapContents = true };
        AddCard(summary, "VISIBLE GOALS", goals.Count.ToString());
        AddCard(summary, "GOAL CONTRIBUTIONS", Money(saved));
        AddCard(summary, "TARGET VALUE", Money(target));
        stack.Controls.Add(summary);
        stack.Controls.Add(Theme.Text("Contributions are recorded as goal allocations, not verified bank deposits.", 10));
        var grid = Theme.Grid();
        grid.Height = 330;
        grid.Columns.Add("goal", "Dream / Goal");
        grid.Columns.Add("owner", "Owner");
        grid.Columns.Add("scope", "Visibility");
        grid.Columns.Add("target", "Target LKR");
        grid.Columns.Add("saved", "Allocated LKR");
        grid.Columns.Add("progress", "Progress");
        grid.Columns.Add("date", "Target date");
        foreach (var goal in goals)
        {
            int index = grid.Rows.Add(goal.Title, goal.OwnerName, goal.Visibility,
                Money(goal.TargetCents), Money(goal.SavedCents),
                Math.Min(100, goal.SavedCents * 100m / goal.TargetCents).ToString("N1") + "%",
                goal.TargetDate.ToString("yyyy-MM-dd"));
            grid.Rows[index].Tag = goal;
        }
        stack.Controls.Add(grid);
        stack.Controls.Add(Theme.Text("Select a goal and record a contribution:", 11, true));
        stack.Controls.Add(Theme.Button("+ Add contribution", (_, _) => {
            if (grid.CurrentRow?.Tag is not FinancialGoal chosen)
            {
                MessageBox.Show("Select a goal first."); return;
            }
            NewGoalContribution(chosen);
        }));
    }

    private void NewGoal(object? sender, EventArgs e)
    {
        using var dialog = MakeDialog("Create financial goal", 570);
        var form = Theme.Stack(); dialog.Controls.Add(form);
        var name = Theme.Input("e.g. Buy a car, university degree, family trip");
        var category = Combo("Housing", "Education", "Vehicle", "Travel", "Business", "Retirement", "Emergency Fund", "Other");
        var scope = Combo("PERSONAL", "FAMILY");
        var amount = AmountInput();
        var deadline = new DateTimePicker
        {
            Width = 340,
            Format = DateTimePickerFormat.Short,
            MinDate = DateTime.Today,
            Value = DateTime.Today.AddYears(1)
        };
        form.Controls.Add(Theme.Text("Goal title")); form.Controls.Add(name);
        form.Controls.Add(Theme.Text("Category")); form.Controls.Add(category);
        form.Controls.Add(Theme.Text("Personal or shared family goal")); form.Controls.Add(scope);
        form.Controls.Add(Theme.Text("Target amount (LKR)")); form.Controls.Add(amount);
        form.Controls.Add(Theme.Text("Target date")); form.Controls.Add(deadline);
        form.Controls.Add(Theme.Button("Save goal", (_, _) => {
            try
            {
                Database.CreateGoal(user, name.Text, category.Text, scope.Text,
                    Cents(amount.Value), deadline.Value.Date);
                dialog.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }));
        if (dialog.ShowDialog(this) == DialogResult.OK) ShowGoals(this, EventArgs.Empty);
    }

    private void NewGoalContribution(FinancialGoal goal)
    {
        using var dialog = MakeDialog("Allocate funds to goal", 330);
        var form = Theme.Stack(); dialog.Controls.Add(form);
        form.Controls.Add(Theme.Text(goal.Title, 14, true));
        form.Controls.Add(Theme.Text("Enter an amount already set aside for this goal. This does not transfer money."));
        var amount = AmountInput(); form.Controls.Add(amount);
        form.Controls.Add(Theme.Button("Record allocation", (_, _) => {
            try
            {
                Database.AddGoalContribution(user, goal.Id, Cents(amount.Value));
                dialog.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }));
        if (dialog.ShowDialog(this) == DialogResult.OK) ShowGoals(this, EventArgs.Empty);
    }
}
