using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastralWeb.Domain.Entities
{
    [Table("Document")]
    public class Document
    {
        [Key]
        public int Id { get; set; }

        public int ObjectId { get; set; }
        [ForeignKey("ObjectId")]
        public virtual RealEstateObject? RealEstateObject { get; set; }

        public int TypeId { get; set; }
        [ForeignKey("TypeId")]
        public virtual DocumentType? DocumentType { get; set; }

        [Required]
        [MaxLength(50)]
        public string DocumentNumber { get; set; } = string.Empty;

        public DateTime IssueDate { get; set; }
    }
}