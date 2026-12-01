using System.Drawing;

namespace FamilyERP.Desktop.UI;

/// <summary>Educational investment option card; never implies a personal recommendation.</summary>
public sealed class InvestmentCardControl : UserControl
{
    public string OptionName { get; }
    public string RiskLevel { get; }
    public string Horizon { get; }
    public string Detail { get; }
    public event EventHandler? ExploreRequested;

    public InvestmentCardControl(string name, string risk, string horizon, string detail)
    {
        OptionName = name;
        RiskLevel = risk;
        Horizon = horizon;
        Detail = detail;
        Width = 310;
        Height = 194;
        Margin = new Padding(8);
        BackColor = Color.White;
        Controls.Add(new Label
        {
            Text = name,
            Location = new Point(14, 14),
            Width = 280,
            Height = 28,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Theme.Navy
        });
        Controls.Add(new Label
        {
            Text = $"Risk: {risk}   |   Horizon: {horizon}",
            Location = new Point(14, 48),
            Width = 280,
            Height = 22,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Theme.Blue
        });
        Controls.Add(new Label
        {
            Text = detail,
            Location = new Point(14, 79),
            Width = 280,
            Height = 62,
            Font = new Font("Segoe UI", 9),
            ForeColor = Theme.Muted
        });
        var button = Theme.Button("Explore Option", (_, _) => ExploreRequested?.Invoke(this, EventArgs.Empty), false);
        button.Location = new Point(12, 147);
        button.Size = new Size(278, 36);
        Controls.Add(button);
    }
}
