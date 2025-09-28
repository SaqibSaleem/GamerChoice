namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper
{
    public class VoidLabelResponse
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class VoidLabelResponseParent
        {
            public bool approved { get; set; }
            public string message { get; set; }
        }


    }
}
