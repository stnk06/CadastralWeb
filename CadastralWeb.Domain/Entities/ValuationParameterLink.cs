using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastralWeb.Domain.Entities
{
    [Table("ValuationParameterLink")]
    public class ValuationParameterLink
    {
        public int ValuationId { get; set; }
        [ForeignKey("ValuationId")]
        public virtual Valuation? Valuation { get; set; }

        public int ParameterId { get; set; }
        [ForeignKey("ParameterId")]
        public virtual ValuationParameter? ValuationParameter { get; set; }

        [MaxLength(255)]
        public string? ParameterValue { get; set; }
    }
}