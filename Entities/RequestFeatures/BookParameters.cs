namespace Entities.RequestFeatures
{
    public class BookParameters : RequestParameters
	{
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public bool ValidPriceRange =>
            !MinPrice.HasValue ||
            !MaxPrice.HasValue ||
            MinPrice.Value <= MaxPrice.Value;

        public string? SearchTerm { get; set; }

        public BookParameters()
        {
            OrderBy = "id";
        }
    }
}
