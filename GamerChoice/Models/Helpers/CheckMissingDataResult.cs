namespace Sku_scanning_app.Models.Helpers
{
    public class CheckMissingDataResult
    {
        public string ItemId { get; set; }
        public string LogId { get; set; }
        public string FieldValues { get; set; }
        public string FinalPrice { get; set; }
        public string Images { get; set; }
        public string SkuTitle { get; set; }
    }
}
