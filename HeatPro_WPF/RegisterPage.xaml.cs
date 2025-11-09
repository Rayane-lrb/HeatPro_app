using HeatPro_Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HeatPro_WPF
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        private readonly UserManager<User> _userManager;
        private readonly AppDbContext _context;
        private readonly IServiceProvider serviceProvider = App.ServiceProvider;
        public RegisterPage(AppDbContext context, UserManager<User> userManager)
        {
            InitializeComponent();
            _context = context;
            _userManager = userManager;
            tbUserName.Focus();

        }

        private async void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            if(tbUserName.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Geef een username in.");
                return;
            }
            if(tbFirstName.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Geef een voornaam in.");
                return;
            }
            if (tbLastName.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Geef een achternaam in.");
                return;
            }
            if(tbStreetName.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Geef een straatnaam in.");
                return;
            }
            if(tbHouseNumber.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Geef een huisnummer in.");
                return;
            }
            if(tbPostCode.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Geef een postcode in.");
                return;
            }
            if(tbCity.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Geef een woonplaats in.");
                return;
            }
            if(tbEmail.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Geef een e-mailadres in.");
                return;
            }
            if(tbPhoneNumber.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Geef een telefoonnummer in.");
                return;
            }
            if (pbRegisterPassword.Password.IsNullOrEmpty())
            {
                MessageBox.Show("Geef een wachtwoord in.");
                return;
            }
            if(int.TryParse(tbHouseNumber.Text, out int huisnummer)) {
                var user = new User
                {
                    UserName = tbUserName.Text,
                    Voornaam = tbFirstName.Text,
                    Achternaam = tbLastName.Text,
                    Straatnaam = tbStreetName.Text,
                    Huisnummer = huisnummer,
                    Postcode = tbPostCode.Text,
                    Stad = tbCity.Text,
                    Email = tbEmail.Text,
                    EmailConfirmed = true,
                    LockoutEnabled = false,
                    TwoFactorEnabled = false,
                    PhoneNumber = tbPhoneNumber.Text
                };
                var result = await _userManager.CreateAsync(user, pbRegisterPassword.Password);
                var roleResult = await _userManager.AddToRoleAsync(user, "Klant");
                if (roleResult.Succeeded)
                {
                    MessageBox.Show("Registratie succesvol! Je kunt nu inloggen.");
                    MainWindow mainWindow = new MainWindow(serviceProvider, _userManager);
                    this.NavigationService.Navigate(mainWindow);
                }
                else
                {
                    var errors = string.Join("\n", result.Errors.Select(e => e.Description));
                    MessageBox.Show($"Registratie mislukt:\n{errors}");
                }
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationCommands.BrowseBack.Execute(null, this);
        }
    }
}
