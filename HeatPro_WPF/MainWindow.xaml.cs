using HeatPro_Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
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

namespace HeatPro_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Page
    {
        private readonly UserManager<User> _userManager;
        private readonly IServiceProvider _serviceProvider;

        public MainWindow(IServiceProvider serviceProvider, UserManager<User> userManager)
        {
            _serviceProvider = serviceProvider;
            _userManager = userManager;
            InitializeComponent();
            tbUserName.Focus();
            pbLoginPassword.PasswordChar = '●';
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (!pbLoginPassword.Password.IsNullOrEmpty() && !tbUserName.Text.IsNullOrEmpty())
            {
                var user = await _userManager.FindByNameAsync(tbUserName.Text);

                if (user != null)
                {
                    var result = await _userManager.CheckPasswordAsync(user, pbLoginPassword.Password);
                    if (result)
                    {

                        var scope = _serviceProvider.CreateScope();
                        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                        HomePage homePage = new HomePage(context, _userManager, user, scope.ServiceProvider);
                        NavigationService.Navigate(homePage);
                    }
                    else
                    {
                        MessageBox.Show("Invalid password. Please try again.");
                    }
                }
                else
                {
                    MessageBox.Show("User not found. Please check your username.");
                }
            }
        }

        private void btnSignUp_Click(object sender, RoutedEventArgs e)
        {
            RegisterPage registerPage = new RegisterPage(
                _serviceProvider.GetRequiredService<AppDbContext>(),
                _userManager);
            NavigationService?.Navigate(registerPage);
        }
    }
}