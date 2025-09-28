namespace Sku_scanning_app.Models.Helpers
{
    public class DecreasePriceHelper
    {

    }
    public class DecreasePriceFilter
    {
        public int DaysNo { get; set; }
        public double Percentage { get; set; }
        public double FloorPrice { get; set; }
        public int Length { get; set; }
        public int PageNo { get; set; }
        public string SearchValue { get; set; }
        public string PriceType { get; set; }
        public string Index { get; set; }
        public string Value { get; set; }
        public bool IsChecked { get; set; } = false;
        public string StoreName { get; set; }
        public double? MinPrice { get; set; }
        public double? MaxPrice { get; set; }
    }
}
