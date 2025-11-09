using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeatPro_Models
{
    public class OnderhoudsHerinerring
    {
        [Key]
        [Required]
        [Display(Name = "OnderhoudsHerinerringId")]
        public int OnderhoudsHerinerringId { get; set; }
        [Required]
        public string KlantId { get; set; }
        [ForeignKey("KlantId")]
        public User? Klant { get; set; }
        [Required]
        [Display(Name = "Datum")]
        public DateTime Datum { get; set; } = DateTime.MaxValue;
        [Required]
        [Display(Name = "Opmerking")]
        public string Opmerking { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Deleted")]
        public DateTime Deleted { get; set; } = DateTime.MaxValue;
            
        public override string ToString()
        {
            return $"OnderhoudsHerinerringId:{OnderhoudsHerinerringId}, {Klant} {Datum} {Opmerking}";
        }

    }
}
