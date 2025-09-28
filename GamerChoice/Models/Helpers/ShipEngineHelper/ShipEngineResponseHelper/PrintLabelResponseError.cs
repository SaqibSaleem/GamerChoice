using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper
{
    public class PrintLabelResponseError
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Error
        {
            public string error_source { get; set; }
            public string error_type { get; set; }
            public string error_code { get; set; }
            public string message { get; set; }
        }

        public class LabelErrorParent
        {
            public string request_id { get; set; }
            public List<Error> errors { get; set; }
        }


    }
}
