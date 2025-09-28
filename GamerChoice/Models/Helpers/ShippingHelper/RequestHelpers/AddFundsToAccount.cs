namespace Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers
{
    public class AddFundsToAccount
    {

        public class Fund
        {
            public int amount { get; set; }
            public string currency { get; set; }
        }

    }
}
