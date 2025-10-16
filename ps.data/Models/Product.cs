using System.ComponentModel.DataAnnotations;

namespace ps.data.Models
{
    /// <summary>
    /// Entity of Product for save products
    /// </summary>
    public class Product : BaseEntity
    {
        [Key]
        public int ProductId { get; set; }

        public required string Code { get; set; }

        public required int CategoryId { get; set; }

        public required bool IsCompound { get; set; }

        public required string UrlImage { get; set; }
    }
}
