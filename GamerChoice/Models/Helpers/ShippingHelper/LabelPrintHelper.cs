using Newtonsoft.Json;
using RestSharp;
using System;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.EbayOrderLabelPrintHelper;

namespace Sku_scanning_app.Models.Helpers.ShippingHelper
{
    public class LabelPrintHelper
    {
        // Print Label For EBay Order From ShipEngine Label Print API
        public ParentLabelPrint LabelPrint()
        {
            try
            {
                //var refreshToken = ConstantHelpers.eBay_Refresh_token;
                //eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
                //var RefreshTokenResponse = eBayAPIsHelperObj.RefreshEbayToken(refreshToken);
                //string token = RefreshTokenResponse.access_token;
                var GetPath = ConstantHelpers.ShipEngineLabelPrint;
                var client = new RestClient(GetPath);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/json");
                request.AddHeader("api-key", "TEST_nEUAClPuy2xJ0Wz0nTDvNPRaeZTvtASdeJPA082wThM");
                var body = @"{
" + "\n" +
                @"  ""shipment"": {
" + "\n" +
                @"    ""service_code"": ""ups_ground"",
" + "\n" +
                @"    ""ship_to"": {
" + "\n" +
                @"      ""name"": ""Jane Doe"",
" + "\n" +
                @"      ""address_line1"": ""525 S Winchester Blvd"",
" + "\n" +
                @"      ""city_locality"": ""San Jose"",
" + "\n" +
                @"      ""state_province"": ""CA"",
" + "\n" +
                @"      ""postal_code"": ""95128"",
" + "\n" +
                @"      ""country_code"": ""US"",
" + "\n" +
                @"      ""address_residential_indicator"": ""yes""
" + "\n" +
                @"    },
" + "\n" +
                @"    ""ship_from"": {
" + "\n" +
                @"      ""name"": ""John Doe"",
" + "\n" +
                @"      ""company_name"": ""Example Corp"",
" + "\n" +
                @"      ""phone"": ""555-555-5555"",
" + "\n" +
                @"      ""address_line1"": ""4009 Marathon Blvd"",
" + "\n" +
                @"      ""city_locality"": ""Austin"",
" + "\n" +
                @"      ""state_province"": ""TX"",
" + "\n" +
                @"      ""postal_code"": ""78756"",
" + "\n" +
                @"      ""country_code"": ""US"",
" + "\n" +
                @"      ""address_residential_indicator"": ""no""
" + "\n" +
                @"    },
" + "\n" +
                @"    ""packages"": [
" + "\n" +
                @"      {
" + "\n" +
                @"        ""weight"": {
" + "\n" +
                @"          ""value"": 20,
" + "\n" +
                @"          ""unit"": ""ounce""
" + "\n" +
                @"        },
" + "\n" +
                @"        ""dimensions"": {
" + "\n" +
                @"          ""height"": 6,
" + "\n" +
                @"          ""width"": 12,
" + "\n" +
                @"          ""length"": 24,
" + "\n" +
                @"          ""unit"": ""inch""
" + "\n" +
                @"        }
" + "\n" +
                @"      }
" + "\n" +
                @"    ]
" + "\n" +
                @"  }
" + "\n" +
                @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
                var x = response.Content;
                var outputResult = JsonConvert.DeserializeObject<ParentLabelPrint>(x);
                return outputResult;
            }
            catch (Exception ex)
            {
                var error = ex;
                return null;

            }

        }
    }
}
