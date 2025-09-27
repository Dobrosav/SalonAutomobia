using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;
using SalanAutomobila.Services;

namespace SalanAutomobila.Views
{
    public partial class ProdajaDialog : Window
    {
        private readonly AutomobileDbContext _context;
        private readonly ProdajaService _prodajaService;
        private readonly Automobil _automobil;

        public ProdajaDialog(Automobil automobil)
        {
            InitializeComponent();

            var options = DatabaseService.GetDbContextOptions();

            _context = new AutomobileDbContext(options);
            _prodajaService = new ProdajaService(_context);
            _automobil = automobil;

            InitializeForm();
        }

        private void InitializeForm()
        {
            // Display car information
            txtAutoInfo.Text = $"{_automobil.Marka?.Naziv} {_automobil.Model?.Naziv} - {_automobil.Godiste}";
            txtCenaNabavke.Text = $"Cena nabavke: {_automobil.PoslovneInformacije?.CenaNabavke:C}";

            // Set default date
            dpDatumProdaje.SelectedDate = DateTime.Now;

            // Add event handlers for calculation
            txtCenaProdaje.TextChanged += (s, e) => CalculateCommission();
        }

        private void CalculateCommission()
        {
            if (decimal.TryParse(txtCenaProdaje.Text, out decimal cenaProdaje) && 
                _automobil.PoslovneInformacije?.CenaNabavke > 0)
            {
                decimal razlika = cenaProdaje - _automobil.PoslovneInformacije.CenaNabavke;
                decimal provizija = Math.Max(razlika * 0.25m, 150);

                txtProvizija.Text = $"Razlika: {razlika:C}\nProvizija (25%, min 150€): {provizija:C}";
            }
            else
            {
                txtProvizija.Text = "Unesite validnu cenu prodaje za kalkulaciju.";
            }
        }

        private async void BtnProdaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                btnProdaj.IsEnabled = false;

                // Create customer object
                var kupac = new Kupac
                {
                    Ime = txtImeKupca.Text.Trim(),
                    BrojLicneKarte = txtBrojLicneKarte.Text.Trim(),
                    IsActive = true
                };

                decimal cenaProdaje = decimal.Parse(txtCenaProdaje.Text);
                DateTime datumProdaje = dpDatumProdaje.SelectedDate.Value;

                if (AuthService.CurrentUser == null)
                {
                    MessageBox.Show("Korisnik nije prijavljen. Molimo prijavite se ponovo.", 
                        "Greška autentifikacije", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int prodavacId = AuthService.CurrentUser.Id;

                bool uspeh = await _prodajaService.ProdajAutomobilAsync(_automobil.Id, cenaProdaje, prodavacId, kupac);

                if (uspeh)
                {
                    // Ažuriraj trenutnog korisnika sa novom zaradom
                    var updatedUser = await _context.Korisnici.FindAsync(prodavacId);
                    if (updatedUser != null)
                    {
                        var authService = new AuthService(_context);
                        authService.UpdateCurrentUser(updatedUser);
                    }

                    MessageBox.Show("Automobil je uspešno prodat!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Greška pri prodaji automobila. Automobil možda već je prodat.", 
                        "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri prodaji automobila: {ex.Message}", 
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnProdaj.IsEnabled = true;
            }
        }

        private bool ValidateInput()
        {
            if (!decimal.TryParse(txtCenaProdaje.Text, out decimal cenaProdaje) || cenaProdaje <= 0)
            {
                MessageBox.Show("Molimo unesite validnu cenu prodaje.", "Validacija", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtImeKupca.Text))
            {
                MessageBox.Show("Ime kupca je obavezno.", "Validacija", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtBrojLicneKarte.Text))
            {
                MessageBox.Show("Broj lične karte je obavezan.", "Validacija", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (dpDatumProdaje.SelectedDate == null)
            {
                MessageBox.Show("Molimo izaberite datum prodaje.", "Validacija", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (AuthService.CurrentUser == null)
            {
                MessageBox.Show("Korisnik nije prijavljen na sistem. Molimo zatvorite ovaj dijalog i prijavite se ponovo.", 
                    "Greška autentifikacije", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Debug informacije
            System.Diagnostics.Debug.WriteLine($"Trenutni korisnik: {AuthService.CurrentUser.Ime} (ID: {AuthService.CurrentUser.Id})");

            return true;
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}
