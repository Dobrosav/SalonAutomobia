using System.Configuration;
using System.Data;
using System.Windows;
using SalanAutomobila.Views;

namespace SalanAutomobila
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Start with login window instead of MainWindow
            var loginWindow = new LoginWindow();
            loginWindow.Show();

            // Hide the default main window if it was created
            if (MainWindow != null)
            {
                MainWindow.Hide();
            }
        }
    }

}
