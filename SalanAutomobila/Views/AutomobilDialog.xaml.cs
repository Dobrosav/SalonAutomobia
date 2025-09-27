using System.Windows;
using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;
using SalanAutomobila.Services;

namespace SalanAutomobila.Views
{
    public partial class AutomobilDialog : Window
    {
        private readonly AutomobileDbContext _context;
        private readonly AutomobilService _automobilService;
        private readonly Repository<Marka> _markaService;
        private readonly Repository<Model> _modelService;
        private readonly Repository<PoslovneInformacije> _poslovneInfoService;

        private Automobil? _currentAutomobil;
        private bool _isEditMode = false;

        public AutomobilDialog(Automobil? automobil = null)
        {
            InitializeComponent();

            var options = DatabaseService.GetDbContextOptions();

            _context = new AutomobileDbContext(options);
            _automobilService = new AutomobilService(_context);
            _markaService = new Repository<Marka>(_context);
            _modelService = new Repository<Model>(_context);
            _poslovneInfoService = new Repository<PoslovneInformacije>(_context);

            _currentAutomobil = automobil;
            _isEditMode = automobil != null;

            if (_isEditMode)
            {
                txtHeader.Text = "Izmeni Automobil";
                btnSacuvaj.Content = "Sačuvaj izmene";
            }

            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                // Load brands
                var marke = await _markaService.GetActiveAsync();
                cmbMarka.ItemsSource = marke;

                // Load fuel types
                cmbTipGoriva.ItemsSource = Enum.GetValues(typeof(TipGoriva));

                // Set default date
                dpDatumNabavke.SelectedDate = DateTime.Now;

                // If editing, populate fields
                if (_isEditMode && _currentAutomobil != null)
                {
                    PopulateFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju podataka: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void PopulateFields()
        {
            if (_currentAutomobil == null) return;

            txtIdentifikacioniBroj.Text = _currentAutomobil.IdentifikacioniBroj;
            cmbMarka.SelectedValue = _currentAutomobil.MarkaId;

            // Load models for selected brand
            await LoadModelsForBrand(_currentAutomobil.MarkaId);
            cmbModel.SelectedValue = _currentAutomobil.ModelId;

            txtGodiste.Text = _currentAutomobil.Godiste.ToString();
            txtSnaga.Text = _currentAutomobil.Snaga.ToString();
            cmbTipGoriva.SelectedItem = _currentAutomobil.Pogon;

            if (_currentAutomobil.PoslovneInformacije != null)
            {
                txtCenaNabavke.Text = _currentAutomobil.PoslovneInformacije.CenaNabavke.ToString();
                dpDatumNabavke.SelectedDate = _currentAutomobil.PoslovneInformacije.DatumNabavke;
            }
        }

        private async void CmbMarka_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbMarka.SelectedValue is int markaId)
            {
                await LoadModelsForBrand(markaId);
            }
        }

        private async Task LoadModelsForBrand(int markaId)
        {
            var modeli = await _modelService.SearchAsync(m => m.MarkaId == markaId && m.IsActive);
            cmbModel.ItemsSource = modeli;
        }

        private async void BtnSacuvaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                btnSacuvaj.IsEnabled = false;

                if (_isEditMode && _currentAutomobil != null)
                {
                    await UpdateAutomobil();
                }
                else
                {
                    await CreateAutomobil();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju automobila: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnSacuvaj.IsEnabled = true;
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtIdentifikacioniBroj.Text))
            {
                MessageBox.Show("Identifikacioni broj je obavezan.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cmbMarka.SelectedValue == null)
            {
                MessageBox.Show("Molimo izaberite marku.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cmbModel.SelectedValue == null)
            {
                MessageBox.Show("Molimo izaberite model.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(txtGodiste.Text, out int godiste) || godiste < 1900 || godiste > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Godište mora biti između 1900 i trenutne godine.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(txtSnaga.Text, out int snaga) || snaga <= 0)
            {
                MessageBox.Show("Snaga mora biti pozitivna vrednost.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cmbTipGoriva.SelectedValue == null)
            {
                MessageBox.Show("Molimo izaberite tip goriva.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(txtCenaNabavke.Text, out decimal cena) || cena <= 0)
            {
                MessageBox.Show("Cena nabavke mora biti pozitivna vrednost.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (dpDatumNabavke.SelectedDate == null)
            {
                MessageBox.Show("Molimo izaberite datum nabavke.", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private async Task CreateAutomobil()
        {
            // Check if identification number is unique
            if (!await _automobilService.IsIdentifikacioniBrojUniqueAsync(txtIdentifikacioniBroj.Text))
            {
                MessageBox.Show("Automobil sa tim identifikacionim brojem već postoji!", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var automobil = new Automobil
            {
                IdentifikacioniBroj = txtIdentifikacioniBroj.Text.Trim(),
                MarkaId = (int)cmbMarka.SelectedValue,
                ModelId = (int)cmbModel.SelectedValue,
                Godiste = int.Parse(txtGodiste.Text),
                Snaga = int.Parse(txtSnaga.Text),
                Pogon = (TipGoriva)cmbTipGoriva.SelectedValue,
                IsActive = true
            };

            await _automobilService.AddAsync(automobil);
            await _automobilService.SaveChangesAsync();

            // Create business information
            var poslovneInfo = new PoslovneInformacije
            {
                AutomobilId = automobil.Id,
                CenaNabavke = decimal.Parse(txtCenaNabavke.Text),
                DatumNabavke = dpDatumNabavke.SelectedDate.Value,
                Prodato = false,
                IsActive = true
            };

            await _poslovneInfoService.AddAsync(poslovneInfo);
            await _poslovneInfoService.SaveChangesAsync();
        }

        private async Task UpdateAutomobil()
        {
            if (_currentAutomobil == null) return;

            // Check if identification number is unique (excluding current record)
            if (!await _automobilService.IsIdentifikacioniBrojUniqueAsync(txtIdentifikacioniBroj.Text, _currentAutomobil.Id))
            {
                MessageBox.Show("Automobil sa tim identifikacionim brojem već postoji!", "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Clear any tracked entities to avoid conflicts
            _automobilService.ClearTrackedEntities();

            _currentAutomobil.IdentifikacioniBroj = txtIdentifikacioniBroj.Text.Trim();
            _currentAutomobil.MarkaId = (int)cmbMarka.SelectedValue;
            _currentAutomobil.ModelId = (int)cmbModel.SelectedValue;
            _currentAutomobil.Godiste = int.Parse(txtGodiste.Text);
            _currentAutomobil.Snaga = int.Parse(txtSnaga.Text);
            _currentAutomobil.Pogon = (TipGoriva)cmbTipGoriva.SelectedValue;

            await _automobilService.UpdateAsync(_currentAutomobil);

            // Update business information
            if (_currentAutomobil.PoslovneInformacije != null)
            {
                _currentAutomobil.PoslovneInformacije.CenaNabavke = decimal.Parse(txtCenaNabavke.Text);
                _currentAutomobil.PoslovneInformacije.DatumNabavke = dpDatumNabavke.SelectedDate.Value;
                await _poslovneInfoService.UpdateAsync(_currentAutomobil.PoslovneInformacije);
            }

            await _automobilService.SaveChangesAsync();
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}
