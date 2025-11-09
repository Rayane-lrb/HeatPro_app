using HeatPro_Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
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
    /// Interaction logic for FactuurPage.xaml
    /// </summary>
    public partial class FactuurPage : Page
    {
        private readonly string _pageName = "FactuurPage";
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly User _currentUser;
        private readonly IList<string> _roles;

        public FactuurPage(AppDbContext context, UserManager<User> userManager, User currentUser, IList<string> roles)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _roles = roles;
            _context = context;
            _userManager = userManager;
            configureUI();
        }
        private void configureUI()
        {
            var now = DateTime.Now;

            var users = _context.Users.Where(u => u.Deleted > now).OrderBy(u => (u.Voornaam + " " + u.Achternaam)).ToList();
            cbUser.ItemsSource = users;
            cbUser.SelectedValuePath = "Id";

            var types = _context.TypeInterventies.Where(t => t.Deleted > now).OrderBy(t => t.TypeInterventieId).ToList();
            cbTypeInterventies.ItemsSource = types;
            cbTypeInterventies.DisplayMemberPath = "Omschrijving";
            cbTypeInterventies.SelectedValuePath = "TypeInterventieId";

            dgFacturen.ItemsSource = _context.Facturen.Include(f => f.Klant).Include(f => f.TypeInterventie).Where(f => f.Deleted > now).OrderBy(f => f.FactuurId).ToList();
        }
        private void VerstuurFactuurEmail(Factuur factuur, User user)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("proheat14@gmail.com", "heatpro123"),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("jouw@email.com"),
                    Subject = $"Factuur {factuur.FactuurId}",
                    Body = $"Beste {user.Voornaam},\n\n" +
                           $"Uw factuur {factuur.FactuurId} staat klaar.\n\n" +
                           $"Bedrag exclusief BTW: € {factuur.BedragExclBtw:N2}\n" +
                           $"BTW ({factuur.Btw}%): € {(factuur.BedragExclBtw * factuur.Btw / 100):N2}\n" +
                           $"Bedrag: € {factuur.PrijsInclBtw:N2}\n" +
                           $"Met vriendelijke groet,\nHeatPro",
                    IsBodyHtml = false,
                };

                mailMessage.To.Add(user.Email);
                string pdfPad = $"C:\\Factures\\Factuur_{factuur.FactuurId}.pdf";
                mailMessage.Attachments.Add(new Attachment(pdfPad));

                smtpClient.Send(mailMessage);

                MessageBox.Show("Email verstuurd!", "Succes");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij versturen email: {ex.Message}", "Fout");
            }
        }

        private void btnAanmaken_Click(object sender, RoutedEventArgs e)
        {
            Factuur newFactuur = new Factuur
            {
                KlantId = cbUser.SelectedItem is User selectedUser ? selectedUser.Id : null,
                TypeInterventieId = cbTypeInterventies.SelectedItem is TypeInterventie selectedType ? selectedType.TypeInterventieId : 0,
                BedragExclBtw = decimal.TryParse(tbBedragExclBtw.Text, out decimal bedrag) ? bedrag : 0,
                Btw = decimal.TryParse(tbBtwPercentage.Text, out decimal btw) ? btw : 0
            };
            _context.Facturen.Add(newFactuur);
            try
            {
                _context.SaveChanges();
                MessageBox.Show("Factuur succesvol aangemaakt.", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
                configureUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij het aanmaken van de factuur: {ex.Message}", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationCommands.BrowseBack.Execute(null, this);
        }
    }
}
