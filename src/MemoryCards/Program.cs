using System;
using System.Windows.Forms;
using MemoryCards.Data;
using MemoryCards.Forms;

namespace MemoryCards
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Database.EnsureDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not reach the SQL Server database." + Environment.NewLine + Environment.NewLine +
                    "Check the connection string in App.config (LocalDB is used by default)." +
                    Environment.NewLine + Environment.NewLine + "Details: " + ex.Message,
                    "Memory Cards",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
