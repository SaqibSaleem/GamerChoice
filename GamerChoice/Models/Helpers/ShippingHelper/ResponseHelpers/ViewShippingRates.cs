namespace Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers
{
    public class ViewShippingRates
    {

        public class Rate
        {
            public string carrier { get; set; }
            public string service_type { get; set; }
            public string packaging_type { get; set; }
            public string estimated_delivery_days { get; set; }
            public string estimated_delivery_date { get; set; }
            public bool is_guaranteed_service { get; set; }
            public string trackable { get; set; }
            public bool is_return_label { get; set; }
            public bool is_customs_required { get; set; }
            public Shipment_Cost shipment_cost { get; set; }
        }

        public class Shipment_Cost
        {
            public int total_amount { get; set; }
            public string currency { get; set; }
            public Cost_Details[] cost_details { get; set; }
        }

        public class Cost_Details
        {
            public string fee_code { get; set; }
            public string fee_type { get; set; }
            public int amount { get; set; }
        }

    }
}
