using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace HeatPro_Models
{
    public class Factuur
    {
        [Required]
        [Display(Name = "FactuurId")]
        public int FactuurId { get; set; }
        [Required]
        public string KlantId { get; set; }
        [ForeignKey("KlantId")]
        public User? Klant { get; set; }
        [Required]
        public int TypeInterventieId { get; set; }
        [ForeignKey("TypeInterventieId")]
        public TypeInterventie? TypeInterventie { get; set; }
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "BedragExclBtw")]
        public decimal BedragExclBtw { get; set; } = 0;
        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Display(Name = "Btw")]
        public decimal Btw { get; set; } = 0.21m;
        [Required]
        [Display(Name = "IsBetaald")]
        public bool IsBetaald { get; set; } = false;
        [Required]
        [Display(Name = "PrijsInclBtw")]
        public decimal PrijsInclBtw 
        { 
            get 
            {
                return BedragExclBtw + (BedragExclBtw * Btw / 100);
            }
        }
        [Required]
        [Display(Name = "Deleted")]
        public DateTime Deleted { get; set; } = DateTime.MaxValue; 
            
        public override string ToString()
        {
            return $"Factuur(FactuurId={FactuurId}, Klant={Klant}, TypeInterventie={TypeInterventie}, BedragExclBtw={BedragExclBtw}, Btw={Btw}, IsBetaald={IsBetaald}, PrijsInclBtw={PrijsInclBtw}, Deleted={Deleted})";
        }
        public static List<Factuur> SeedingData()
        {
            return new List<Factuur>();
        }
    }
}