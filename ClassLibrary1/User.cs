using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeatPro_Models
{
    public class User : IdentityUser
    {
        [Required]
        [Display(Name = "Voornaam")]
        public string Voornaam { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Achternaam")]
        public string Achternaam { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Straatnaam")]
        public string Straatnaam { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Huisnummer")]
        public int Huisnummer { get; set; } = 0;
        [Required]
        [Display(Name = "Postcode")]
        public string Postcode { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Stad")]
        public string Stad { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Telefoonnummer")]
        public string Telefoonnummer { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Email")]
        public string E_mail { get; set; } = string.Empty;
        [Required]
        [Display(Name = "LaatsteOnderhoud")]
        public DateTime LaatsteOnderhoud { get; set; } = DateTime.MinValue;
        [Required]
        [Display(Name = "Deleted")]
        public DateTime Deleted { get; set; } = DateTime.MaxValue;

        public static User dummy = new User
        {
            Voornaam = "Dummy",
            Achternaam = "Klant",
            UserName = "Dummy",
            NormalizedUserName = "DUMMY",
            Straatnaam = "DummyStraat",
            Huisnummer = 1,
            Postcode = "0000AA",
            Stad = "DummyStad",
            Telefoonnummer = "0000000000",
            E_mail = "DummyHeatPro@gmail.com",
            LaatsteOnderhoud = DateTime.MaxValue,
            Deleted = DateTime.MaxValue,
            LockoutEnabled = true,
            LockoutEnd = DateTimeOffset.MaxValue
        };
        public override string ToString()
        {
            return $"{Voornaam} {Achternaam}, Adres: {Straatnaam} {Huisnummer} {Postcode} {Stad}, Telefoonnummer:{Telefoonnummer} E_mail:{E_mail}, LaatsteOnderhoud={LaatsteOnderhoud}";
        }
        public static async Task Seeder()
        {
            AppDbContext context = new AppDbContext();

            if (!context.Roles.Any())
            {
                
                context.Roles.AddRange(new List<IdentityRole>
                {
                new IdentityRole { Name = "Klant", NormalizedName = "KLANT" },
                new IdentityRole { Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Name = "SystemAdmin", NormalizedName = "SYSTEMADMIN" } 
                }
                );
                context.SaveChanges();
            }

            if (!context.Users.Any())
            {
                context.Add(dummy);
                context.SaveChanges();
                User Admin = new User
                {
                    Voornaam = "Admin",
                    Achternaam = "User",
                    UserName = "Admin",
                    NormalizedUserName = "ADMIN",
                    Straatnaam = "AdminStraat",
                    Huisnummer = 1,
                    Postcode = "1111AA",
                    Stad = "AdminStad",
                    Telefoonnummer = "1111111111",
                    E_mail = "Admin@gmail.com",
                    EmailConfirmed = true,
                    LaatsteOnderhoud = DateTime.MaxValue,
                    Deleted = DateTime.MaxValue
                };
                User user = new User
                {
                    Voornaam = "Klant",
                    Achternaam = "User",
                    UserName = "Klant",
                    NormalizedUserName = "KLANT",
                    Straatnaam = "KlantStraat",
                    Huisnummer = 2,
                    Postcode = "2222AA",
                    Stad = "KlantStad",
                    Telefoonnummer = "2222222222",
                    E_mail = "Klant@gmail.com",
                    EmailConfirmed = true,
                    LaatsteOnderhoud = DateTime.MaxValue,
                    Deleted = DateTime.MaxValue
                };
                User user2 = new User
                {
                    Voornaam = "Test",
                    Achternaam = "User2",
                    UserName = "TestUser2",
                    NormalizedUserName = "TESTUSER2",
                    Straatnaam = "TestStraat",
                    Huisnummer = 3,
                    Postcode = "3333AA",
                    Stad = "TestStad",
                    Telefoonnummer = "3333333333",
                    E_mail = "User2@gmail.com",
                    EmailConfirmed = true,
                    LaatsteOnderhoud = DateTime.MaxValue,
                    Deleted = DateTime.MaxValue
                };
                UserManager<User> userManager = new UserManager<User>(new UserStore<User>(context), null, new PasswordHasher<User>(), null, null, null, null, null, null);
                await userManager.CreateAsync(Admin, "Admin123!");
                    await userManager.CreateAsync(user, "Klant123");
                    await userManager.CreateAsync(user2, "Test123!");
                    
                    await userManager.AddToRoleAsync(Admin, "Admin");
                    await userManager.AddToRoleAsync(user, "Klant");
                    await userManager.AddToRoleAsync(user2, "Klant");
                    await userManager.AddToRoleAsync(dummy, "Klant");
            }
            User.dummy = await context.Users.FirstOrDefaultAsync(u => u.UserName == "Dummy");
        }
    }
}
