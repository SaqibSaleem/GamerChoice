using System;
namespace Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers
{
    public class RefreshTokenResponce
    {
        public class Refresh_Token
        {
            public string access_token { get; set; }
            public string scope { get; set; }
            public int expires_in { get; set; }
            public string token_type { get; set; }
        }
    }
}
