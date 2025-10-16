namespace ps.domain.Filters
{
    public class ResultFilter : IFilter
    {
        public int? DifficultyId { get; set; }

        public string? Score { get; set; }

        public string? Name { get; set; }

        public bool? IsActive { get; set; }
    }
}

