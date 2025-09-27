using System.Windows;
using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Services;

namespace SalanAutomobila.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService;

        public LoginWindow()
        {
            InitializeComponent();

            var options = DatabaseService.GetDbContextOptions();

            var context = new AutomobileDbContext(options);
            _authService = new AuthService(context);

            // Initialize database
            try
            {
                context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri inicijalizaciji baze podataka: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnPrijaviSe_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                btnPrijaviSe.IsEnabled = false;
                txtStatus.Text = "Prijavljivanje...";

                string korisnickoIme = txtKorisnickoIme.Text.Trim();
                string lozinka = txtLozinka.Password;

                if (string.IsNullOrEmpty(korisnickoIme) || string.IsNullOrEmpty(lozinka))
                {
                    txtStatus.Text = "Molimo unesite korisničko ime i lozinku.";
                    txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                    return;
                }

                bool uspeh = await _authService.LoginAsync(korisnickoIme, lozinka);

                if (uspeh)
                {
                    txtStatus.Text = "Uspešno ste se prijavili!";
                    txtStatus.Foreground = System.Windows.Media.Brushes.Green;

                    // Open main window
                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    txtStatus.Text = "Neispravno korisničko ime ili lozinka.";
                    txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                    txtLozinka.Clear();
                }
            }
            catch (Exception ex)
            {
                txtStatus.Text = "Greška pri prijavljivanju.";
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                MessageBox.Show($"Detalji greške: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnPrijaviSe.IsEnabled = true;
            }
        }

        private void TxtLozinka_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                BtnPrijaviSe_Click(sender, e);
            }
        }
    }
}
