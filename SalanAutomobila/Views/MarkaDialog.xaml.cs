using System.Windows;
using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;
using SalanAutomobila.Services;

namespace SalanAutomobila.Views
{
    public partial class MarkaDialog : Window
    {
        private readonly AutomobileDbContext _context;
        private readonly Repository<Marka> _markaService;
        private Marka? _currentMarka;
        private bool _isEditMode = false;

        public MarkaDialog(Marka? marka = null)
        {
            InitializeComponent();

            var options = DatabaseService.GetDbContextOptions();

            _context = new AutomobileDbContext(options);
            _markaService = new Repository<Marka>(_context);

            _currentMarka = marka;
            _isEditMode = marka != null;

            if (_isEditMode)
            {
                txtHeader.Text = "Izmeni Marku";
                btnSacuvaj.Content = "Sačuvaj izmene";
                PopulateFields();
            }
        }

        private void PopulateFields()
        {
            if (_currentMarka == null) return;

            txtNaziv.Text = _currentMarka.Naziv;
            txtDrzavaNastanka.Text = _currentMarka.DrzavaNastanka;
        }

        private async void BtnSacuvaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                btnSacuvaj.IsEnabled = false;

                if (_isEditMode && _currentMarka != null)
                {
                    await UpdateMarka();
                }
                else
                {
                    await CreateMarka();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju marke: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnSacuvaj.IsEnabled = true;
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
            {
                MessageBox.Show("Naziv marke je obavezan.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDrzavaNastanka.Text))
            {
                MessageBox.Show("Država nastanka je obavezna.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private async Task CreateMarka()
        {
            var marka = new Marka
            {
                Naziv = txtNaziv.Text.Trim(),
                DrzavaNastanka = txtDrzavaNastanka.Text.Trim(),
                IsActive = true
            };

            await _markaService.AddAsync(marka);
            await _markaService.SaveChangesAsync();
        }

        private async Task UpdateMarka()
        {
            if (_currentMarka == null) return;

            _currentMarka.Naziv = txtNaziv.Text.Trim();
            _currentMarka.DrzavaNastanka = txtDrzavaNastanka.Text.Trim();

            await _markaService.UpdateAsync(_currentMarka);
            await _markaService.SaveChangesAsync();
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}
