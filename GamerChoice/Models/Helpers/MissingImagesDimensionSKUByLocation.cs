namespace Sku_scanning_app.Models.Helpers
{
    public class MissingImagesDimensionSKUByLocation
    {
        public string SKU { get; set; }
        public string ProductName { get; set; }
        public string Location { get; set; }
        public int Quantity { get; set; }
        public string SkuTitleDimension { get; set; }
        public string SkuTitleImages { get; set; }
    }
    public class MissingImagesDimensionLocation
    {
        public string Location { get; set; }
    }
}
