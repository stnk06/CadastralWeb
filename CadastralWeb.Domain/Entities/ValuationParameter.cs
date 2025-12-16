using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastralWeb.Domain.Entities
{
    [Table("ValuationParameter")]
    public class ValuationParameter
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string DataType { get; set; } = "String";

        public virtual ICollection<ValuationParameterLink> ValuationLinks { get; set; } = new List<ValuationParameterLink>();
    }
}