using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeatPro_Models
{
    public class TypeInterventie
    {
        public static TypeInterventie Dummy = new TypeInterventie() {Omschrijving = "Onbekend", Prijs = 0, Deleted = DateTime.MaxValue };
        [Required]
        [Display(Name = "TypeInterventieId")]
        public int TypeInterventieId { get; set; }
        [Required]
        [Display(Name = "Omschrijving")]
        public string Omschrijving { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Prijs")]
        public int Prijs { get; set; } = 0;
        [Required]
        [Display(Name = "Duur")]
        public TimeSpan Duur { get; set; } = TimeSpan.Zero;
        [Required]
        [Display(Name = "Deleted")]
        public DateTime Deleted { get; set; } = DateTime.MaxValue;
        public override string ToString()
        {
            return $"{Omschrijving}";
        }
        public static List<TypeInterventie> SeedingData()
        {
            var list = new List<TypeInterventie>();
            list.AddRange(
                new TypeInterventie { Omschrijving = "Standaard Onderhoud", Prijs = 100, Duur = TimeSpan.FromHours(2), Deleted = DateTime.MaxValue },
                new TypeInterventie { Omschrijving = "Spoed Reparatie", Prijs = 200, Duur = TimeSpan.FromHours(3), Deleted = DateTime.MaxValue }
                );
            return list;
        }

    }
}