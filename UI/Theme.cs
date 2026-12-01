using System.Drawing;

namespace FamilyERP.Desktop.UI;

internal static class Theme
{
    public static readonly Color Navy = Color.FromArgb(15, 30, 54);
    public static readonly Color Blue = Color.FromArgb(37, 99, 235);
    public static readonly Color Bg = Color.FromArgb(242, 246, 251);
    public static readonly Color White = Color.White;
    public static readonly Color Muted = Color.FromArgb(100, 116, 139);

    public static Label Text(string s, int size = 11, bool bold = false) => new()
    {
        Text = s, AutoSize = true,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
        ForeColor = Navy,
        Margin = new Padding(2, 4, 2, 4)
    };

    public static Button Button(string title, EventHandler action, bool primary = true)
    {
        var b = new Button
        {
            Text = title, Width = 175, Height = 40,
            BackColor = primary ? Blue : Color.FromArgb(226, 233, 243),
            ForeColor = primary ? White : Navy,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(5),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        b.FlatAppearance.BorderSize = 0;
        b.Click += action;
        return b;
    }

    public static TextBox Input(string placeholder, bool password = false) => new()
    {
        PlaceholderText = placeholder, Width = 300,
        UseSystemPasswordChar = password,
        Font = new Font("Segoe UI", 12), Margin = new Padding(3, 7, 3, 12)
    };

    public static FlowLayoutPanel Stack() => new()
    {
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        AutoScroll = true,
        Padding = new Padding(22)
    };

    public static Panel Card(int width = 240, int height = 128) => new()
    {
        Width = width, Height = height,
        BackColor = White,
        Padding = new Padding(17),
        Margin = new Padding(0, 0, 14, 14)
    };

    public static DataGridView Grid()
    {
        return new DataGridView
        {
            ReadOnly = true, AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false, RowHeadersVisible = false,
            BackgroundColor = White, BorderStyle = BorderStyle.None,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Width = 940, Height = 400,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
    }
}
