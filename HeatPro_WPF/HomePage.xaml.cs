using HeatPro_Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace HeatPro_WPF
{
    public partial class HomePage : Page
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly User _currentUser;
        private IList<string> _roles;
        private readonly IServiceProvider _serviceProvider;
        public HomePage(AppDbContext context, UserManager<User> userManager, User user, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _context = context;
            _userManager = userManager;
            _currentUser = user;
            _roles = new List<string>();
            this.Loaded += HomePage_Loaded;
            ConfigureUIBasedOnRoles();
        }
        private void ConfigureUIBasedOnRoles()
        {
            if (_roles.Contains("Klant"))
            {
                btnKlanten.Visibility = Visibility.Collapsed;
                btnFacturen.Visibility = Visibility.Collapsed;
            }
        }
        private async void HomePage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                
                if (_userManager != null && _currentUser != null)
                {
                    _roles = await _userManager.GetRolesAsync(_currentUser);
                }

                ConfigureUIBasedOnRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading roles: {ex.Message}");
            }
        }

        private async void LogOut_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
        "Weet je zeker dat je wilt uitloggen?",
        "Uitloggen",
        MessageBoxButton.YesNo,
        MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                return;
            }
            var userManager = _serviceProvider.GetRequiredService<UserManager<User>>();
            MainWindow mainWindow = new MainWindow(_serviceProvider, userManager);
            NavigationService?.Navigate(mainWindow);    
        }

        private void btnFacturen_Click(object sender, RoutedEventArgs e)
        {
            FactuurPage factuurPage = new FactuurPage(_context, _userManager, _currentUser, _roles);
            NavigationService?.Navigate(factuurPage);
        }

        private void btnKlanten_Click(object sender, RoutedEventArgs e)
        {
            UserControl1 klantenPage = new UserControl1(_context, _userManager);
            NavigationService?.Navigate(klantenPage);
        }

        private void btnAanvragen_Click(object sender, RoutedEventArgs e)
        {
            AanvragenPage aanvragenPage = new AanvragenPage(_context, _userManager, _currentUser);
            NavigationService?.Navigate(aanvragenPage);
        }
    }
}
