namespace ps.domain.Filters
{
    public class ProductFilter : IFilter
    {
        public string? Code { get; set; }

        public int? CategoryId { get; set; }

        public bool? IsCompound { get; set; }

        public bool? IsActive { get; set; }       
    }
}
