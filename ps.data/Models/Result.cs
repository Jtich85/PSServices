using System.ComponentModel.DataAnnotations;

namespace ps.data.Models
{
    /// <summary>
    /// Entity of Results for save results
    /// </summary>
    public class Result : BaseEntity
    {
        [Key]
        public int ResultId { get; set; }     

        public required string Score { get; set; }

        public required string Name { get; set; }           
    }
}
