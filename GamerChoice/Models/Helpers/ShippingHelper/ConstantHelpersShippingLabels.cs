using Newtonsoft.Json;
using RestSharp;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers.RefreshTokenResponce;

namespace Sku_scanning_app.Models.Helpers.ShippingHelper
{
    public class ConstantHelpersShippingLabels
    {
        public static string ClientId = "Client Id";
        public static string ClientSecret = "Client Secret";
        public static string AutherizationCode = "xqtJu0ORvs6vSO6n";
        public static string RedirectUrl = "https://localhost:44349";
        public static string token = "Client Token";
        public static string Refresh_Token = "Client Token";
        // ShipEngine
        public static string TestAPIKey = "TestAPIKey";
        public static string ProductionKey = "Your ProductionKey";
        public static string USPS = "se-2181513";
        public static string UPS = "se-2181520";
    }
}
