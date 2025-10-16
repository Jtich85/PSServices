namespace ps.data.ViewModels
{
    public class ProductViewModel : BaseViewModel
    {
        public int ProductId { get; set; }

        public required string Code { get; set; }

        public required int CategoryId { get; set; }

        public bool IsCompound { get; set; }

        public required string UrlImage { get; set; }
    }
}
