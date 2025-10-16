namespace ps.data.ViewModels
{
    public class ResultViewModel : BaseViewModel
    {
        public int ResultId { get; set; }      

        public required string Score { get; set; }

        public required string Name { get; set; }
    }
}
