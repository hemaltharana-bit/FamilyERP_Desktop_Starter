using FamilyERP.Desktop.Models;
using System.Drawing.Drawing2D;

namespace FamilyERP.Desktop.UI;

public sealed class MonthlyChart : Control
{
	private readonly List<FinanceEntry> data;
	public MonthlyChart(List<FinanceEntry> entries)
	{
		data = entries;
		DoubleBuffered = true;
		BackColor = Color.White;
		Margin = new Padding(4, 8, 4, 12);
	}
	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		var g = e.Graphics;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		var months = Enumerable.Range(0, 6)
			.Select(i => DateTime.Today.AddMonths(i - 5).ToString("yyyy-MM"))
			.ToList();
		var points = months.Select(m => new {
			Month = m,
			Income = data.Where(x => x.OccurredAt.ToString("yyyy-MM") == m && x.Type == "INCOME").Sum(x => x.AmountCents),
			Expense = data.Where(x => x.OccurredAt.ToString("yyyy-MM") == m && x.Type == "EXPENSE").Sum(x => x.AmountCents)
		}).ToList();
		long max = Math.Max(1, points.SelectMany(x => new[] { x.Income, x.Expense }).Max());
		int chartTop = 35, chartBottom = Height - 42, chartHeight = Math.Max(1, chartBottom - chartTop);
		int left = 28, usable = Math.Max(1, Width - 65), groupWidth = usable / 6;
		using var gridPen = new Pen(Color.FromArgb(225, 233, 243));
		using var incomeBrush = new SolidBrush(Theme.Blue);
		using var expenseBrush = new SolidBrush(Color.FromArgb(239, 155, 72));
		using var labelBrush = new SolidBrush(Theme.Muted);
		using var legendFont = new Font("Segoe UI", 9);
		for (int j = 0; j <= 4; j++)
		{
			int y = chartTop + j * chartHeight / 4;
			g.DrawLine(gridPen, left, y, left + usable, y);
		}
		for (int i = 0; i < points.Count; i++)
		{
			int center = left + groupWidth * i + groupWidth / 2;
			int h1 = (int)(points[i].Income / (double)max * chartHeight);
			int h2 = (int)(points[i].Expense / (double)max * chartHeight);
			g.FillRectangle(incomeBrush, center - 17, chartBottom - h1, 13, h1);
			g.FillRectangle(expenseBrush, center + 2, chartBottom - h2, 13, h2);
			g.DrawString(DateTime.Parse(points[i].Month + "-01").ToString("MMM"), legendFont,
				labelBrush, center - 15, chartBottom + 7);
		}
		g.FillRectangle(incomeBrush, left + 5, 9, 12, 12);
		g.DrawString("Income", legendFont, labelBrush, left + 21, 6);
		g.FillRectangle(expenseBrush, left + 105, 9, 12, 12);
		g.DrawString("Expenses", legendFont, labelBrush, left + 121, 6);
	}
}
