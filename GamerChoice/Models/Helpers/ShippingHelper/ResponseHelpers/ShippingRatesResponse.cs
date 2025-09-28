using System;
using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers
{
    public class ShippingRatesResponse
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class CostDetail
        {
            public string fee_code { get; set; }
            public string fee_type { get; set; }
            public double amount { get; set; }
        }

        public class ShipmentCost
        {
            public double total_amount { get; set; }
            public string currency { get; set; }
            public List<CostDetail> cost_details { get; set; }
        }

        public class ShippingRates
        {
            public string carrier { get; set; }
            public string service_type { get; set; }
            public string packaging_type { get; set; }
            public string estimated_delivery_days { get; set; }
            public DateTime estimated_delivery_date { get; set; }
            public bool is_guaranteed_service { get; set; }
            public string trackable { get; set; }
            public bool is_return_label { get; set; }
            public bool is_customs_required { get; set; }
            public ShipmentCost shipment_cost { get; set; }
        }


    }
}
