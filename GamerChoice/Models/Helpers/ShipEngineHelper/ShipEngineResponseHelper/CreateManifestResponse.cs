using System;
using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper
{
    public class CreateManifestResponse
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class ManifestDownload
        {
            public string href { get; set; }
        }

        public class Manifest
        {
            public string manifest_id { get; set; }
            public string form_id { get; set; }
            public DateTime created_at { get; set; }
            public DateTime ship_date { get; set; }
            public int shipments { get; set; }
            public List<string> label_ids { get; set; }
            public object warehouse_id { get; set; }
            public string submission_id { get; set; }
            public string carrier_id { get; set; }
            public ManifestDownload manifest_download { get; set; }
        }

        public class CreateManifestResponseParent
        {
            public List<Manifest> manifests { get; set; }
            public string request_id { get; set; }
            public List<object> errors { get; set; }
            public List<object> manifest_requests { get; set; }
            public string manifest_id { get; set; }
            public string form_id { get; set; }
            public DateTime created_at { get; set; }
            public DateTime ship_date { get; set; }
            public int shipments { get; set; }
            public List<string> label_ids { get; set; }
            public object warehouse_id { get; set; }
            public string submission_id { get; set; }
            public string carrier_id { get; set; }
            public ManifestDownload manifest_download { get; set; }
        }


    }
}
