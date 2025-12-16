using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastralWeb.Domain.Entities
{
    [Table("Valuation")]
    public class Valuation
    {
        [Key]
        public int Id { get; set; }

        public int ObjectId { get; set; }
        [ForeignKey("ObjectId")]
        public virtual RealEstateObject? RealEstateObject { get; set; }

        public DateTime ValuationDate { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal CadastralValue { get; set; }

        [Required]
        [MaxLength(100)]
        public string ValuationMethod { get; set; } = string.Empty;

        public virtual ICollection<ValuationParameterLink> ParameterLinks { get; set; } = new List<ValuationParameterLink>();
    }
}