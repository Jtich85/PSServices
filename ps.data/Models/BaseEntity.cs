namespace ps.data.Models
{
    /// <summary>
    /// Entity with default properties
    /// </summary>
    public class BaseEntity
    {
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
