using HeatPro_Models;
using HeatPro_WPF;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using System.Windows.Navigation;

namespace HeatPro_WPF
{
    public partial class App : System.Windows.Application
    {
        static public ServiceProvider ServiceProvider { get; private set; }
        static public User User { get; set; }
        static public new MainWindow? MainWindow { get; set; }

        static public string ConnectionString = "";

        protected override void OnStartup(StartupEventArgs e)
        {
            try
            {
                base.OnStartup(e);

                IServiceCollection services = new ServiceCollection();

                services.AddDbContext<AppDbContext>();
                var identityBuilder = services.AddIdentityCore<User>(options =>
                {
                    options.Password.RequireDigit = false;
                    options.Password.RequiredLength = 4;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireLowercase = false;
                });

                identityBuilder
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<AppDbContext>();
                
                ServiceProvider = services.BuildServiceProvider();

                var serviceProvider = ServiceProvider;
                var context = ServiceProvider.GetRequiredService<AppDbContext>();
                var userManager = ServiceProvider.GetRequiredService<UserManager<User>>();

                var win = new MainWindow(serviceProvider, userManager);


                var navigationWindow = new NavigationWindow
                {
                    ShowsNavigationUI = false
                };
                navigationWindow.Navigate(win);

                Application.Current.MainWindow = navigationWindow;  
                navigationWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Startup error: {ex.Message}\n\n{ex.StackTrace}",
                               "Error",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
                Current.Shutdown();
            }
        }
    }

}