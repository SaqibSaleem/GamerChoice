using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper
{
    public class CreateManifestRequest
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public string label_ids { get; set; }
        public string Order_Id { get; set; }


    }
   
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class LineItem
        {
            public string lineItemId { get; set; }
            public string quantity { get; set; }
        }

        public class UploadTrackingNoHelper
    {
            public List<LineItem> lineItems { get; set; }
            public string shippedDate { get; set; }
            public string shippingCarrierCode { get; set; }
            public string trackingNumber { get; set; }
        }


    

}
