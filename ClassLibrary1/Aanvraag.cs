using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeatPro_Models
{
    public class Aanvraag
    {
        [Key]
        [Required]
        [Display(Name = "AanvraagId")]
        public int AanvraagId { get; set; }
        public string KlantId { get; set; }

        [ForeignKey("KlantId")]
        public User? Klant { get; set; }

        public int TypeInterventieId { get; set; }

        [ForeignKey("TypeInterventieId")]
        public TypeInterventie? TypeInterventie { get; set; }
        [Required]
        [Display(Name = "Datum")]
        public DateTime Datum { get; set; } = DateTime.Now;
        [Required]
        [Display(Name = "Opmerking")]
        public string Opmerking { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Deleted")]
        public DateTime Deleted { get; set; } = DateTime.MaxValue;
        public override string ToString()
        {
            return $"{AanvraagId} {KlantId} {TypeInterventie} {Datum} {Opmerking}";
        }
        public static List<Aanvraag> SeedingData()
        {
            return new List<Aanvraag>();
        }
    }
}
