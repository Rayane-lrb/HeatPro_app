using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HeatPro_Models
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public DbSet<User> Klanten { get; set; }
        public DbSet<TypeInterventie> TypeInterventies { get; set; }
        public DbSet<Aanvraag> Aanvragen { get; set; }
        public DbSet<Factuur> Facturen { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=HeatPro_Db;Trusted_Connection=true;MultipleActiveResultSets=true";

            if (!optionsBuilder.IsConfigured)
            {
                try
                {
                    var config = new ConfigurationBuilder()
                                        .SetBasePath(AppContext.BaseDirectory)
                                        .AddJsonFile("appsettings.json", optional: true)
                                        .AddUserSecrets<User>(optional: true)
                                        .Build();

                    string con = config.GetConnectionString("ServerConnection");
                    if (!string.IsNullOrEmpty(con))
                        connectionString = con;
                }
                catch { }
            }

            optionsBuilder.UseSqlServer(connectionString);
        }

        public static async Task Seeder(AppDbContext appDbContext)
        {
            await User.Seeder();


            if (!appDbContext.TypeInterventies.Any())
            {
                appDbContext.TypeInterventies.AddRange(TypeInterventie.SeedingData());
                appDbContext.SaveChanges();
            }


            if (!appDbContext.Aanvragen.Any())
            {
                var klant = appDbContext.Users.OrderBy(k => k.Id).FirstOrDefault();
                var type = appDbContext.TypeInterventies.OrderBy(t => t.TypeInterventieId).FirstOrDefault();

                if (klant != null && type != null)
                {
                    var aanvragen = new List<Aanvraag>
                {
                    new Aanvraag
                    {
                        KlantId = klant.Id,
                        TypeInterventieId = type.TypeInterventieId,
                        Datum = DateTime.Now.AddDays(-10),
                        Opmerking = "Test aanvraag",
                        Deleted = DateTime.MaxValue
                    }
                };
                    appDbContext.Aanvragen.AddRange(aanvragen);
                    appDbContext.SaveChanges();
                }
            }

            if (!appDbContext.Facturen.Any())
            {
                var klant = appDbContext.Users.OrderBy(k => k.Id).FirstOrDefault();
                var type = appDbContext.TypeInterventies.OrderBy(t => t.TypeInterventieId).FirstOrDefault();
                if (klant != null && type != null)
                {
                    var facturen = new List<Factuur>
                {
                    new Factuur
                    {
                        KlantId = klant.Id,
                        TypeInterventieId = type.TypeInterventieId,
                        BedragExclBtw = 1000m,
                        Btw = 21m,
                        IsBetaald = false,
                        Deleted = DateTime.MaxValue
                    }
                };
                    appDbContext.Facturen.AddRange(facturen);
                    appDbContext.SaveChanges();
                }
            }
        }
    }
}