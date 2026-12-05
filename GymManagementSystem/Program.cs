using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using GymManagementSystem.Services;

namespace GymManagementSystem
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // Consistent number/date formatting regardless of the Windows regional settings.
            var culture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Navigator.Start();
            Application.Run(Navigator.Context);
        }
    }
}
