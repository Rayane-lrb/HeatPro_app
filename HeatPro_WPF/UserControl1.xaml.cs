using HeatPro_Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class UserControl1 : Page
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private User selectedUser;
        private readonly IList<string> _roles;
        public UserControl1(AppDbContext context, UserManager<User> userManager)
        {
            InitializeComponent();
            _context = context;
            _userManager = userManager;
            dgUsers.ItemsSource = _context.Users.Where(cbGebruikers => cbGebruikers.Deleted > DateTime.Now).OrderBy(cbGebruikers => cbGebruikers.Voornaam).ToList();
        }

        private void dgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgUsers.SelectedItem != null)
            {
                selectedUser = (User)dgUsers.SelectedItem;
                btnBewerken.Visibility = Visibility.Visible;
                btnVerwijderen.Visibility = Visibility.Visible;
                grTeBewerken.Visibility = Visibility.Collapsed;
            }
            else
            {
                selectedUser = null;
                btnBewerken.Visibility = Visibility.Hidden;
                btnVerwijderen.Visibility = Visibility.Hidden;
            }
        }

        private async void btnBewerken_Click(object sender, RoutedEventArgs e)
        {
            grTeBewerken.Visibility = Visibility.Visible;
            tbVoornaam.Text = selectedUser.Voornaam;
            tbAchternaam.Text = selectedUser.Achternaam;
            tbStraatnaam.Text = selectedUser.Straatnaam;
            tbHuisnummer.Text = selectedUser.Huisnummer.ToString();
            tbPostcode.Text = selectedUser.Postcode;
            tbStad.Text = selectedUser.Stad;
            tbEmail.Text = selectedUser.E_mail;
            tbTelefoon.Text = selectedUser.Telefoonnummer;
            dpLaatsteOnderhoud.SelectedDate = selectedUser.LaatsteOnderhoud;

            cbRol.Items.Clear();
            var alleRollen = _context.Roles.ToList();
            foreach (var rol in alleRollen)
            {
                var item = new ComboBoxItem { Content = rol.Name };
                cbRol.Items.Add(item);
            }

            // Selecteer huidige rol
            var userRoles = await _userManager.GetRolesAsync(selectedUser);
            if (userRoles != null && userRoles.Count > 0)
            {
                string huidigeRol = userRoles.First();
                foreach (ComboBoxItem item in cbRol.Items)
                {
                    if (item.Content.ToString() == huidigeRol)
                    {
                        cbRol.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void btnVerwijderen_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
            "Weet je zeker dat je dit gebruiker wil verwijderen?",
            "Verwijderen",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                return;
            }
            selectedUser.Deleted = DateTime.Now;
            selectedUser.LockoutEnabled = true;
            selectedUser.LockoutEnd = DateTimeOffset.MaxValue;
            _context.SaveChanges();
            dgUsers.ItemsSource = _context.Users.Where(u => u.Deleted > DateTime.Now).OrderBy(u => u.Voornaam).ToList();
        }

        private async void btnOpslaan_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (selectedUser != null)
                {
                    using (var tempContext = new AppDbContext())
                    {
                        var userToUpdate = await tempContext.Users.FindAsync(selectedUser.Id);

                        if (userToUpdate == null)
                        {
                            MessageBox.Show("User niet gevonden!");
                            return;
                        }
                        userToUpdate.Voornaam = tbVoornaam.Text;
                        userToUpdate.Achternaam = tbAchternaam.Text;
                        userToUpdate.Straatnaam = tbStraatnaam.Text;
                        userToUpdate.Huisnummer = int.Parse(tbHuisnummer.Text);
                        userToUpdate.Postcode = tbPostcode.Text;
                        userToUpdate.Stad = tbStad.Text;
                        userToUpdate.E_mail = tbEmail.Text;
                        userToUpdate.Telefoonnummer = tbTelefoon.Text;

                        if (dpLaatsteOnderhoud.SelectedDate != null)
                        {
                            userToUpdate.LaatsteOnderhoud = dpLaatsteOnderhoud.SelectedDate.Value;
                        }
                        await tempContext.SaveChangesAsync();
                    }

                    if (cbRol.SelectedItem != null)
                    {
                        string nieuweRol = ((ComboBoxItem)cbRol.SelectedItem).Content.ToString();

                        var userForRoleUpdate = await _userManager.FindByIdAsync(selectedUser.Id);
                        var huidigeRollen = await _userManager.GetRolesAsync(userForRoleUpdate);

                        if (!huidigeRollen.Contains(nieuweRol))
                        {
                            if (huidigeRollen.Any())
                            {
                                var removeResult = await _userManager.RemoveFromRolesAsync(userForRoleUpdate, huidigeRollen);
                                if (!removeResult.Succeeded)
                                {
                                    var errors = string.Join("\n", removeResult.Errors.Select(e => e.Description));
                                    MessageBox.Show($"Fout bij verwijderen oude rol:\n{errors}", "Fout");
                                    return;
                                }
                            }

                            var addResult = await _userManager.AddToRoleAsync(userForRoleUpdate, nieuweRol);
                            if (!addResult.Succeeded)
                            {
                                var errors = string.Join("\n", addResult.Errors.Select(e => e.Description));
                                MessageBox.Show($"Fout bij toewijzen rol:\n{errors}", "Fout");
                                return;
                            }
                        }
                    }

                    MessageBox.Show("Gebruiker succesvol bijgewerkt!", "Succes");

                    grTeBewerken.Visibility = Visibility.Hidden;

                    
                    dgUsers.ItemsSource = _context.Users
                        .Where(u => u.Deleted > DateTime.Now)
                        .OrderBy(u => u.Voornaam)
                        .AsNoTracking()
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij opslaan: {ex.Message}\n\n{ex.InnerException?.Message}", "Fout");
            }
        }
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationCommands.BrowseBack.Execute(null, this);
        }
    }
}
