using System.Windows;
using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;
using SalanAutomobila.Services;
using System.Linq;

namespace SalanAutomobila.Views
{
    public partial class KorisnikDialog : Window
    {
        private readonly AutomobileDbContext _context;
        private readonly AuthService _authService;
        private readonly KorisnikService _korisnikService;
        private readonly Korisnik? _existingKorisnik;
        private readonly bool _isEdit;

        public KorisnikDialog()
        {
            InitializeComponent();

            var options = DatabaseService.GetDbContextOptions();

            _context = new AutomobileDbContext(options);
            _authService = new AuthService(_context);
            _korisnikService = new KorisnikService(_context);
            _isEdit = false;
        }

        public KorisnikDialog(Korisnik korisnik) : this()
        {
            _existingKorisnik = korisnik;
            _isEdit = true;
            LoadKorisnikData();
        }

        private void LoadKorisnikData()
        {
            if (_existingKorisnik != null)
            {
                txtIme.Text = _existingKorisnik.Ime;
                txtKorisnickoIme.Text = _existingKorisnik.KorisnickoIme;
                txtJMBG.Text = _existingKorisnik.JMBG;

                // Za izmenu, lozinka nije obavezna
                lblLozinka.Text = "Lozinka (ostaviti prazno da se ne menja):";

                // Promeni naslov prozora
                this.Title = "Izmeni Korisnika";
                lblNaslov.Text = "Izmeni Korisnika";
            }
        }

        private async void BtnSacuvaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                btnSacuvaj.IsEnabled = false;

                if (_isEdit && _existingKorisnik != null)
                {
                    // Izmena postojećeg korisnika
                    var (success, errorMessage) = await _korisnikService.UpdateKorisnikInfoAsync(
                        _existingKorisnik.Id,
                        txtIme.Text.Trim(),
                        txtKorisnickoIme.Text.Trim(),
                        txtJMBG.Text.Trim()
                    );

                    if (success)
                    {
                        // Ako je uneta nova lozinka, ažuriraj je
                        if (!string.IsNullOrWhiteSpace(txtLozinka.Password))
                        {
                            _existingKorisnik.Lozinka = BCrypt.Net.BCrypt.HashPassword(txtLozinka.Password);
                            await _korisnikService.UpdateAsync(_existingKorisnik);
                            await _korisnikService.SaveChangesAsync();
                        }

                        // Ažuriraj trenutnog korisnika ako je on izmenjen
                        if (AuthService.CurrentUser != null && AuthService.CurrentUser.Id == _existingKorisnik.Id)
                        {
                            AuthService.CurrentUser.Ime = txtIme.Text.Trim();
                            AuthService.CurrentUser.KorisnickoIme = txtKorisnickoIme.Text.Trim();
                            AuthService.CurrentUser.JMBG = txtJMBG.Text.Trim();
                        }

                        MessageBox.Show("Korisnik je uspešno ažuriran!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(errorMessage ?? "Greška pri ažuriranju korisnika.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // Kreiranje novog korisnika
                    var korisnik = new Korisnik
                    {
                        Ime = txtIme.Text.Trim(),
                        KorisnickoIme = txtKorisnickoIme.Text.Trim(),
                        JMBG = txtJMBG.Text.Trim(),
                        Zarada = 0,
                        IsActive = true
                    };

                    bool uspeh = await _authService.RegisterAsync(korisnik, txtLozinka.Password);

                    if (uspeh)
                    {
                        MessageBox.Show("Korisnik je uspešno kreiran!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Korisničko ime ili JMBG već postoje u sistemu.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri {(_isEdit ? "ažuriranju" : "kreiranju")} korisnika: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnSacuvaj.IsEnabled = true;
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtIme.Text))
            {
                MessageBox.Show("Ime korisnika je obavezno.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKorisnickoIme.Text))
            {
                MessageBox.Show("Korisničko ime je obavezno.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Za novi korisnik lozinka je obavezna, za izmenu nije
            if (!_isEdit)
            {
                if (string.IsNullOrWhiteSpace(txtLozinka.Password))
                {
                    MessageBox.Show("Lozinka je obavezna.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                if (txtLozinka.Password.Length < 6)
                {
                    MessageBox.Show("Lozinka mora imati najmanje 6 karaktera.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }
            else if (!string.IsNullOrWhiteSpace(txtLozinka.Password) && txtLozinka.Password.Length < 6)
            {
                MessageBox.Show("Lozinka mora imati najmanje 6 karaktera.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtJMBG.Text) || txtJMBG.Text.Length != 13)
            {
                MessageBox.Show("JMBG mora imati tačno 13 cifara.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!txtJMBG.Text.All(char.IsDigit))
            {
                MessageBox.Show("JMBG može sadržavati samo brojeve.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}
