using FamilyERP.Desktop.Models;
using System.Drawing.Drawing2D;

namespace FamilyERP.Desktop.UI;

public sealed class ExpenseDonutChart : Control
{
    private readonly List<FinanceEntry> data;
    private static readonly Color[] Colors = {
        Color.FromArgb(67, 140, 241), Color.FromArgb(76, 187, 121),
        Color.FromArgb(244, 151, 83), Color.FromArgb(247, 208, 83),
        Color.FromArgb(159, 124, 230), Color.FromArgb(234, 116, 170) };

    public ExpenseDonutChart(IEnumerable<FinanceEntry> entries)
    {
        data = entries.Where(x => x.Type == "EXPENSE").ToList();
        DoubleBuffered = true;
        BackColor = Color.White;
        Margin = new Padding(3, 8, 3, 12);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var groups = data.GroupBy(x => x.Category)
            .Select(x => new { Name = x.Key, Value = x.Sum(y => y.AmountCents) })
            .OrderByDescending(x => x.Value).ToList();
        long total = groups.Sum(x => x.Value);
        if (total <= 0) { e.Graphics.DrawString("No expense data yet", Font, Brushes.Gray, 20, 25); return; }
        int diameter = Math.Min(Height - 20, 220);
        var rect = new Rectangle(20, 10, diameter, diameter);
        float start = -90;
        using var whiteBrush = new SolidBrush(Color.White);
        using var legendFont = new Font("Segoe UI", 10);
        for (int i = 0; i < groups.Count; i++)
        {
            float sweep = (float)(groups[i].Value * 360.0 / total);
            using var brush = new SolidBrush(Colors[i % Colors.Length]);
            e.Graphics.FillPie(brush, rect, start, sweep);
            int y = 25 + i * 29;
            e.Graphics.FillRectangle(brush, diameter + 50, y, 13, 13);
            e.Graphics.DrawString($"{groups[i].Name} ({groups[i].Value * 100m / total:N0}%)",
                legendFont, Brushes.DimGray, diameter + 70, y - 3);
            start += sweep;
        }
        e.Graphics.FillEllipse(whiteBrush, 20 + diameter * 0.31f, 10 + diameter * 0.31f,
            diameter * 0.38f, diameter * 0.38f);
    }
}
