namespace Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers
{
    public class GetCurrentBalance
    {

        public class Balance
        {
            public double amount_available { get; set; }
            public double max_balance_amount_allowed { get; set; }
            public string currency { get; set; }
        }



    }
}
