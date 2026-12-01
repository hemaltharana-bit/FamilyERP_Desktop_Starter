using FamilyERP.Desktop.Models;
using System.Drawing;

namespace FamilyERP.Desktop.UI;

/// <summary>Goal summary with contribution and details actions managed by the parent page.</summary>
public sealed class GoalCardControl : UserControl
{
    public FinancialGoal Goal { get; }
    public event EventHandler? AddSavingsRequested;
    public event EventHandler? DetailsRequested;

    public GoalCardControl(FinancialGoal goal)
    {
        Goal = goal;
        Width = 310;
        Height = 228;
        BackColor = Color.White;
        Margin = new Padding(8);
        var progress = goal.TargetCents > 0
            ? Math.Clamp((int)(goal.SavedCents * 100m / goal.TargetCents), 0, 100) : 0;
        Controls.Add(new Label
        {
            Text = goal.Title,
            Location = new Point(14, 14),
            Width = 275,
            Height = 27,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Theme.Navy,
            AutoEllipsis = true
        });
        Controls.Add(new Label
        {
            Text = $"{goal.Category}   |   {goal.Visibility}   |   {goal.Status}",
            Location = new Point(14, 46),
            Width = 280,
            Height = 21,
            Font = new Font("Segoe UI", 9),
            ForeColor = Theme.Muted
        });
        Controls.Add(new Label
        {
            Text = $"Allocated: {Money(goal.SavedCents)}",
            Location = new Point(14, 78),
            Width = 285,
            Height = 23,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        });
        Controls.Add(new Label
        {
            Text = $"Target: {Money(goal.TargetCents)}",
            Location = new Point(14, 106),
            Width = 285,
            Height = 20,
            Font = new Font("Segoe UI", 9)
        });
        Controls.Add(new ProgressBar
        {
            Location = new Point(14, 136),
            Width = 278,
            Height = 12,
            Maximum = 100,
            Value = progress
        });
        Controls.Add(new Label
        {
            Text = $"{progress}%  |  Due {goal.TargetDate:dd MMM yyyy}",
            Location = new Point(14, 153),
            Width = 285,
            Height = 18,
            Font = new Font("Segoe UI", 9),
            ForeColor = Theme.Muted
        });
        var add = Theme.Button("+ Add Savings", (_, _) => AddSavingsRequested?.Invoke(this, EventArgs.Empty));
        add.Location = new Point(12, 183);
        add.Width = 145;
        add.Height = 34;
        add.Enabled = goal.Status == "ACTIVE";
        Controls.Add(add);
        var details = Theme.Button("Details", (_, _) => DetailsRequested?.Invoke(this, EventArgs.Empty), false);
        details.Location = new Point(166, 183);
        details.Width = 125;
        details.Height = 34;
        Controls.Add(details);
    }

    private static string Money(long cents) => "Rs. " + (cents / 100m).ToString("N2");
}
