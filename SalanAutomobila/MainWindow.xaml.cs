using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;
using SalanAutomobila.Services;
using SalanAutomobila.Views;
using System.ComponentModel;
using System.Globalization;
using System.IO;

namespace SalanAutomobila
{
    public partial class MainWindow : Window
    {
        private AutomobileDbContext _context;
        private AutomobilService _automobilService;
        private Repository<Marka> _markaService;
        private Repository<Model> _modelService;
        private KorisnikService _korisnikService;
        private Repository<Salon> _salonService;
        private ProdajaService _prodajaService;

        public MainWindow()
        {
            InitializeComponent();
            InitializeServices();
            LoadData();
            UpdateUserInfo();
        }

        private async void InitializeServices()
        {
            try
            {
                // Inicijalizuj bazu pre kreiranja servisa
                await DatabaseService.InitializeDatabaseAsync();

                var options = DatabaseService.GetDbContextOptions();

                _context = new AutomobileDbContext(options);
                _automobilService = new AutomobilService(_context);
                _markaService = new Repository<Marka>(_context);
                _modelService = new Repository<Model>(_context);
                _korisnikService = new KorisnikService(_context);
                _salonService = new Repository<Salon>(_context);
                _prodajaService = new ProdajaService(_context);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri inicijalizaciji servisa: {ex.Message}", "Greška", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LoadData()
        {
            try
            {
                await LoadAutomobile();
                await LoadMarke();
                await LoadModele();
                await LoadKorisnike();
                await LoadSalonInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju podataka: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadAutomobile()
        {
            var automobili = await _automobilService.GetActiveAsync();
            dgAutomobili.ItemsSource = automobili;
        }

        private async Task LoadMarke()
        {
            var marke = await _markaService.GetActiveAsync();
            dgMarke.ItemsSource = marke;
        }

        private async Task LoadModele()
        {
            var modeli = await _modelService.GetActiveAsync();
            dgModeli.ItemsSource = modeli;
        }

        private async Task LoadKorisnike()
        {
            var korisnici = await _korisnikService.GetActiveAsync();
            // Hide password from display
            var korisnikList = korisnici.Select(k => new
            {
                k.Id,
                k.Ime,
                k.KorisnickoIme,
                k.JMBG,
                k.Zarada
            }).ToList();

            dgKorisnici.ItemsSource = korisnikList;
        }

        private async Task LoadSalonInfo()
        {
            var salon = (await _salonService.GetAllAsync()).FirstOrDefault();
            if (salon != null)
            {
                txtSalonInfo.Text = $"🚗 {salon.Naziv}";
        
            }
        }

        private void UpdateUserInfo()
        {
            if (AuthService.CurrentUser != null)
            {
                txtKorisnik.Text = $"Dobrodošli, {AuthService.CurrentUser.Ime}";
                txtZarada.Text = $"Vaša zarada: €{AuthService.CurrentUser.Zarada:N2}";
            }
        }

        private void BtnOdjava_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Da li ste sigurni da se želite odjaviti?", "Potvrda odjave", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var loginWindow = new Views.LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }

        // Automobili Events
        private async void BtnDodajAutomobil_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AutomobilDialog();
            if (dialog.ShowDialog() == true)
            {
                await LoadAutomobile();
            }
        }

        private async void BtnIzmeniAutomobil_Click(object sender, RoutedEventArgs e)
        {
            if (dgAutomobili.SelectedItem is Automobil selectedAuto)
            {
                var dialog = new AutomobilDialog(selectedAuto);
                if (dialog.ShowDialog() == true)
                {
                    await LoadAutomobile();
                }
            }
            else
            {
                MessageBox.Show("Molimo izaberite automobil za izmenu.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void BtnObrisiAutomobil_Click(object sender, RoutedEventArgs e)
        {
            if (dgAutomobili.SelectedItem is Automobil selectedAuto)
            {
                var result = MessageBox.Show($"Da li ste sigurni da želite da obrišete automobil {selectedAuto.Marka?.Naziv} {selectedAuto.Model?.Naziv}?", 
                    "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    await _automobilService.DeleteAsync(selectedAuto.Id);
                    await _automobilService.SaveChangesAsync();
                    await LoadAutomobile();
                }
            }
            else
            {
                MessageBox.Show("Molimo izaberite automobil za brisanje.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void BtnProdajAutomobil_Click(object sender, RoutedEventArgs e)
        {
            if (dgAutomobili.SelectedItem is Automobil selectedAuto)
            {
                if (selectedAuto.PoslovneInformacije?.Prodato == true)
                {
                    MessageBox.Show("Ovaj automobil je već prodat.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new ProdajaDialog(selectedAuto);
                if (dialog.ShowDialog() == true)
                {
                    await LoadAutomobile();
                    await LoadKorisnike(); // Refresh korisnici sa novom zaradom
                    UpdateUserInfo(); // Refresh user earnings u header-u
                }
            }
            else
            {
                MessageBox.Show("Molimo izaberite automobil za prodaju.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Marke Events
        private async void BtnDodajMarku_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new MarkaDialog();
            if (dialog.ShowDialog() == true)
            {
                await LoadMarke();
            }
        }

        private async void BtnIzmeniMarku_Click(object sender, RoutedEventArgs e)
        {
            if (dgMarke.SelectedItem is Marka selectedMarka)
            {
                var dialog = new MarkaDialog(selectedMarka);
                if (dialog.ShowDialog() == true)
                {
                    await LoadMarke();
                }
            }
            else
            {
                MessageBox.Show("Molimo izaberite marku za izmenu.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void BtnObrisiMarku_Click(object sender, RoutedEventArgs e)
        {
            if (dgMarke.SelectedItem is Marka selectedMarka)
            {
                var result = MessageBox.Show($"Da li ste sigurni da želite da obrišete marku {selectedMarka.Naziv}?", 
                    "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    await _markaService.DeleteAsync(selectedMarka.Id);
                    await _markaService.SaveChangesAsync();
                    await LoadMarke();
                }
            }
        }

        // Modeli Events
        private async void BtnDodajModel_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ModelDialog();
            if (dialog.ShowDialog() == true)
            {
                await LoadModele();
            }
        }

        private async void BtnIzmeniModel_Click(object sender, RoutedEventArgs e)
        {
            if (dgModeli.SelectedItem is Model selectedModel)
            {
                var dialog = new ModelDialog(selectedModel);
                if (dialog.ShowDialog() == true)
                {
                    await LoadModele();
                }
            }
        }

        private async void BtnObrisiModel_Click(object sender, RoutedEventArgs e)
        {
            if (dgModeli.SelectedItem is Model selectedModel)
            {
                var result = MessageBox.Show($"Da li ste sigurni da želite da obrišete model {selectedModel.Naziv}?", 
                    "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    await _modelService.DeleteAsync(selectedModel.Id);
                    await _modelService.SaveChangesAsync();
                    await LoadModele();
                }
            }
        }

        // Korisnici Events
        private async void BtnDodajKorisnika_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new KorisnikDialog();
            if (dialog.ShowDialog() == true)
            {
                await LoadKorisnike();
            }
        }

        private async void BtnIzmeniKorisnika_Click(object sender, RoutedEventArgs e)
        {
            if (dgKorisnici.SelectedItem != null)
            {
                // Dobij ID iz anonimnog objekta
                var selectedItem = dgKorisnici.SelectedItem;
                var idProperty = selectedItem.GetType().GetProperty("Id");
                if (idProperty != null)
                {
                    var korisnikId = (int)idProperty.GetValue(selectedItem);
                    var korisnik = await _korisnikService.GetByIdAsync(korisnikId);

                    if (korisnik != null)
                    {
                        var dialog = new KorisnikDialog(korisnik);
                        if (dialog.ShowDialog() == true)
                        {
                            // Clear tracked entities to force fresh data from database
                            _korisnikService.ClearTrackedEntities();

                            // Force refresh of the data grid
                            dgKorisnici.ItemsSource = null;
                            await LoadKorisnike();
                            UpdateUserInfo(); // Refresh user info ako je trenutni korisnik ažuriran
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Molimo izaberite korisnika za izmenu.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void BtnObrisiKorisnika_Click(object sender, RoutedEventArgs e)
        {
            if (dgKorisnici.SelectedItem != null)
            {
                // Dobij ID iz anonimnog objekta
                var selectedItem = dgKorisnici.SelectedItem;
                var idProperty = selectedItem.GetType().GetProperty("Id");
                var imeProperty = selectedItem.GetType().GetProperty("Ime");

                if (idProperty != null && imeProperty != null)
                {
                    var korisnikId = (int)idProperty.GetValue(selectedItem);
                    var korisnikIme = (string)imeProperty.GetValue(selectedItem);

                    // Proveri da li korisnik pokušava da obriše sebe
                    if (AuthService.CurrentUser != null && AuthService.CurrentUser.Id == korisnikId)
                    {
                        MessageBox.Show("Ne možete obrisati sebe!", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var result = MessageBox.Show($"Da li ste sigurni da želite da obrišete korisnika {korisnikIme}?", 
                        "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            await _korisnikService.DeleteAsync(korisnikId);
                            await _korisnikService.SaveChangesAsync();

                            // Clear tracked entities to force fresh data from database
                            _korisnikService.ClearTrackedEntities();

                            // Force refresh of the data grid
                            dgKorisnici.ItemsSource = null;
                            await LoadKorisnike();

                            MessageBox.Show("Korisnik je uspešno obrisan!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Greška pri brisanju korisnika: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Molimo izaberite korisnika za brisanje.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Search functionality
        private async void TxtPretragaAutomobili_TextChanged(object sender, TextChangedEventArgs e)
        {
            await FilterAutomobili();
        }

        private async Task FilterAutomobili()
        {
            var searchText = txtPretragaAutomobili.Text.ToLower();
            var searchType = (cmbTipPretrage.SelectedItem as ComboBoxItem)?.Content.ToString();

            var automobili = await _automobilService.GetActiveAsync();

            if (!string.IsNullOrEmpty(searchText))
            {
                automobili = searchType switch
                {
                    "Marka" => automobili.Where(a => a.Marka?.Naziv.ToLower().Contains(searchText) == true),
                    "Model" => automobili.Where(a => a.Model?.Naziv.ToLower().Contains(searchText) == true),
                    _ => automobili.Where(a => 
                        a.IdentifikacioniBroj.ToLower().Contains(searchText) ||
                        a.Marka?.Naziv.ToLower().Contains(searchText) == true ||
                        a.Model?.Naziv.ToLower().Contains(searchText) == true)
                };
            }

            if (searchType == "Dostupni")
            {
                automobili = automobili.Where(a => a.PoslovneInformacije?.Prodato != true);
            }
            else if (searchType == "Prodati")
            {
                automobili = automobili.Where(a => a.PoslovneInformacije?.Prodato == true);
            }

            dgAutomobili.ItemsSource = automobili.ToList();
        }

        
        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }

    // Converter for boolean to status string
    public class BoolToStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Proveravamo da li je automobil prodat
            if (value is bool boolValue)
            {
                return boolValue ? "PRODAT" : "DOSTUPAN";
            }

            // Ako je null ili ne možemo da konvertujemo, smatramo da je dostupan
            return "DOSTUPAN";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string stringValue)
            {
                return stringValue == "PRODAT";
            }
            return false;
        }
    }
}