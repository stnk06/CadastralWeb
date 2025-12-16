using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace CadastralWeb.Domain.Entities
{
    [Table("RealEstateObject")]
    public class RealEstateObject
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string CadastralNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Address { get; set; } = string.Empty;

        public int RegionId { get; set; }
        [ForeignKey("RegionId")]
        public virtual Region? Region { get; set; }

        public int TypeId { get; set; }
        [ForeignKey("TypeId")]
        public virtual RealEstateType? RealEstateType { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalArea { get; set; }

        public int? ConstructionYear { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal? PhysicalWear { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        public virtual ICollection<Valuation> Valuations { get; set; } = new List<Valuation>();
    }
}