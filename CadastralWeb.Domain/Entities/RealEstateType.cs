using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastralWeb.Domain.Entities
{
    [Table("RealEstateType")]
    public class RealEstateType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<RealEstateObject> RealEstateObjects { get; set; } = new List<RealEstateObject>();
    }
}