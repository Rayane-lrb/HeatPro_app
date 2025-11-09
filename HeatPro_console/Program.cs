using HeatPro_Models;
using Microsoft.EntityFrameworkCore;

await using var context = new AppDbContext();

// Ensure database schema is up to date and run your seeders
context.Database.Migrate();
await AppDbContext.Seeder(context);

// Then query active users
var users = context.Users.Where(k => k.Deleted > DateTime.Now).ToList();
foreach (var user in users)
{
    Console.WriteLine(user);
}
var TypeInterventies = context.TypeInterventies.Where(TI => TI.Deleted > DateTime.Now).ToList();
foreach (var typeInterventie in TypeInterventies)
{ Console.WriteLine(typeInterventie); }

var Aanvragen = context.Aanvragen.Where(TI => TI.Deleted > DateTime.Now).ToList();
foreach (var aanvraag in Aanvragen)
{ Console.WriteLine(aanvraag); }


var Facturen = context.Facturen.Where(F => F.Deleted > DateTime.Now).ToList();
foreach (var factuur in Facturen)
{ Console.WriteLine(factuur); }