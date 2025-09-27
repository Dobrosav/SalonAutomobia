using System.Windows;
using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;
using SalanAutomobila.Services;

namespace SalanAutomobila.Views
{
    public partial class ModelDialog : Window
    {
        private readonly AutomobileDbContext _context;
        private readonly Repository<Model> _modelService;
        private readonly Repository<Marka> _markaService;
        private Model? _currentModel;
        private bool _isEditMode = false;

        public ModelDialog(Model? model = null)
        {
            InitializeComponent();

            var options = DatabaseService.GetDbContextOptions();

            _context = new AutomobileDbContext(options);
            _modelService = new Repository<Model>(_context);
            _markaService = new Repository<Marka>(_context);

            _currentModel = model;
            _isEditMode = model != null;

            if (_isEditMode)
            {
                txtHeader.Text = "Izmeni Model";
                btnSacuvaj.Content = "Sačuvaj izmene";
            }

    // Clear any tracked entities to avoid conflicts
    _modelService.ClearTrackedEntities();

            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                var marke = await _markaService.GetActiveAsync();
                cmbMarka.ItemsSource = marke;

                if (_isEditMode && _currentModel != null)
                {
                    PopulateFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju podataka: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PopulateFields()
        {
            if (_currentModel == null) return;

            txtNaziv.Text = _currentModel.Naziv;
            cmbMarka.SelectedValue = _currentModel.MarkaId;
        }

        private async void BtnSacuvaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                btnSacuvaj.IsEnabled = false;

                if (_isEditMode && _currentModel != null)
                {
                    await UpdateModel();
                }
                else
                {
                    await CreateModel();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju modela: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnSacuvaj.IsEnabled = true;
            }
        }

        private bool ValidateInput()
        {
            if (cmbMarka.SelectedValue == null)
            {
                MessageBox.Show("Molimo izaberite marku.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
            {
                MessageBox.Show("Naziv modela je obavezan.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private async Task CreateModel()
        {
            var model = new Model
            {
                Naziv = txtNaziv.Text.Trim(),
                MarkaId = (int)cmbMarka.SelectedValue,
                IsActive = true
            };

            await _modelService.AddAsync(model);
            await _modelService.SaveChangesAsync();
        }

        private async Task UpdateModel()
        {
            if (_currentModel == null) return;

            _currentModel.Naziv = txtNaziv.Text.Trim();
            _currentModel.MarkaId = (int)cmbMarka.SelectedValue;

            await _modelService.UpdateAsync(_currentModel);
            await _modelService.SaveChangesAsync();
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}
