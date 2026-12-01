using FamilyERP.Desktop.Data;
using FamilyERP.Desktop.UI;

namespace FamilyERP.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Database.Initialize();
            Application.Run(new LoginForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unable to start FamilyERP:\n" + ex.Message,
                "Startup error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
