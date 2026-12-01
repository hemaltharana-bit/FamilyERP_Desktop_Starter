using FamilyERP.Desktop.Models;
using System.Drawing;

namespace FamilyERP.Desktop.UI;

/// <summary>Reusable WinForms transaction filters. Pass only records the current user may access.</summary>
public sealed class FilterPanelControl : UserControl
{
    private sealed record Option(int? Id, string Label)
    {
        public override string ToString() => Label;
    }

    private readonly DateTimePicker from = new() { Width = 135, Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker to = new() { Width = 135, Format = DateTimePickerFormat.Short };
    private readonly ComboBox member = new() { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox category = new() { Width = 165, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox type = new() { Width = 115, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox search = new() { Width = 170, PlaceholderText = "Search transactions" };
    public event EventHandler? FiltersChanged;

    public FilterPanelControl(IEnumerable<User> visibleMembers, IEnumerable<string> categories)
    {
        Width = 1050;
        Height = 122;
        BackColor = Color.White;
        Padding = new Padding(8);
        from.Value = DateTime.Today.AddMonths(-5);
        to.Value = DateTime.Today;
        member.Items.Add(new Option(null, "All permitted members"));
        foreach (var person in visibleMembers)
            member.Items.Add(new Option(person.Id, person.Name));
        member.SelectedIndex = 0;
        category.Items.Add("All");
        foreach (string value in categories.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x))
            category.Items.Add(value);
        category.SelectedIndex = 0;
        type.Items.AddRange(new object[] { "All", "INCOME", "EXPENSE" });
        type.SelectedIndex = 0;
        var row = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true,
            BackColor = Color.White
        };
        row.Controls.Add(Field("From", from, 145));
        row.Controls.Add(Field("To", to, 145));
        row.Controls.Add(Field("Member", member, 170));
        row.Controls.Add(Field("Category", category, 175));
        row.Controls.Add(Field("Type", type, 125));
        row.Controls.Add(Field("Search", search, 185));
        var reset = Theme.Button("Reset", (_, _) => Reset(), false);
        reset.Width = 80;
        row.Controls.Add(reset);
        Controls.Add(row);
        from.ValueChanged += Notify;
        to.ValueChanged += Notify;
        member.SelectedIndexChanged += Notify;
        category.SelectedIndexChanged += Notify;
        type.SelectedIndexChanged += Notify;
        search.TextChanged += Notify;
    }

    private static Panel Field(string caption, Control input, int width)
    {
        var panel = new Panel { Width = width, Height = 70, Margin = new Padding(3) };
        panel.Controls.Add(new Label
        {
            Text = caption,
            Location = new Point(2, 1),
            Width = width - 4,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Theme.Muted
        });
        input.Location = new Point(2, 27);
        input.Width = width - 8;
        panel.Controls.Add(input);
        return panel;
    }

    private void Notify(object? sender, EventArgs e) => FiltersChanged?.Invoke(this, EventArgs.Empty);

    public void Reset()
    {
        from.Value = DateTime.Today.AddMonths(-5);
        to.Value = DateTime.Today;
        member.SelectedIndex = 0;
        category.SelectedIndex = 0;
        type.SelectedIndex = 0;
        search.Clear();
        FiltersChanged?.Invoke(this, EventArgs.Empty);
    }

    public List<FinanceEntry> Apply(IEnumerable<FinanceEntry> authorizedEntries)
    {
        if (from.Value.Date > to.Value.Date) return new List<FinanceEntry>();
        int? memberId = (member.SelectedItem as Option)?.Id;
        return authorizedEntries.Where(x =>
            x.OccurredAt.Date >= from.Value.Date && x.OccurredAt.Date <= to.Value.Date &&
            (!memberId.HasValue || x.UserId == memberId.Value) &&
            (category.Text == "All" || x.Category == category.Text) &&
            (type.Text == "All" || x.Type == type.Text) &&
            (string.IsNullOrWhiteSpace(search.Text) ||
             x.Category.Contains(search.Text, StringComparison.OrdinalIgnoreCase) ||
             x.Description.Contains(search.Text, StringComparison.OrdinalIgnoreCase) ||
             x.MemberName.Contains(search.Text, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.Id).ToList();
    }
}
