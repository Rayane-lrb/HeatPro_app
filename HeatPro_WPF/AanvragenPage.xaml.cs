using HeatPro_Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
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
    public partial class AanvragenPage : Page
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly User _currentUser;
        private IList<string> _roles;
        private TypeInterventie typeInterventie;
        private List<TypeInterventie> _typeInterventies = new();

        public AanvragenPage(AppDbContext context, UserManager<User> userManager, User user)
        {
            InitializeComponent();
            _context = context;
            _userManager = userManager;
            _currentUser = user;
            _roles = new List<string>();
            this.Loaded += AanvragenPage_Loaded;
        }


        private async void AanvragenPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_userManager != null && _currentUser != null)
                {
                    _roles = await _userManager.GetRolesAsync(_currentUser);
                }

                await setupAanvragenAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading roles: {ex.Message}");
            }
        }

        private async Task setupAanvragenAsync()
        {
            _typeInterventies = await _context.TypeInterventies
                .Where(t => t.Deleted > DateTime.Now)
                .ToListAsync();
            cbTypeInterventies.ItemsSource = _typeInterventies;
            cbTypeInterventies.DisplayMemberPath = nameof(TypeInterventie.Omschrijving);
            cbTypeInterventies.SelectedValuePath = nameof(TypeInterventie.TypeInterventieId);

            if (_roles.Contains("Admin"))
            {
                var alleAanvragen = await _context.Aanvragen
                    .Include(a => a.TypeInterventie)
                    .Where(a => a.Deleted > DateTime.Now)
                    .ToListAsync();

                dgAanvragen.ItemsSource = alleAanvragen;
            }
            else
            {
                var mijnAanvragen = await _context.Aanvragen
                    .Include(a => a.TypeInterventie)
                    .Where(a => a.KlantId == _currentUser.Id && a.Deleted > DateTime.Now)
                    .ToListAsync();

                dgAanvragen.ItemsSource = mijnAanvragen;
            }
        }

        private void miNieuweAanvraag_Click(object sender, RoutedEventArgs e)
        {
            spAanvraagForm.Visibility = Visibility.Visible;
        }

        private void cmbTypeInterventies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (cbTypeInterventies.SelectedItem is TypeInterventie selected)
            {
                typeInterventie = selected;
                return;
            }


            if (cbTypeInterventies.SelectedValue is int selectedId)
            {
                typeInterventie = _typeInterventies.FirstOrDefault(t => t.TypeInterventieId == selectedId) ?? TypeInterventie.Dummy;
                return;
            }


            typeInterventie = TypeInterventie.Dummy;
        }

        private async void btnSubmitAanvraag_Click(object sender, RoutedEventArgs e)
        {
            Aanvraag newAanvraag = new Aanvraag
            {
                Opmerking = tbBeschrijving.Text,
                TypeInterventie = typeInterventie,
                KlantId = _currentUser.Id,
                Datum = DateTime.Now,
                Deleted = DateTime.MaxValue
            };
            _context.Aanvragen.Add(newAanvraag);
            await _context.SaveChangesAsync();
            spAanvraagForm.Visibility = Visibility.Collapsed;
            await setupAanvragenAsync();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationCommands.BrowseBack.Execute(null, this);
        }
    }
}
