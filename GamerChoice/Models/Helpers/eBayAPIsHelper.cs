using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RestSharp;
using Sku_scanning_app.Data;
using Sku_scanning_app.Enums;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetItemPrice;
using Sku_scanning_app.Models.Helpers.EbayMappingHelper;
using Sku_scanning_app.Models.Helpers.EBaySaleOrderHelpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Xml2CSharp;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.AddFixedPriceItemHelper;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.AddListingItemResponse;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.APIUpdateQuantity;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.EbayGetCancelOrderHelper;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.EbayGetOrdersHelper;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.EndItemByID;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetCategorySpecificsTaxonomyResult;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetItemByID;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetItemConditionByCategoryIdResponse;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetMultipleItems;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetMyEbaySellings;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetSellerListingResponse;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.RelistItemResponseModel;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.UnshipedItemHelper;
using static Sku_scanning_app.Models.Helpers.ImagesJson;
using static Sku_scanning_app.Models.Helpers.LogsHelper;
using static Sku_scanning_app.Models.Helpers.TaxonomyItemSpecificsResponse;

//using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.findItemsByProductHelper;

namespace Sku_scanning_app.Models.Helpers
{

    public class eBayAPIsHelper
    {
        readonly string env = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("environmentSettings")["environment"];
        string consString = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
        ConstantHelpers constantHelpers = new ConstantHelpers();
        public object getEbayToken(string code)
        {
            var client = new RestClient("https://api.ebay.com/identity/v1/oauth2/token");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", "");
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddHeader("Cookie", "s=CgAD4ACBhMMCaYTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjGKrp6r; ebay=%5Esbf%3D%23000000%5E; dp1=bu1p/QEBfX0BAX19AQA**64f1d61d^bl/PK64f1d61d^; nonsession=CgADKACBk8dYdYTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjEAywABYS92JTKa+Tjg; ak_bmsc=E4F07C93412ED278DC466324FD8E3CB1~000000000000000000000000000000~YAAQzQA9FwhjnbF6AQAA5QtKoQy/hLTfNqoPRGzaNpKJbnjnzdfJpiMdrl5PvhXJ46FhJTgTfI7M7G/AvyzogFNx4bgdvmLUaewqVH1+Q22Ob4XxJY1f2U3zp67pYlsBn19Xn+S9mlUZtsijQpqEPYfZQWaxNYcFGcjijnlWKz3bDJLpp7w2+KNRQq9EqSb12a8/A5OJl1JUI9JZ+onNgRN4qpDBDmVB5MrnJZZiqOWidF8xTxnHFh4NO4nCLVxyMliw/oZL/e0nOm8zNl9jrsKZ5YmckT4Rpt+JQxahn+g6Cb8B0WPIYFDq9FfdeqwKT61gMuYYz8kkSc87sPcFNFx+QvzC9N7rho1UU3+F30SRSasJdU0CrVI=");
            request.AddParameter("grant_type", "authorization_code");
            request.AddParameter("code", "");
            request.AddParameter("redirect_uri", "https://quickcopypaste.com");
            request.AddParameter("ContentType", "application/x-www-form-urlencoded");
            IRestResponse response = client.Execute(request);
            var AccesTokenResponseObj = JsonConvert.DeserializeObject<TokenResponse>(response.Content);
            return AccesTokenResponseObj;
        }

        [Obsolete]
        public RefreshTokenResponse RefreshEbayToken(string refresh_token)
        {
            var client = new RestClient("https://api.ebay.com/identity/v1/oauth2/token");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", "");
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddHeader("Cookie", "ak_bmsc=E4F07C93412ED278DC466324FD8E3CB1~000000000000000000000000000000~YAAQzQA9FwhjnbF6AQAA5QtKoQy/hLTfNqoPRGzaNpKJbnjnzdfJpiMdrl5PvhXJ46FhJTgTfI7M7G/AvyzogFNx4bgdvmLUaewqVH1+Q22Ob4XxJY1f2U3zp67pYlsBn19Xn+S9mlUZtsijQpqEPYfZQWaxNYcFGcjijnlWKz3bDJLpp7w2+KNRQq9EqSb12a8/A5OJl1JUI9JZ+onNgRN4qpDBDmVB5MrnJZZiqOWidF8xTxnHFh4NO4nCLVxyMliw/oZL/e0nOm8zNl9jrsKZ5YmckT4Rpt+JQxahn+g6Cb8B0WPIYFDq9FfdeqwKT61gMuYYz8kkSc87sPcFNFx+QvzC9N7rho1UU3+F30SRSasJdU0CrVI=; cid=UvKeeMXXe1WVjoFG%23953514292; __uzma=97e2a828-3b81-4ff5-8933-d48fa157edc2; __uzmb=1630498608; __uzmc=259131056158; __uzmd=1630498608; __uzme=3221; __uzmf=7f3000366ed33d-cccb-42fd-9543-ca094851a87ab1b8a13e166e5a3c10; bm_sv=12D33EFAD9F44DCC26F9602C00D63FAD~Ftrwuum/c6/JOu4lfNFgEWvCbUARyUWZ+eCqmfQuZteYF9X9U35FbR6mWczXV/4k97LugSw7fK9CmUhXe8dpYPvqqlLOxJFuPowI0UZZxBmBr1PeegA12epZ2twZz7y2G1yMQQWxa/trAN/GiTW+VA==; ebay=%5Ejs%3D1%5Esbf%3D%23%5E; dp1=bpbf/%23200000000000000000000000000046310a4e9^tzo/1a4612f7f79^u1p/QEBfX0BAX19AQA**64f1d869^bl/PK64f1d869^; s=CgAD4ACBhMMLpYTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjH4X40P; nonsession=CgADKACBk8dhpYTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjEAywABYS94cTbFPsOS");
            request.AddParameter("grant_type", "refresh_token");
            request.AddParameter("refresh_token", refresh_token);
            IRestResponse response = client.Execute(request);
            var AccesTokenResponseObj = JsonConvert.DeserializeObject<RefreshTokenResponse>(response.Content);
            return AccesTokenResponseObj;
        }

        /// <summary>
        /// Get Access Token from Ebay
        /// </summary>
        /// <param name="ebayStores"></param>
        /// <returns>RefreshTokenResponse</returns>
        public RefreshTokenResponse RefreshAccessToken(EbayStores ebayStores)
        {
            var client = new RestClient("https://api.ebay.com/identity/v1/oauth2/token")
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", "Basic " + ebayStores.encodedCredentials);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("grant_type", "refresh_token");
            request.AddParameter("refresh_token", ebayStores.RefreshToken);
            IRestResponse response = client.Execute(request);
            var AccesTokenResponseObj = JsonConvert.DeserializeObject<RefreshTokenResponse>(response.Content);
            return AccesTokenResponseObj;
        }

        #region Client Alerts
        /// <summary>
        /// Get Client Alerts Auth Token
        /// </summary>
        /// <param name="ebayStores"></param>
        /// <returns>GetClientAlertsAuthTokenResponse</returns>
        public GetClientAlertsAuthTokenResponse GetClientAlertsAuthTokenRequest(EbayStores ebayStores)
        {
            var client = new RestClient("https://api.ebay.com/ws/api.dll")
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("X-EBAY-API-SITEID", "0");
            request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
            request.AddHeader("X-EBAY-API-CALL-NAME", "GetClientAlertsAuthToken");
            request.AddHeader("Content-Type", "application/xml");
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**66040bcd^bl/US66040bcd^; nonsession=CgADKACBmBAvNODc5YTcxMGMxN2YwYWJlMzU3MTY4MDVhZmZmZmQ2OWNPBTUE");
            var body = @"<?xml version=""1.0"" encoding=""utf-8""?>
" + "\n" +
            @"<GetClientAlertsAuthTokenRequest xmlns=""urn:ebay:apis:eBLBaseComponents"">
" + "\n" +
            @"  <RequesterCredentials>
" + "\n" +
            @"    <eBayAuthToken>" + ebayStores.eBayAuthToken + @"</eBayAuthToken>
" + "\n" +
            @"  </RequesterCredentials>
" + "\n" +
            @"  <ErrorLanguage>en_US</ErrorLanguage>
" + "\n" +
            @"  <WarningLevel>High</WarningLevel>
" + "\n" +
            @"</GetClientAlertsAuthTokenRequest>";
            request.AddParameter("application/xml", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            XmlSerializer serializer = new XmlSerializer(typeof(GetClientAlertsAuthTokenResponse));
            StringReader stringReader = new StringReader(response.Content);
            var outputResult = (GetClientAlertsAuthTokenResponse)serializer.Deserialize(stringReader);
            return outputResult;
        }

        /// <summary>
        /// Get Client Alerts Session
        /// </summary>
        /// <param name="ebayStore"></param>
        /// <returns>ClientAlertsLoginResponse</returns>
        public ClientAlertsLoginResponse ClientAlertsLoginRequest(EbayStores ebayStore)
        {
            RestClient client = new RestClient("https://clientalerts.ebay.com/ws/ecasvc/ClientAlerts?version=1173&appid=" + ebayStore.ClientID + "&callname=Login&ClientAlertsAuthToken=" + ebayStore.ClientAlertsAuthToken)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.GET);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**66040bcd^bl/US66040bcd^; nonsession=CgADKACBmBAvNODc5YTcxMGMxN2YwYWJlMzU3MTY4MDVhZmZmZmQ2OWNPBTUE");
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
            var ClientAlertsLoginResponseObj = JsonConvert.DeserializeObject<ClientAlertsLoginResponse>(response.Content);
            return ClientAlertsLoginResponseObj;
        }

        /// <summary>
        /// Get User Alerts
        /// </summary>
        /// <param name="ebayStore"></param>
        /// <returns>GetUserAlertResponse</returns>
        public GetUserAlertResponse GetUserAlertsRequest(EbayStores ebayStore)
        {
            RestClient client = new RestClient("http://clientalerts.ebay.com/ws/ecasvc/ClientAlerts?callname=GetUserAlerts&SessionID=" + ebayStore.SessionID + "&SessionData=" + ebayStore.SessionData)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.GET);
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
            var GetUserAlertResponseObj = JsonConvert.DeserializeObject<GetUserAlertResponse>(response.Content);
            return GetUserAlertResponseObj;
        }
        #endregion

        public string GetEbayAccessToken(ApplicationDbContext dbContext)
        {
            var token = dbContext.eBayToken.FirstOrDefault();
            string ebayAccessToken = null;
            if (token.TokenUpdateTime.Value.AddSeconds(7200) > DateTime.Now) // token is only valid for 7200 seconds(2 hours)
            {
                ebayAccessToken = token.token;
            }
            else // if token is not valid then refresh token 
            {
                var RefreshToken = RefreshEbayToken(token.refreshToken);
                if (RefreshToken != null && RefreshToken.access_token != null)
                {
                    ebayAccessToken = RefreshToken.access_token;
                    token.token = RefreshToken.access_token;
                    token.TokenUpdateTime = DateTime.Now;
                    dbContext.SaveChanges();
                }
            }
            return ebayAccessToken;
        }

        public GetItemResponse getItemById(string token, string ItemId)
        {
            var client = new RestClient("https://api.ebay.com/ws/api.dll");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("X-EBAY-API-SITEID", "0");
            request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
            request.AddHeader("X-EBAY-API-CALL-NAME", "GetItem");
            request.AddHeader("X-EBAY-API-IAF-TOKEN", token);
            request.AddHeader("Content-Type", "application/xml");
            request.AddHeader("Cookie", "ebay=%5Esbf%3D%23%5E; dp1=bu1p/QEBfX0BAX19AQA**64f1d4f5^");
            request.AddParameter("application/xml", "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<GetItemRequest xmlns=\"urn:ebay:apis:eBLBaseComponents\">    \r\n\t<ErrorLanguage>en_US</ErrorLanguage>\r\n\t<WarningLevel>High</WarningLevel>\r\n      <!--Enter an ItemID-->\r\n  <ItemID>" + ItemId + "</ItemID>\r\n</GetItemRequest>\r\n", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);


            var ResponseString = response.Content;
            XmlSerializer serializer = new XmlSerializer(typeof(GetItemResponse));
            StringReader str_rdr = new StringReader(ResponseString);
            GetItemResponse outputResult = (GetItemResponse)serializer.Deserialize(str_rdr);
            var x = 0;
            return outputResult;
        }

        public EndItemResponse EndItemById(string token, string ItemId, EndReasonCodeType endingReason)
        {
            var client = new RestClient("https://api.ebay.com/ws/api.dll");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("X-EBAY-API-SITEID", "0");
            request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
            request.AddHeader("X-EBAY-API-CALL-NAME", "EndItem");
            //request.AddHeader("X-EBAY-API-IAF-TOKEN", "v^1.1#i^1#I^3#f^0#p^3#r^0#t^H4sIAAAAAAAAAOVYfWwcxRX3+QulwUTiM4UIjg0IKdHezX7c3d4Sn3KxHXwJjg/f4QSrxMzOzt4N3ts9dmZtHwVkWRQawR9UooHwGQxp+QspEhERISRUahW1VIW2ErSKKAQqhaIIAYKqKITOnp3L2VWT2BepJ9X/WPvmff3ee/PuvQFTncvWPNT/0D+7Qhe17p4CU62hkLQcLOvsWHtJW+vVHS2gjiG0e+qGqfbptuPrKCzZZX0I07LrUByeLNkO1avEbsH3HN2FlFDdgSVMdYb0XHrgVl2OAL3sucxFri2EM73dApZlSTHjSDU11VCSnOicVpl3uwUTKhoCcc0wFTNhqjI/p9THGYcy6LBuQQayJIKkCKS8JOuSpCtKRE5qI0J4GHuUuA5niQAhVfVWr8p6da6e3VNIKfYYVyKkMumNucF0prdvS35dtE5Xai4MOQaZT+d/9bgmDg9D28dnN0Or3HrORwhTKkRTsxbmK9XTp51ZgvvVSMdlw8KmErdiyLAky7ggodzoeiXIzu5HQCGmaFVZdewwwirniiiPhnE3RmzuawtXkekNB/9u86FNLIK9bqFvQ/qO23N9Q0I4l8167jgxsRkglUA8FktIMlCFVIGLeNQiHmWo6BKE54zNapwL9QJrPa5jkiBwNLzFZRsw9xwvjA+oiw9nGnQGvbTFAq/q+dRaHKWRILGzmfRZ0Qlyi0s8GOHq57mzcLoszhTChSoMHJNVJRFLqCCeTMpaYn5hBHd9acWRCvKTzmajgS/YgBWxBL0xzMo2RFhEPLw+zw0xdSVmyYpmYdGMJy1RTVqWaMTMuChZGAOMDQMltf+3GmHMI4bPcK1OFh5UgXYLOeSWcda1CaoIC1mqvWeuKiZpt1BkrKxHoxMTE5EJJeJ6hagMgBTdNnBrDhVxCQo1XnJuZpFU6wNhLkWJzipl7s0kLz9u3CkIKcUzs9BjlRy2bU44XbzzfEstpP4XkD024RHIcxPNhbHfpQybDUGz3QJxBjAruub/Hltw1+vxBRcn09sQvnS5nCmVfAYNG2eaAOK8Ek1qshxvCF7Q1nQCLZ25Y9hpvgod6ts41JfrH80Pbu7b0hDSHEYeZs2FblLenDcQHR4fK227V9lUMW/J4rsdM03TI9uyvjOpbbXg1hIeywxo3Q2BHyiQJqtdGcQTqqJpCQDAkko4uOs1fH0Fv9kAAiOJNGQZUsIAUDJMK4GgyscTyzIVFFeSDXelJsOb6fUwLOWxmMeUcUpOzA71ikhVNUmLxxNiks9IpoXVhnDTYFpoLtyBPOUKYJlEgm4aQW4p6kI+FAek0arH4fNhilI+aURmR0yuOcLDabqOXVmK8CJkiDPOZxPXqyzFYE14ETIQIdd32GLMBXd9gfgiDFq+bRHbDobQpWCsE18MSgfaFUYQXZJJ4gQVRxchUoaVKkCT0HJwX85LktP45oBwhG8V1bV2kc7W5B2X8X0FwWChiFDfoMgj5epOd4H01BxrqH142CQe34FGfY80VxeZ7Z6jeYyKjmu74oJuKk4W/HuchrAHIW+WOb0eeTady20dHKpN6e3TrTctCWAvHm+238SYBlU5njDFhKopoqookgiBpYlqUk1ohqLGFIQaSiqBTTbRSnEFqMFaop0vrgWEuveC/3guis5/sk21VP+k6dA+MB3a2xoKgSi4UVoNru9su7297eKrKWG8tUErQknBgcz3cGQMV8qQeK2doYmrXt9zsO6RePedYGXtmXhZm7S87s0YrDpz0iGtuKpLlkASSJIsSYoyAlafOW2Xrmy/vDj6y+S/fvzUzs9OfIPufemWbdl3vjNAV40pFOpoaZ8OtXQ9MTpy7fHBvT8SHvnUOFC4dM9dX16WeTjU8U5pU+eOH5x6//7vr3OXP/nhh3v+/O1dR/eunbn5T9d27fz03T2/e374/p/NrP+q8/pVb6X2xT+WnzOOX7J3zV+++vUn65d/fMPO+2buO7xr/3s7/vYufuPUyst2PfX1R+/dODO2qrg2sW7iyP6UvGOZ8hgqnjjYc/iHa3D/iy8/nsqtWPmHzbGW8UOn9Oyxma+fLR07+v5Pb37hoyPPrD6w69H+O1+decX85LV9HRveXnnizStueuAfbZ+BiZMf/Pw3f33yJ7/QCkdPnvr2g1+tH3vtyu3jX/z9SPS3w8ceFw5dtybUv/q57VtV6+E/Pnigp7TinhMXbXr69607P98uvn3Nya7Z9P0bNgzOQb4XAAA=");
            request.AddHeader("X-EBAY-API-IAF-TOKEN", token);
            request.AddHeader("Content-Type", "application/xml");
            request.AddHeader("Cookie", "ebay=%5Esbf%3D%23%5E; dp1=bu1p/QEBfX0BAX19AQA**64f1d4f5^");
            request.AddParameter("application/xml", "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n <EndItemRequest xmlns=\"urn:ebay:apis:eBLBaseComponents\">    \r\n\t <EndingReason>SellToHighBidder</EndingReason>\r\n\t <ItemID>" + ItemId + "</ItemID>\r\n\t <ErrorLanguage>en_US</ErrorLanguage>\r\n\t <WarningLevel>High</WarningLevel>\r\n <!--Enter an ItemID-->\r\n </EndItemRequest>\r\n", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            var ResponseString = response.Content;
            XmlSerializer serializer = new XmlSerializer(typeof(EndItemResponse));
            StringReader str_rdr = new StringReader(ResponseString);
            EndItemResponse outputResult = (EndItemResponse)serializer.Deserialize(str_rdr);
            return outputResult;
        }

        public RelistItemResponse ReListItem(string token, string ItemId)
        {
            var client = new RestClient("https://api.ebay.com/ws/api.dll");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("X-EBAY-API-SITEID", "0");
            request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
            request.AddHeader("X-EBAY-API-CALL-NAME", "ReListitem");
            request.AddHeader("X-EBAY-API-IAF-TOKEN", token);
            request.AddHeader("Content-Type", "application/xml");
            request.AddHeader("Cookie", "ebay=%5Esbf%3D%23%5E; dp1=bu1p/QEBfX0BAX19AQA**64f1d4f5^");
            request.AddParameter("application/xml", "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n <RelistItemRequest xmlns=\"urn:ebay:apis:eBLBaseComponents\">    \r\n\t <EndingReason>SellToHighBidder</EndingReason>\r\n\t <Item>\r\n\t <ItemID>" + ItemId + "</ItemID> \r\n\t</Item>\r\n\t <ErrorLanguage>en_US</ErrorLanguage>\r\n\t <WarningLevel>High</WarningLevel>\r\n </RelistItemRequest>\r\n", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            var ResponseString = response.Content;
            XmlSerializer serializer = new XmlSerializer(typeof(RelistItemResponse));
            StringReader str_rdr = new StringReader(ResponseString);
            RelistItemResponse outputResult = (RelistItemResponse)serializer.Deserialize(str_rdr);

            return outputResult;
        }

        public string getScarppedByNewEgg(string upc)
        {
            try
            {


                var client = new RestClient("https://newegg-data-scraper.p.rapidapi.com/search/" + upc + "");
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("searchQuery", upc);
                request.AddHeader("X-RapidAPI-Key", "");
                request.AddHeader("X-RapidAPI-Host", "newegg-data-scraper.p.rapidapi.com");

                IRestResponse response = client.Execute(request);

                var reponsestring = response.Content;

                return reponsestring;
            }
            catch (Exception e)
            {

                throw;
            }
        }

        public string getWalmartAToken()
        {
            try
            {
                var walmartokechk = true;
                string reponsestringtok = "";
                while (walmartokechk)
                {


                    var client = new RestClient("https://marketplace.walmartapis.com/v3/token");
                    client.Timeout = -1;
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Authorization", "");
                    request.AddHeader("WM_QOS.CORRELATION_ID", "464c1b48-3c66-4c8d-ad93-620af675cc0d");
                    request.AddHeader("WM_SVC.NAME", "Token API");
                    request.AddParameter("grant_type", "client_credentials");

                    IRestResponse response = client.Execute(request);
                    if(response == null)
                    {

                    }
                    else
                    {
                        walmartokechk = false;
                        var reponsestring = response.Content;
                        var outputResult = JsonConvert.DeserializeObject<WalmartToken>(reponsestring);

                        reponsestringtok = outputResult.access_token;
                    }
                    
                    
                }
                return reponsestringtok;

            }
            catch (Exception e)
            {

                throw;
            }
        }

        public string getScrappedDataWalMart(string upc)
        {
            try
            {


                string walmarttoken = getWalmartAToken();
                var client = new RestClient("https://marketplace.walmartapis.com/v3/items/walmart/search?upc=" + upc + "");
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("WM_QOS.CORRELATION_ID", "1234hfvgtr");
                request.AddHeader("WM_SVC.NAME", "WM_SVC.NAME");
                request.AddHeader("WM_SVC.VERSION", "3.0.0");
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddHeader("WM_SEC.ACCESS_TOKEN", walmarttoken);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", "");


                IRestResponse response = client.Execute(request);

                var reponsestring = response.Content;


                return reponsestring;
            }
            catch (Exception e)
            {

                throw;
            }
        }


        public FindItemsByKeywordsResponse FindItemByKeywords(string UPC, int? RecordNo = 10)
        {
            try
            {
                var client = new RestClient("https://svcs.ebay.com/services/search/FindingService/v1");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-EBAY-SOA-SECURITY-APPNAME", "");
                request.AddHeader("X-EBAY-SOA-OPERATION-NAME", "findItemsByKeywords");
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Cookie", "__uzmb=1630498608; __uzme=3221; __uzmc=127961349257; __uzmd=1630562908; __uzmf=7f3000366ed33d-cccb-42fd-9543-ca094851a87a3f66112863ecfb3813; dp1=bpbf/%23200000000000000000000000000046311a0bf^tzo/1a461307b4f^u1p/QEBfX0BAX19AQA**64f2d43f^bl/PK64f2d43f^; nonsession=CgADKACBk8tQ/YTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjEAywABYTB0RzKJ/dpz");
                request.AddParameter("application/xml", "<findItemsByKeywordsRequest xmlns=\"http://www.ebay.com/marketplace/search/v1/services\">\r\n  <keywords>" + UPC + "</keywords>\r\n  <itemFilter>\r\n    <name>MinQuantity</name>\r\n    <value>1</value>\r\n  </itemFilter>\r\n  <outputSelector>SellerInfo</outputSelector>\r\n  <paginationInput>\r\n    <entriesPerPage>" + RecordNo + "</entriesPerPage>\r\n  </paginationInput>\r\n</findItemsByKeywordsRequest>", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                var ResponseString = response.Content;
                XmlSerializer serializer = new XmlSerializer(typeof(FindItemsByKeywordsResponse));
                StringReader str_rdr = new StringReader(ResponseString);
                var outputResult = (FindItemsByKeywordsResponse)serializer.Deserialize(str_rdr);
                var x = 0;
                return outputResult;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public GetCategorySpecificsResponse GetCategorySpecifics(string CategoryID)
        {
            try
            {
                var token = RefreshEbayToken(ConstantHelpers.RefreshToken);
                string UserToken = token.access_token;
                var client = new RestClient("https://api.ebay.com/ws/api.dll");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-EBAY-API-SITEID", "0");
                request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
                request.AddHeader("X-EBAY-API-CALL-NAME", "GetCategorySpecifics");
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Cookie", "cid=UvKeeMXXe1WVjoFG%23953514292; __uzma=97e2a828-3b81-4ff5-8933-d48fa157edc2; __uzmb=1630498608; __uzme=3221; __uzmc=127961349257; __uzmd=1630562908; __uzmf=7f3000366ed33d-cccb-42fd-9543-ca094851a87a3f66112863ecfb3813; dp1=bpbf/%23200000000000000000000000000046311a0bf^tzo/1a461307b4f^u1p/QEBfX0BAX19AQA**64f2d43f^bl/PK64f2d43f^; nonsession=CgADKACBk8tQ/YTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjEAywABYTB0RzKJ/dpz");
                request.AddParameter("application/xml", "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<GetCategorySpecificsRequest xmlns=\"urn:ebay:apis:eBLBaseComponents\">\r\n<RequesterCredentials>\r\n<eBayAuthToken>" + UserToken + "</eBayAuthToken>\r\n</RequesterCredentials>\r\n<WarningLevel>High</WarningLevel>\r\n<CategorySpecific>\r\n<CategoryID>" + CategoryID + "</CategoryID>\r\n</CategorySpecific>\r\n</GetCategorySpecificsRequest>", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);


                var ResponseString = response.Content;
                XmlSerializer serializer = new XmlSerializer(typeof(GetCategorySpecificsResponse));
                StringReader str_rdr = new StringReader(ResponseString);
                var outputResult = (GetCategorySpecificsResponse)serializer.Deserialize(str_rdr);
                var x = 0;
                return outputResult;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        // Test New API Order Specifications

        public ParentTaxonomyItemSpecificsResponse TestGetCategorySpecifics(string CategoryID)
        {
            try
            {
                var store = constantHelpers.GetAllEbayStores().FirstOrDefault();
                var client = new RestClient("https://api.ebay.com/commerce/taxonomy/v1/category_tree/0/get_item_aspects_for_category?category_id=" + CategoryID + "")
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                request.AddHeader("Authorization", "Bearer \\" + store.AccessToken);
                request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65a23f88^; ebay=%5Esbf%3D%23%5E");
                IRestResponse response = client.Execute(request);

                var ResponseString = response.Content;
                var x = response.Content;
                var outputResult = JsonConvert.DeserializeObject<ParentTaxonomyItemSpecificsResponse>(x);
                return outputResult;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public GetCategorySpecificsTaxonomyResponse GetCategorySpecificsTaxonomy(string CategoryID)
        {
            try
            {
                var store = constantHelpers.GetAllEbayStores().FirstOrDefault();
                var client = new RestClient("https://api.ebay.com/commerce/taxonomy/v1/category_tree/0/get_item_aspects_for_category?category_id=" + CategoryID);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("Authorization", "Bearer " + store.AccessToken);
                request.AddHeader("Cookie", "__uzma=cf26fdd6-9fec-48d9-8cea-049d03b0f0ad; __uzmb=1637253491; __uzmc=892282542562; __uzmd=1637326048; __uzme=8194; __uzmf=7f3000e18f2bb8-7447-4f61-abac-0099424e4b6cebe6ccd26280464b25; cid=9yND4MXzwh1wIN61%23267471016; dp1=bpbf/%232000000000000000000000000000463ac444f^u1p/QEBfX0BAX19AQA**658d77cf^bl/PK658d77cf^; ebay=%5Esbf%3D%23%5E; nonsession=CgADKACBljXfPMzNlNjkyMDYxN2QwYTBmMmNlODI0N2I2ZmZmZmY3NzRrEWvJ");
                IRestResponse response = client.Execute(request);

                var ResponseString = response.Content;
                var outputResult = JsonConvert.DeserializeObject<GetCategorySpecificsTaxonomyResponse>(ResponseString);
                return outputResult;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public GetMultipleItemsResponse1 GetMultipleItems(List<string> ItemIDs)
        {
            var store = constantHelpers.GetAllEbayStores().FirstOrDefault();
            string ItemsXml = "";
            if (ItemIDs.Count > 0)
            {
                foreach (var ItemID in ItemIDs)
                {
                    ItemsXml += "<ItemID>" + ItemID + "</ItemID>";
                }
            }

            var client = new RestClient("https://open.api.ebay.com/shopping")
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("X-EBAY-API-IAF-TOKEN", (store.AccessToken));
            request.AddHeader("X-EBAY-API-SITE-ID", "0");
            request.AddHeader("X-EBAY-API-VERSION", "863");
            request.AddHeader("X-EBAY-API-CALL-NAME", "GetMultipleItems");
            request.AddHeader("X-EBAY-API-REQUEST-ENCODING", "xml");
            request.AddHeader("X-EBAY-API-APP-NAME", "IDreamTe-TestingS-PRD-c44818667-9f23dfe4");
            request.AddHeader("Content-Type", "application/xml");
            request.AddHeader("Cookie", "cid=UvKeeMXXe1WVjoFG%23953514292; __uzma=97e2a828-3b81-4ff5-8933-d48fa157edc2; __uzmb=1630498608; __uzme=3221; __uzmc=127961349257; __uzmd=1630562908; __uzmf=7f3000366ed33d-cccb-42fd-9543-ca094851a87a3f66112863ecfb3813; dp1=bpbf/%23200000000000000000000000000046311a0bf^tzo/1a461307b4f^u1p/QEBfX0BAX19AQA**64f2d43f^bl/PK64f2d43f^; nonsession=CgADKACBk8tQ/YTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjEAywABYTB0RzKJ/dpz");
            request.AddParameter("application/xml", "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<GetMultipleItemsRequest xmlns=\"urn:ebay:apis:eBLBaseComponents\">\r\n  \t" +
                ItemsXml +//"<ItemID>" + ItemIDs[0] + "</ItemID>" +
                          //"\r\n <RequesterCredentials>\r\n<eBayAuthToken>AgAAAA**AQAAAA**aAAAAA**3DZKYQ**nY+sHZ2PrBmdj6wVnY+sEZ2PrA2dj6AEloekD5GAoQidj6x9nY+seQ**khMGAA**AAMAAA**rpvtHXCcdOQ0qOq7pqQMcQSVNstfgRWv/RaflqNbcU+QmqSXYsvfERcOe4J4igSUutPIYBP+1fclyO60Q37rLvyV5fZolPtEw9h0gP4+b2CEV7tZHzdaZB20JCQGDIl6JUuGJy7Yc79Ucgf3poqJHmJBrc+5xN9uASAlBty1pfSaZGddPV+YYrjE7CIFokV6SCywGJ28SJqCSgopI5vWd3IO3xqdZdbUWjOTY9CFlul+bwtP8sx9+1q2HnucsjyM9+SFveyXRaT/kd74FUzrfHhX/Ly3bptLl1D79AvCKVI+2LzA3+vK7GMs0SpPwWbwKSJlLP54/HMhtm6cB8CGw9zZEz2zpKd42fb8Oe7C2R/1u7EQQ4lIiaCkmfR98uK7V/wG9BO4zJs1LpSZJBaUN5VEbIryboZQkvZ/9JHpR6WMg3rPafNqX+LUWx71UgZRfGUtKJoQfc8v+dapjH96JPTA0ogbWMkKWDAY9t/PbLTHeurOeEyOFS/Wj6x51C9gNhPwfxdeGiOkhSPUFkfrzKbjNfKIjO87tJh8DvqRduSCkq7HAM6h0iN5B9AVb0TWNis/xo5a0Dq+axdqwvX40MvuAKiMVhtvhrlHZNJVC6hCjPGXJ860f9O9gJ8aPgnSWXsaiJhJdTPBBuTtEdr7Z0qho1uuo1GyawpK1WQg2SXptNKWXV+DuqijwzpQAw8vDqjKJPSvYBeGl6+91d6eJe2MDSo06xz57cBkZXb4giJdid50eBAwuJpKAQwrQUNA\r\n</eBayAuthToken>\r\n</RequesterCredentials>\r\n" +
                "<IncludeSelector>ItemSpecifics</IncludeSelector>\r\n</GetMultipleItemsRequest>", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            ApiLogs("GetMultipleItems", "" + response.StatusCode + " responce against  " + ItemsXml + " ", true);

            var ResponseString = response.Content;
            XmlSerializer serializer = new XmlSerializer(typeof(GetMultipleItemsResponse1));
            StringReader str_rdr = new StringReader(ResponseString);
            GetMultipleItemsResponse1 outputResult = (GetMultipleItemsResponse1)serializer.Deserialize(str_rdr);

            return outputResult;
        }

        public GetMultipleItemsResponsetest GetMultipleItem(List<string> ItemIDs)
        {
            var store = constantHelpers.GetAllEbayStores().FirstOrDefault();
            string ItemsXml = "";
            if (ItemIDs.Count > 0)
            {
                foreach (var ItemID in ItemIDs)
                {
                    ItemsXml += "<ItemID>" + ItemID + "</ItemID>";
                }
            }

            var client = new RestClient("https://open.api.ebay.com/shopping")
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("X-EBAY-API-IAF-TOKEN", (store.AccessToken));
            request.AddHeader("X-EBAY-API-SITE-ID", "0");
            request.AddHeader("X-EBAY-API-VERSION", "863");
            request.AddHeader("X-EBAY-API-CALL-NAME", "GetMultipleItems");
            request.AddHeader("X-EBAY-API-REQUEST-ENCODING", "xml");
            request.AddHeader("X-EBAY-API-APP-NAME", "IDreamTe-TestingS-PRD-c44818667-9f23dfe4");
            request.AddHeader("Content-Type", "application/xml");
            request.AddHeader("Cookie", "cid=UvKeeMXXe1WVjoFG%23953514292; __uzma=97e2a828-3b81-4ff5-8933-d48fa157edc2; __uzmb=1630498608; __uzme=3221; __uzmc=127961349257; __uzmd=1630562908; __uzmf=7f3000366ed33d-cccb-42fd-9543-ca094851a87a3f66112863ecfb3813; dp1=bpbf/%23200000000000000000000000000046311a0bf^tzo/1a461307b4f^u1p/QEBfX0BAX19AQA**64f2d43f^bl/PK64f2d43f^; nonsession=CgADKACBk8tQ/YTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjEAywABYTB0RzKJ/dpz");
            request.AddParameter("application/xml", "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<GetMultipleItemsRequest xmlns=\"urn:ebay:apis:eBLBaseComponents\">\r\n  \t" +
                ItemsXml +//"<ItemID>" + ItemIDs[0] + "</ItemID>" +
                          //"\r\n <RequesterCredentials>\r\n<eBayAuthToken>AgAAAA**AQAAAA**aAAAAA**3DZKYQ**nY+sHZ2PrBmdj6wVnY+sEZ2PrA2dj6AEloekD5GAoQidj6x9nY+seQ**khMGAA**AAMAAA**rpvtHXCcdOQ0qOq7pqQMcQSVNstfgRWv/RaflqNbcU+QmqSXYsvfERcOe4J4igSUutPIYBP+1fclyO60Q37rLvyV5fZolPtEw9h0gP4+b2CEV7tZHzdaZB20JCQGDIl6JUuGJy7Yc79Ucgf3poqJHmJBrc+5xN9uASAlBty1pfSaZGddPV+YYrjE7CIFokV6SCywGJ28SJqCSgopI5vWd3IO3xqdZdbUWjOTY9CFlul+bwtP8sx9+1q2HnucsjyM9+SFveyXRaT/kd74FUzrfHhX/Ly3bptLl1D79AvCKVI+2LzA3+vK7GMs0SpPwWbwKSJlLP54/HMhtm6cB8CGw9zZEz2zpKd42fb8Oe7C2R/1u7EQQ4lIiaCkmfR98uK7V/wG9BO4zJs1LpSZJBaUN5VEbIryboZQkvZ/9JHpR6WMg3rPafNqX+LUWx71UgZRfGUtKJoQfc8v+dapjH96JPTA0ogbWMkKWDAY9t/PbLTHeurOeEyOFS/Wj6x51C9gNhPwfxdeGiOkhSPUFkfrzKbjNfKIjO87tJh8DvqRduSCkq7HAM6h0iN5B9AVb0TWNis/xo5a0Dq+axdqwvX40MvuAKiMVhtvhrlHZNJVC6hCjPGXJ860f9O9gJ8aPgnSWXsaiJhJdTPBBuTtEdr7Z0qho1uuo1GyawpK1WQg2SXptNKWXV+DuqijwzpQAw8vDqjKJPSvYBeGl6+91d6eJe2MDSo06xz57cBkZXb4giJdid50eBAwuJpKAQwrQUNA\r\n</eBayAuthToken>\r\n</RequesterCredentials>\r\n" +
                "<IncludeSelector>ItemSpecifics</IncludeSelector>\r\n</GetMultipleItemsRequest>", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            ApiLogs("GetMultipleItems", "" + response.StatusCode + " responce against  " + ItemsXml + " ", true);

            var ResponseString = response.Content;
            XmlSerializer serializer = new XmlSerializer(typeof(GetMultipleItemsResponsetest));
            StringReader str_rdr = new StringReader(ResponseString);
            GetMultipleItemsResponsetest outputResult = (GetMultipleItemsResponsetest)serializer.Deserialize(str_rdr);

            return outputResult;
        }
        public GetSellingManagerSoldListingsResponse GetUnshipedItems(int pageNo, string PaidNotShipped, string token, int EntriesPerPage)
        {
            try
            {
                var store = constantHelpers.GetAllEbayStores().FirstOrDefault();
                var client = new RestClient("https://api.ebay.com/ws/api.dll");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-EBAY-API-SITEID", "0");
                request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
                request.AddHeader("X-EBAY-API-CALL-NAME", "GetSellingManagerSoldListings");
                request.AddHeader("X-EBAY-API-IAF-TOKEN", store.AccessToken);
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Cookie", "__uzma=97e2a828-3b81-4ff5-8933-d48fa157edc2; __uzmb=1630498608; __uzmc=127961349257; __uzmd=1630562908; __uzme=3221; __uzmf=7f3000366ed33d-cccb-42fd-9543-ca094851a87a3f66112863ecfb3813; cid=UvKeeMXXe1WVjoFG%23953514292; dp1=bpbf/%2320000000000000000000000000004636651dc^u1p/QEBfX0BAX19AQA**6547855c^bl/PK6547855c^; nonsession=CgADKACBlR4VcYTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjFzt4eI");
                var body = @"<?xml version=""1.0"" encoding=""utf-8""?>
" + "\n" +
                @"<GetSellingManagerSoldListingsRequest xmlns=""urn:ebay:apis:eBLBaseComponents"">    
" + "\n" +
                @"	<ErrorLanguage>en_US</ErrorLanguage>
" + "\n" +
                @"	<WarningLevel>High</WarningLevel>
" + "\n" +
                @"   <Pagination> 
" + "\n" +
                @"    <EntriesPerPage>" + EntriesPerPage + "</EntriesPerPage><pageNumber>" + pageNo + "</pageNumber>     <Filter>" + PaidNotShipped + "</Filter>  </Pagination> </GetSellingManagerSoldListingsRequest>";
                request.AddParameter("application/xml", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                var x = response.Content;
                XmlSerializer serializer = new XmlSerializer(typeof(GetSellingManagerSoldListingsResponse));
                StringReader str_rdr = new StringReader(x);
                GetSellingManagerSoldListingsResponse outputResult = (GetSellingManagerSoldListingsResponse)serializer.Deserialize(str_rdr);
                return outputResult;
            }
            catch (Exception ex)
            {
                var error = ex;
                return null;

            }

        }
        public GetItemTransactionsResponse GetUnshipItemPrice(String ItemId, string TransactionID, string token)
        {
            try
            {
                var store = constantHelpers.GetAllEbayStores().FirstOrDefault();
                var client = new RestClient("https://api.ebay.com/ws/api.dll");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-EBAY-API-SITEID", "0");
                request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
                request.AddHeader("X-EBAY-API-CALL-NAME", "GetItemTransactions");
                request.AddHeader("X-EBAY-API-IAF-TOKEN", store.AccessToken);
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Cookie", "__uzma=97e2a828-3b81-4ff5-8933-d48fa157edc2; __uzmb=1630498608; __uzmc=127961349257; __uzmd=1630562908; __uzme=3221; __uzmf=7f3000366ed33d-cccb-42fd-9543-ca094851a87a3f66112863ecfb3813; cid=UvKeeMXXe1WVjoFG%23953514292; dp1=bpbf/%2320000000000000000000000000004636e6f92^u1p/QEBfX0BAX19AQA**654fa312^bl/PK654fa312^; ebay=%5Esbf%3D%23%5E; nonsession=CgADKACBlT6MSYTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjEilxLG");
                var body = @"<?xml version=""1.0"" encoding=""utf-8""?>
" + "\n" +
                @"<GetItemTransactionsRequest xmlns=""urn:ebay:apis:eBLBaseComponents"">    
" + "\n" +
                @"	<ErrorLanguage>en_US</ErrorLanguage>
" + "\n" +
                @"	<WarningLevel>High</WarningLevel><ItemID>" + ItemId + "</ItemID><TransactionID>" + TransactionID + "</TransactionID></GetItemTransactionsRequest>";
                request.AddParameter("application/xml", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                var x = response.Content;
                XmlSerializer serializer = new XmlSerializer(typeof(GetItemTransactionsResponse));
                StringReader str_rdr = new StringReader(x);
                GetItemTransactionsResponse outputResult = (GetItemTransactionsResponse)serializer.Deserialize(str_rdr);
                return outputResult;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        // Ebay Get Orders API
        public ParentEbayGetOrder EbayGetOrders(int limit, int offset, string orderfulfillmentstatus, string fieldGroups, string token)
        {
            try
            {
                var store = constantHelpers.GetAllEbayStores().FirstOrDefault();

                var GetPath = ConstantHelpers.GetClientPath(limit, offset);
                //var GetPath = ConstantHelpers.EbayGetOrderDetailClientPath;
                var client = new RestClient(GetPath)
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                request.AddHeader("Authorization", "Bearer \\" + store.AccessToken);
                request.AddHeader("Cookie", "__uzma=97e2a828-3b81-4ff5-8933-d48fa157edc2; __uzmb=1630498608; __uzmc=127961349257; __uzmd=1630562908; __uzme=3221; __uzmf=7f3000366ed33d-cccb-42fd-9543-ca094851a87a3f66112863ecfb3813; cid=UvKeeMXXe1WVjoFG%23953514292; dp1=bpbf/%2320000000000000000000000000004636f8f69^u1p/QEBfX0BAX19AQA**6550c2e9^bl/PK6550c2e9^; ebay=%5Esbf%3D%23%5E; nonsession=CgADKACBlUMLpYTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjFyqqwL");
                var body = @"";
                request.AddParameter("text/plain", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                var x = response.Content;
                var outputResult = JsonConvert.DeserializeObject<ParentEbayGetOrder>(x);
                return outputResult;
            }
            catch (Exception ex)
            {
                var error = ex;
                return null;

            }

        }
        // Completed Orders
        public ParentEbayGetOrder EbayGetCompletedOrders(int limit, int offset, string orderfulfillmentstatus, string fieldGroups, string token)
        {
            try
            {
                if (env == prodEnvironment)
                {
                    var client = new RestClient("https://api.ebay.com/sell/fulfillment/v1/order?orderfulfillmentstatus=FULFILLED&fieldGroups=TAX_BREAKDOWN&limit=" + limit + "&offset=" + offset);
                    client.Timeout = -1;
                    var request = new RestRequest(Method.GET);
                    request.AddHeader("Authorization", "Bearer " + token);
                    request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**6648425b^bl/US6648425b^; ebay=%5Esbf%3D%23%5E; nonsession=CgADKACBmSEJbODc5YTcxMGMxN2YwYWJlMzU3MTY4MDVhZmZmZmQ2OWOzcgvI");
                    IRestResponse response = client.Execute(request);
                    var outputResult = JsonConvert.DeserializeObject<ParentEbayGetOrder>(response.Content);
                    return outputResult;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                ApiLogs("eBayAPIsHelper/EbayGetCompletedOrders", ex.Message, false);
                return null;
            }
        }
        // Ebay Cancel Order
        public ParentEbayGetCancelOrder EbayGetCancelOrders()
        {
            try
            {
                if (env == prodEnvironment)
                {
                    var refreshToken = ConstantHelpers.eBay_Refresh_token;
                    var RefreshTokenResponse = RefreshEbayToken(refreshToken);
                    string token = RefreshTokenResponse.access_token;
                    var GetOrder = ConstantHelpers.GetCancelledOrders();
                    //var GetPath = ConstantHelpers.EbayGetOrderDetailClientPath;
                    var client = new RestClient(GetOrder);
                    client.Timeout = -1;
                    var request = new RestRequest(Method.GET);
                    request.AddHeader("Authorization", "TOKEN \"," + token + "");
                    request.AddHeader("Cookie", "__uzma=97e2a828-3b81-4ff5-8933-d48fa157edc2; __uzmb=1630498608; __uzmc=127961349257; __uzmd=1630562908; __uzme=3221; __uzmf=7f3000366ed33d-cccb-42fd-9543-ca094851a87a3f66112863ecfb3813; cid=UvKeeMXXe1WVjoFG%23953514292; dp1=bpbf/%2320000000000000000000000000004638081df^u1p/QEBfX0BAX19AQA**6561b55f^bl/PK6561b55f^; ebay=%5Esbf%3D%23%5E; nonsession=CgADKACBlYbVfYTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjEVWe6d");
                    IRestResponse response = client.Execute(request);

                    var x = response.Content;
                    var outputResult = JsonConvert.DeserializeObject<ParentEbayGetCancelOrder>(x);
                    return outputResult;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                var error = ex;
                return null;

            }

        }
        public APIUpdateQtyResponse EbayCancelQtyUpdate(string ItemId, int Qty)
        {
            try
            {
                var refreshToken = ConstantHelpers.eBay_Refresh_token;
                var RefreshTokenResponse = RefreshEbayToken(refreshToken);
                string token = RefreshTokenResponse.access_token;
                var UpdateQty = ConstantHelpers.EbayCancelQtyUpdate();
                //var GetPath = ConstantHelpers.EbayGetOrderDetailClientPath;
                var client = new RestClient(UpdateQty);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-EBAY-API-SITEID", "0");
                request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
                request.AddHeader("X-EBAY-API-CALL-NAME", "ReviseItem");
                request.AddHeader("X-EBAY-API-IAF-TOKEN", "\"," + token + "");
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Cookie", "__uzma=97e2a828-3b81-4ff5-8933-d48fa157edc2; __uzmb=1630498608; __uzmc=127961349257; __uzmd=1630562908; __uzme=3221; __uzmf=7f3000366ed33d-cccb-42fd-9543-ca094851a87a3f66112863ecfb3813; cid=UvKeeMXXe1WVjoFG%23953514292; dp1=bpbf/%23200000000000000000000000000046380a35b^u1p/QEBfX0BAX19AQA**6561d6db^bl/PK6561d6db^; ebay=%5Esbf%3D%23%5E; nonsession=CgADKACBlYdbbYTE0OWZlY2YxN2IwYWNiMThhMTM1N2QzZmZmYzYyZjEGTAkU");
                var body = @"<?xml version=""1.0"" encoding=""utf-8""?>
" + "\n" +
                @"<ReviseItemRequest xmlns=""urn:ebay:apis:eBLBaseComponents"">
" + "\n" +
                @"    <ErrorLanguage>en_US</ErrorLanguage>
" + "\n" +
                @"    <WarningLevel>High</WarningLevel>
" + "\n" +
                @"    <Item>
" + "\n" +
                @"        <!-- Enter the ItemID and the information you want to revise-->
" + "\n" +
                @"        <ItemID>" + ItemId + "</ItemID><Quantity>" + Qty + "</Quantity> </Item></ReviseItemRequest>";
                request.AddParameter("application/xml", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                var x = response.Content;
                XmlSerializer serializer = new XmlSerializer(typeof(APIUpdateQtyResponse));
                StringReader str_rdr = new StringReader(x);
                APIUpdateQtyResponse outputResult = (APIUpdateQtyResponse)serializer.Deserialize(str_rdr);
                return outputResult;
            }
            catch (Exception ex)
            {
                var error = ex;
                return null;

            }

        }

        public GetSellerListResponse GetSellersList(string PageNumber, string fromDate, string toDate)
        {
            if (env == prodEnvironment)
            {
                // 2013-03-21T06:38:48.420Z date format
                DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                var token = RefreshEbayToken(ConstantHelpers.RefreshToken);
                var client = new RestClient("https://api.ebay.com/ws/api.dll");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-EBAY-API-SITEID", "0");
                request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
                request.AddHeader("X-EBAY-API-CALL-NAME", "GetSellerList");
                request.AddHeader("X-EBAY-API-IAF-TOKEN", token.access_token);
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Cookie", "__uzma=cf26fdd6-9fec-48d9-8cea-049d03b0f0ad; __uzmb=1637253491; __uzmc=892282542562; __uzmd=1637326048; __uzme=8194; __uzmf=7f3000e18f2bb8-7447-4f61-abac-0099424e4b6cebe6ccd26280464b25; cid=9yND4MXzwh1wIN61%23267471016; dp1=bpbf/%232000000000000000000000000000463860af9^u1p/QEBfX0BAX19AQA**65673e79^bl/PK65673e79^; ebay=%5Esbf%3D%23%5E; nonsession=CgADKACBlZz55MzNlNjkyMDYxN2QwYTBmMmNlODI0N2I2ZmZmZmY3NzS+445e");
                var body = @"<?xml version=""1.0"" encoding=""UTF-8""?>
" + "\n" +
                @"<GetSellerListRequest xmlns=""urn:ebay:apis:eBLBaseComponents"">
" + "\n" +
                @"    <ErrorLanguage>en_US</ErrorLanguage>
" + "\n" +
                @"    <WarningLevel>High</WarningLevel>
" + "\n" +
                @"    <!--You can use DetailLevel or GranularityLevel in a request, but not both-->
" + "\n" +
                @"    <GranularityLevel>Coarse</GranularityLevel>
" + "\n" +
                @"    <!-- Enter a valid Time range to get the Items listed using this format2013-03-21T06:38:48.420Z -->
" + "\n" +
                @"    <StartTimeFrom>" + fromDate + @"</StartTimeFrom>
" + "\n" +
                @"    <StartTimeTo>" + toDate + @"</StartTimeTo>
" + "\n" +
                @"    <IncludeWatchCount>true</IncludeWatchCount>
" + "\n" +
                @"    <Pagination>
" + "\n" +
                @"        <PageNumber>" + PageNumber + @"</PageNumber>
" + "\n" +
                @"        <EntriesPerPage>200</EntriesPerPage>
" + "\n" +
                @"    </Pagination>
" + "\n" +
                @"</GetSellerListRequest>";
                request.AddParameter("application/xml", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                var ResponseString = response.Content;
                string tempStr = "xmlns=\"urn:ebay:apis:eBLBaseComponents\"";
                if (ResponseString.Contains(tempStr))
                {
                    ResponseString = ResponseString.Replace(tempStr, "");
                }
                XmlSerializer serializer = new XmlSerializer(typeof(GetSellerListResponse));
                StringReader str_rdr = new StringReader(ResponseString);
                GetSellerListResponse outputResult = (GetSellerListResponse)serializer.Deserialize(str_rdr);

                return outputResult;
            }
            else
            {
                return null;
            }
        }

        public GetMyeBaySellingResponse GetMyEbaySellings(string pageNumber, string token = null)
        {
            if (env == prodEnvironment)
            {
                if (token == null)
                {
                    var tokenObject = RefreshEbayToken(ConstantHelpers.RefreshToken);
                    token = tokenObject.access_token;
                }
                var client = new RestClient("https://api.ebay.com/ws/api.dll");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-EBAY-API-SITEID", "0");
                request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
                request.AddHeader("X-EBAY-API-CALL-NAME", "GetMyeBaySelling");
                request.AddHeader("X-EBAY-API-IAF-TOKEN", token);
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Cookie", "__uzma=cf26fdd6-9fec-48d9-8cea-049d03b0f0ad; __uzmb=1637253491; __uzmc=892282542562; __uzmd=1637326048; __uzme=8194; __uzmf=7f3000e18f2bb8-7447-4f61-abac-0099424e4b6cebe6ccd26280464b25; cid=9yND4MXzwh1wIN61%23267471016; dp1=bpbf/%232000000000000000000000000000463a2a7cf^u1p/QEBfX0BAX19AQA**6583db4f^bl/PK6583db4f^; ebay=%5Esbf%3D%23%5E; nonsession=CgADKACBlg9tPMzNlNjkyMDYxN2QwYTBmMmNlODI0N2I2ZmZmZmY3NzTFqYFc");
                var body = @"<?xml version=""1.0"" encoding=""utf-8""?>
" + "\n" +
                @"<GetMyeBaySellingRequest xmlns=""urn:ebay:apis:eBLBaseComponents"">    
" + "\n" +
                @"	<ErrorLanguage>en_US</ErrorLanguage>
" + "\n" +
                @"	<WarningLevel>High</WarningLevel>
" + "\n" +
                @"  <ActiveList>
" + "\n" +
                @"    <Sort>StartTimeDescending</Sort>
" + "\n" +
                @"     <Include>true</Include>
" + "\n" +
                @"    <Pagination>
" + "\n" +
                @"      <EntriesPerPage>200</EntriesPerPage>
" + "\n" +
                @"      <PageNumber>" + pageNumber + @"</PageNumber>
" + "\n" +
                @"    </Pagination>
" + "\n" +
                @"  </ActiveList>
" + "\n" +
                @"</GetMyeBaySellingRequest>";
                request.AddParameter("application/xml", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);


                var ResponseString = response.Content;
                XmlSerializer serializer = new XmlSerializer(typeof(GetMyeBaySellingResponse));
                StringReader str_rdr = new StringReader(ResponseString);
                GetMyeBaySellingResponse outputResult = (GetMyeBaySellingResponse)serializer.Deserialize(str_rdr);

                return outputResult;
            }
            else
            {
                return null;
            }

        }

        public string ReviseEbayActiveListingItem(string ItemId, double? StartPrice, int? Quantity, string Access_Token)
        {
            string quantity = "";
            string price = "";
            if (Quantity != null)
            {
                quantity = "<Quantity>" + Quantity + "</Quantity>";
            }
            if (StartPrice != null)
            {
                price = @"<StartPrice>" + StartPrice + @"</StartPrice>";
            }

            var client = new RestClient("https://api.ebay.com/ws/api.dll");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("X-EBAY-API-SITEID", "0");
            request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
            request.AddHeader("X-EBAY-API-CALL-NAME", "ReviseItem");
            request.AddHeader("X-EBAY-API-IAF-TOKEN", Access_Token);
            request.AddHeader("Content-Type", "application/xml");
            request.AddHeader("Cookie", "__uzma=cf26fdd6-9fec-48d9-8cea-049d03b0f0ad; __uzmb=1637253491; __uzmc=892282542562; __uzmd=1637326048; __uzme=8194; __uzmf=7f3000e18f2bb8-7447-4f61-abac-0099424e4b6cebe6ccd26280464b25; cid=9yND4MXzwh1wIN61%23267471016; dp1=bpbf/%2320000000000000000000000000004638223fa^u1p/QEBfX0BAX19AQA**6563577a^bl/PK6563577a^; nonsession=CgADKACBlY1d6MzNlNjkyMDYxN2QwYTBmMmNlODI0N2I2ZmZmZmY3NzRrO+fk");
            var body = @"<?xml version=""1.0"" encoding=""utf-8""?>
" + "\n" +
            @"<ReviseItemRequest xmlns=""urn:ebay:apis:eBLBaseComponents"">
" + "\n" +
            @"    <ErrorLanguage>en_US</ErrorLanguage>
" + "\n" +
            @"    <WarningLevel>High</WarningLevel>
" + "\n" +
            @"    <Item>
" + "\n" +
            @"        <!-- Enter the ItemID and the information you want to revise-->
" + "\n" +
            @"        <ItemID>" + ItemId + @"</ItemID>
" + "\n" +
            @"        <!-- <Title>Harry Potter and the Goblet of Fire - First Edition</Title> -->
" + "\n" + price + "\n" + "\n" + quantity + "\n" +
            @"    </Item>
" + "\n" +
            @"</ReviseItemRequest>";
            request.AddParameter("application/xml", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            var ResponseString = response.Content;
            string tempStr = "xmlns=\"urn:ebay:apis:eBLBaseComponents\"";
            if (ResponseString.Contains(tempStr))
            {
                ResponseString = ResponseString.Replace(tempStr, "");
            }
            return ResponseString;

        }

        public findItemsByProductResponse FindItemsByProduct(string UPC)
        {
            var client = new RestClient("https://svcs.ebay.com/services/search/FindingService/v1");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("X-EBAY-SOA-OPERATION-NAME", "findItemsByProduct");
            request.AddHeader("X-EBAY-SOA-SECURITY-APPNAME", "IDreamTe-TestingS-PRD-c44818667-9f23dfe4");
            request.AddHeader("Content-Type", "application/xml");
            request.AddHeader("Cookie", "__uzma=cf26fdd6-9fec-48d9-8cea-049d03b0f0ad; __uzmb=1637253491; __uzmc=892282542562; __uzmd=1637326048; __uzme=8194; __uzmf=7f3000e18f2bb8-7447-4f61-abac-0099424e4b6cebe6ccd26280464b25; cid=9yND4MXzwh1wIN61%23267471016; dp1=bpbf/%2320000000000000000000000000004638a138e^u1p/QEBfX0BAX19AQA**656b470e^bl/PK656b470e^; ebay=%5Esbf%3D%23%5E; nonsession=CgADKACBla0cOMzNlNjkyMDYxN2QwYTBmMmNlODI0N2I2ZmZmZmY3NzQ/4BxT");
            var body = @"<?xml version=""1.0"" encoding=""UTF-8""?>
" + "\n" +
            @"<findItemsByProductRequest xmlns=""http://www.ebay.com/marketplace/search/v1/services"">
" + "\n" +
            @"  <productId type=""UPC"">" + UPC + @"</productId>
" + "\n" +
            @"  <paginationInput>
" + "\n" +
            @"    <entriesPerPage>15</entriesPerPage>
" + "\n" +
            @"  </paginationInput>
" + "\n" +
            @"</findItemsByProductRequest> ";
            request.AddParameter("application/xml", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);


            XmlRootAttribute xRoot = new XmlRootAttribute();
            xRoot.ElementName = "findItemsByProductResponse";
            xRoot.Namespace = "http://www.ebay.com/marketplace/search/v1/services";
            xRoot.IsNullable = true;

            XmlSerializer serializer = new XmlSerializer(typeof(findItemsByProductResponse), xRoot);
            StringReader reader = new StringReader(response.Content);
            var test = (findItemsByProductResponse)serializer.Deserialize(reader);
            return test;
        }

        public void GetOrders(ApplicationDbContext dbContext, int limit = 200, int offset = 0, string orderfulfillmentstatus = "FULFILLED", string fieldGroups = "TAX_BREAKDOWN")
        {
            if (env == prodEnvironment)
            {
                var EbayStores = constantHelpers.GetAllEbayStores();
                foreach (var store in EbayStores)
                {
                    var MaxRecord = 0;
                    try
                    {
                        var UnshippedItems = EbayGetCompletedOrders(limit, offset, orderfulfillmentstatus, fieldGroups, store.AccessToken);
                        if (UnshippedItems.orders.Count > 0)
                        {
                            MaxRecord = UnshippedItems.total;
                            EbayCompletedDetails salesOrderDetailsObj = new EbayCompletedDetails();
                            List<EbaySales> lst = new List<EbaySales>();
                            List<OrdersList> ordersList = new List<OrdersList>();
                            foreach (var item in UnshippedItems.orders)
                            {
                                try
                                {
                                    if (item.lineItems.Count > 0)
                                    {
                                        foreach (var LineItem in item.lineItems)
                                        {
                                            try
                                            {
                                                double US_TaX = 0;
                                                bool IsCancelled = false;
                                                bool IsFulFilled = false;
                                                if (item.pricingSummary.tax != null)
                                                {
                                                    US_TaX = Convert.ToDouble(item.pricingSummary.tax.value);
                                                }
                                                if (item.cancelStatus != null && item.cancelStatus.cancelState == "CANCELED")
                                                {
                                                    IsCancelled = true;
                                                }
                                                if (item.orderFulfillmentStatus == "FULFILLED")
                                                {
                                                    IsFulFilled = true;
                                                }
                                                OrdersList order = new OrdersList
                                                {
                                                    SalesRecordNumber = Convert.ToInt32(item.salesRecordReference),
                                                    UserId = item.buyer.username,
                                                    SKU = LineItem.sku,
                                                    BuyerFullName = item.buyer.username,
                                                    ItemNumber = LineItem.legacyItemId,
                                                    ItemTitle = LineItem.title,
                                                    Quantity = LineItem.quantity,
                                                    SalePrice = Convert.ToDouble(LineItem.lineItemCost.value),
                                                    PaymentMethod = item.paymentSummary.payments[0].paymentMethod,
                                                    TotalPrice = Convert.ToDouble(LineItem.total.value),
                                                    IsProcessed = true,
                                                    US_TaX = US_TaX,
                                                    AddedDateTime = DateTime.Now,
                                                    SaleDate = item.creationDate,
                                                    lineItemId = LineItem.lineItemId,
                                                    OrderId = item.orderId,
                                                    ShippedOnDate = LineItem.lineItemFulfillmentInstructions != null ? LineItem.lineItemFulfillmentInstructions.shipByDate : DateTime.Now,
                                                    IsFulFilled = IsFulFilled,
                                                    IsCancelled = IsCancelled,
                                                    StoreName = store.StoreName
                                                };
                                                ordersList.Add(order);
                                            }
                                            catch (Exception ex)
                                            {
                                                var err = ex;
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    var err = ex;
                                }
                            }

                            if (ordersList.Count > 0)
                            {
                                eBaySalesOrdersDAL _eBaySalesOrdersDAL = new eBaySalesOrdersDAL();
                                ListToDataTableConverter converter = new ListToDataTableConverter();
                                DataTable OrdersDataTable = converter.ToDataTable(ordersList);
                                using SqlConnection con = new SqlConnection(consString);
                                using SqlCommand cmd = new SqlCommand("ADD_EBAY_SALES_DATA_WITH_DATA_TABLE");
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Connection = con;
                                cmd.Parameters.AddWithValue("@OrdersDataTableType", OrdersDataTable);
                                con.Open();
                                try
                                {
                                    long SalesMaxId = dbContext.SalesOrderDetails.Max(x => x.Id);
                                    long LogsMaxId = dbContext.Logs.Max(x => x.Id);
                                    int IntId = Convert.ToInt32(cmd.ExecuteScalar());
                                    var eBaySales = dbContext.EbaySales.Where(x => x.Id > IntId && x.IsCancelled == false && x.IsFulFilled == false).ToList();
                                    var QuantityGreaterThanOne = eBaySales.Where(x => x.Quantity > 1).ToList();
                                    if (QuantityGreaterThanOne != null && QuantityGreaterThanOne.Count > 0)
                                    {
                                        foreach (var item in QuantityGreaterThanOne)
                                        {
                                            int? quantity = item.Quantity;
                                            var Logs = dbContext.UniquelogsLocations.FromSqlRaw("GET_LOGS_LOCATION_BY_SKU @p0", parameters: new[] { item.SKU }).ToList();
                                            Logs = Logs.OrderBy(x => PadNumbers(x.Location)).ToList();
                                            if (Logs != null && Logs.Count > 0)
                                            {
                                                foreach (var Log in Logs)
                                                {
                                                    if (quantity > 0)
                                                    {
                                                        int? LogQuantity = Log.Quantity;
                                                        if (LogQuantity > quantity)
                                                        {
                                                            LogQuantity = quantity;
                                                            quantity = 0;
                                                        }
                                                        else
                                                        {
                                                            quantity -= LogQuantity;
                                                        }
                                                        for (int i = 0; i < LogQuantity; i++)
                                                        {
                                                            double? SalePrice = item.SalePrice / LogQuantity;
                                                            double? TotalPrice = item.TotalPrice / LogQuantity;
                                                            double? US_TaX = 0;
                                                            if (item.US_TaX > 0)
                                                            {
                                                                US_TaX = item.US_TaX / LogQuantity;
                                                            }
                                                            var salesOrder = new SalesOrderDetails
                                                            {
                                                                SalesRecordNumber = item.SalesRecordNumber,
                                                                UserId = item.UserId,
                                                                BuyerFullName = item.BuyerFullName,
                                                                ItemNumber = item.ItemNumber,
                                                                ItemTitle = item.ItemTitle,
                                                                SKU = item.SKU,
                                                                UPC = item.UPC,
                                                                Quantity = 1,
                                                                SalePrice = SalePrice,
                                                                ShippingAndHandling = item.ShippingAndHandling,
                                                                US_TaX = US_TaX,
                                                                TotalPrice = TotalPrice,
                                                                PaymentMethod = item.PaymentMethod,
                                                                PaidOnDate = item.PaidOnDate,
                                                                SaleDate = item.SaleDate,
                                                                ShippedOnDate = item.ShippedOnDate,
                                                                SaleDateConverted = item.SaleDateConverted,
                                                                Condition = Log.Condition,
                                                                Location = Log.Location,
                                                                AddedDateTime = item.AddedDateTime,
                                                                NotFoundInInventory = false,
                                                                EbaySalesId = item.Id,
                                                                StoreName = store.StoreName
                                                            };
                                                            dbContext.SalesOrderDetails.Add(salesOrder);
                                                            dbContext.SaveChanges();

                                                            var logs = dbContext.Logs.Where(x => x.Id == Log.LogId).FirstOrDefault();
                                                            var logNew = new Logs
                                                            {
                                                                LogId = logs.LogId,
                                                                Print = logs.Print,
                                                                ProductName = logs.ProductName,
                                                                UPC = logs.UPC,
                                                                Platform = logs.Platform,
                                                                UniqueID = logs.UniqueID,
                                                                SKU = logs.SKU.ToString(),
                                                                SalePrice = null,
                                                                Quantity = -1,
                                                                Category = logs.Category,
                                                                Condition = logs.Condition,
                                                                Location = logs.Location,
                                                                dateTime = DateTime.Now,
                                                                TransactionType = "sold",
                                                                Status = logs.Status,
                                                                Note = logs.Note,
                                                                EbaySalesId = item.Id
                                                            };
                                                            dbContext.Logs.Add(logNew);
                                                            dbContext.SaveChanges();
                                                        }
                                                    }
                                                }
                                            }
                                            if (quantity > 0)
                                            {
                                                double? SalePrice = item.SalePrice / quantity;
                                                double? TotalPrice = item.TotalPrice / quantity;
                                                double? US_TaX = 0;
                                                if (item.US_TaX > 0)
                                                {
                                                    US_TaX = item.US_TaX / quantity;
                                                }
                                                for (int i = 0; i < quantity; i++)
                                                {
                                                    var salesOrder = new SalesOrderDetails
                                                    {
                                                        SalesRecordNumber = item.SalesRecordNumber,
                                                        UserId = item.UserId,
                                                        BuyerFullName = item.BuyerFullName,
                                                        ItemNumber = item.ItemNumber,
                                                        ItemTitle = item.ItemTitle,
                                                        SKU = item.SKU,
                                                        UPC = item.UPC,
                                                        Quantity = 1,
                                                        SalePrice = SalePrice,
                                                        ShippingAndHandling = item.ShippingAndHandling,
                                                        US_TaX = US_TaX,
                                                        TotalPrice = TotalPrice,
                                                        PaymentMethod = item.PaymentMethod,
                                                        PaidOnDate = item.PaidOnDate,
                                                        SaleDate = item.SaleDate,
                                                        ShippedOnDate = item.ShippedOnDate,
                                                        SaleDateConverted = item.SaleDateConverted,
                                                        Condition = null,
                                                        Location = null,
                                                        AddedDateTime = item.AddedDateTime,
                                                        NotFoundInInventory = true,
                                                        StoreName = store.StoreName
                                                    };
                                                    dbContext.SalesOrderDetails.Add(salesOrder);
                                                    dbContext.SaveChanges();

                                                }
                                            }
                                        }
                                    }

                                    if (eBaySales.Count > 0)
                                    {

                                        var activelistingBySKUs = dbContext.EF_Active_Listings.Where(x => eBaySales.Select(es => es.SKU).Contains(x.SKU)).ToList();
                                        foreach (var eBay in eBaySales)
                                        {
                                            var activelistingToUpdate = activelistingBySKUs.Where(x => x.SKU == eBay.SKU).ToList();
                                            foreach (var activelisting in activelistingToUpdate)
                                            {
                                                activelisting.Quantity -= eBay.Quantity;
                                                activelisting.QuantityAvailable -= eBay.Quantity;
                                                activelisting.UpdatedDateTime = DateTime.Now;
                                                //if (activelisting.Store != store.StoreName)
                                                //{
                                                //    if (!bulkUpdatePriceQuantityRequest.requests.Where(x => x.offers.offerId == activelisting.OfferId).Any())
                                                //    {
                                                //        UpdatePriceQuantityRequest updatePriceQuantityRequests = new UpdatePriceQuantityRequest
                                                //        {
                                                //            offers = new Offer
                                                //            {
                                                //                offerId = activelisting.OfferId,
                                                //                availableQuantity = activelisting.Quantity.ToString(),
                                                //                price = new Price
                                                //                {
                                                //                    currency = Currency,
                                                //                    value = null,
                                                //                }
                                                //            },
                                                //            StoreName = activelisting.Store
                                                //        };
                                                //        bulkUpdatePriceQuantityRequest.requests.Add(updatePriceQuantityRequests);
                                                //    }
                                                //}
                                            }
                                            dbContext.SaveChanges();
                                        }

                                        //var OthereBayStore = dbContext.EbayStores.Where(x => x.StoreName != store.StoreName && x.IsActive == true).ToList();
                                        //foreach (var oStore in OthereBayStore)
                                        //{
                                        //    var storebulkUpdatePriceQuantityRequest = new BulkUpdatePriceQuantityRequest
                                        //    {
                                        //        requests = new List<UpdatePriceQuantityRequest>()
                                        //    };
                                        //    storebulkUpdatePriceQuantityRequest.requests = bulkUpdatePriceQuantityRequest.requests.Where(x => x.StoreName == oStore.StoreName).ToList();
                                        //    if (storebulkUpdatePriceQuantityRequest != null && storebulkUpdatePriceQuantityRequest.requests.Count > 0)
                                        //    {
                                        //        var BulkUpdatePriceQuantityResponses = BulkUpdatePriceQuantity(storebulkUpdatePriceQuantityRequest, oStore.AccessToken);
                                        //        foreach (var responses in BulkUpdatePriceQuantityResponses)
                                        //        {
                                        //            if (responses != null && responses.responses != null && responses.responses.Count > 0)
                                        //            {
                                        //                foreach (var respons in responses.responses)
                                        //                {
                                        //                    if (respons.statusCode != 200)
                                        //                    {
                                        //                        if (respons.errors != null)
                                        //                        {
                                        //                            foreach (var e in respons.errors)
                                        //                            {
                                        //                                ApiLogs("eBayAPIsHelper/getOrders/BulkUpdatePriceQuantity/" + store.StoreName, "SKU: " + respons.sku + " - " + e.message, false);
                                        //                            }
                                        //                        }
                                        //                    }
                                        //                }
                                        //            }
                                        //            else if (responses != null && responses.errors != null && responses.errors.Count > 0)
                                        //            {
                                        //                foreach (var error in responses.errors)
                                        //                {
                                        //                    ApiLogs("eBayAPIsHelper/getOrders/BulkUpdatePriceQuantity/" + store.StoreName, "Error: " + error.message, false);
                                        //                }
                                        //            }
                                        //        }
                                        //    }
                                        //}
                                    }
                                    var salesOrderDetailsList = dbContext.SalesOrderDetails.Where(x => x.Id > SalesMaxId).ToList();
                                    var LogsList = dbContext.Logs.Where(x => x.Id > LogsMaxId).ToList();
                                    var NotAddedInSalesOrderDetails = eBaySales.Where(x => salesOrderDetailsList.Select(s => s.EbaySalesId).Contains(x.Id) == false).ToList();
                                    var NotAddedInLogs = eBaySales.Where(x => LogsList.Select(s => s.EbaySalesId).Contains(x.Id) == false).ToList();
                                    if (NotAddedInSalesOrderDetails.Count > 0)
                                    {
                                        foreach (var SalesOrderDetails in NotAddedInSalesOrderDetails)
                                        {
                                            int? quantity = SalesOrderDetails.Quantity;
                                            var Logs = dbContext.UniquelogsLocations.FromSqlRaw("GET_LOGS_LOCATION_BY_SKU @p0", parameters: new[] { SalesOrderDetails.SKU }).ToList();
                                            Logs = Logs.OrderBy(x => PadNumbers(x.Location)).ToList();
                                            if (Logs != null && Logs.Count > 0)
                                            {
                                                foreach (var Log in Logs)
                                                {
                                                    if (quantity > 0)
                                                    {
                                                        int? LogQuantity = Log.Quantity;
                                                        if (LogQuantity > quantity)

                                                        {
                                                            LogQuantity = quantity;
                                                            quantity = 0;
                                                        }
                                                        else
                                                        {
                                                            quantity -= LogQuantity;
                                                        }
                                                        for (int i = 0; i < LogQuantity; i++)
                                                        {

                                                            double? SalePrice = SalesOrderDetails.SalePrice / LogQuantity;
                                                            double? TotalPrice = SalesOrderDetails.TotalPrice / LogQuantity;
                                                            double? US_TaX = 0;
                                                            if (SalesOrderDetails.US_TaX > 0)
                                                            {
                                                                US_TaX = SalesOrderDetails.US_TaX / LogQuantity;
                                                            }
                                                            SalesOrderDetails salesOrder = new SalesOrderDetails
                                                            {
                                                                SalesRecordNumber = SalesOrderDetails.SalesRecordNumber,
                                                                UserId = SalesOrderDetails.UserId,
                                                                BuyerFullName = SalesOrderDetails.BuyerFullName,
                                                                ItemNumber = SalesOrderDetails.ItemNumber,
                                                                ItemTitle = SalesOrderDetails.ItemTitle,
                                                                SKU = SalesOrderDetails.SKU,
                                                                UPC = SalesOrderDetails.UPC,
                                                                Quantity = 1,
                                                                SalePrice = ((double)SalePrice),
                                                                ShippingAndHandling = SalesOrderDetails.ShippingAndHandling,
                                                                US_TaX = ((double)US_TaX),
                                                                TotalPrice = ((double)TotalPrice),
                                                                PaymentMethod = SalesOrderDetails.PaymentMethod,
                                                                PaidOnDate = SalesOrderDetails.PaidOnDate,
                                                                SaleDate = SalesOrderDetails.SaleDate,
                                                                ShippedOnDate = SalesOrderDetails.ShippedOnDate,
                                                                SaleDateConverted = SalesOrderDetails.SaleDateConverted,
                                                                Condition = Log.Condition,
                                                                Location = Log.Location,
                                                                AddedDateTime = SalesOrderDetails.AddedDateTime,
                                                                NotFoundInInventory = false,
                                                                EbaySalesId = SalesOrderDetails.Id
                                                            };
                                                            dbContext.SalesOrderDetails.Add(salesOrder);
                                                            dbContext.SaveChanges();
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        ApiLogs("eBayAPIsHelper/getOrders/NotAddedInSalesOrderDetails", "NotAddedInSalesOrderDetails", true);
                                    }
                                    if (NotAddedInLogs.Count > 0)
                                    {
                                        foreach (var NotAddedInLog in NotAddedInLogs)
                                        {
                                            int? quantity = NotAddedInLog.Quantity;
                                            var Logs = dbContext.UniquelogsLocations.FromSqlRaw("GET_LOGS_LOCATION_BY_SKU @p0", parameters: new[] { NotAddedInLog.SKU }).ToList();
                                            Logs = Logs.OrderBy(x => ConstantHelpers.PadNumbers(x.Location)).ToList();
                                            if (Logs != null && Logs.Count > 0)
                                            {
                                                foreach (var Log in Logs)
                                                {
                                                    if (quantity > 0)
                                                    {
                                                        for (int i = 0; i < quantity; i++)
                                                        {
                                                            var logs = dbContext.Logs.Where(x => x.Id == Log.LogId).FirstOrDefault();
                                                            var logNew = new Logs
                                                            {
                                                                LogId = logs.LogId,
                                                                Print = logs.Print,
                                                                ProductName = logs.ProductName,
                                                                UPC = logs.UPC,
                                                                Platform = logs.Platform,
                                                                UniqueID = logs.UniqueID,
                                                                SKU = logs.SKU.ToString(),
                                                                SalePrice = null,
                                                                Quantity = -1,
                                                                Category = logs.Category,
                                                                Condition = logs.Condition,
                                                                Location = logs.Location,
                                                                dateTime = DateTime.Now,
                                                                TransactionType = "sold",
                                                                Status = logs.Status,
                                                                Note = logs.Note,
                                                                EbaySalesId = NotAddedInLog.Id
                                                            };
                                                            dbContext.Logs.Add(logNew);
                                                            dbContext.SaveChanges();
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        ApiLogs("eBayAPIsHelper/getOrders/NotAddedInLogs", "NotAddedInLogs", true);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    ApiLogs("eBayAPIsHelper/getOrders/ordersList", ex.Message, true);
                                }
                                con.Close();
                                _eBaySalesOrdersDAL.UpdatePickingLocations(dbContext);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ApiLogs("eBayAPIsHelper/getOrders/store", ex.Message, true);
                    }
                }
            }

            //UpdateExcessQuantityListedOnEbay(dbContext);
        }

        public void GetOrdersMissedInSalesOrderDetails(ApplicationDbContext dbContext, int limit = 200, int offset = 0, string orderfulfillmentstatus = "FULFILLED", string fieldGroups = "TAX_BREAKDOWN")
        {
            ConstantHelpers constantHelpers = new ConstantHelpers();
            eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
            var MaxRecord = 0;
            var eBayStores = constantHelpers.GetAllEbayStores();
            foreach (var Store in eBayStores)
            {
                try
                {
                    limit = 200;
                    var UnshippedItems = _eBayAPIsHelper.EbayGetCompletedOrders(limit, offset, orderfulfillmentstatus, fieldGroups, Store.AccessToken);
                    if (UnshippedItems.orders.Count > 0)
                    {
                        MaxRecord = UnshippedItems.total;
                        EbayCompletedDetails salesOrderDetailsObj = new EbayCompletedDetails();

                        foreach (var item in UnshippedItems.orders)
                        {
                            try
                            {
                                List<EbaySalesHelper> lst = new List<EbaySalesHelper>();

                                if (item.lineItems.Count > 0)
                                {
                                    if (item.lineItems.Count > 0)
                                    {
                                        int SalesRecordNumber = Convert.ToInt32(item.salesRecordReference);
                                        int lineItemsQuantity = item.lineItems.Sum(x => x.quantity);
                                        var SalesOrderDetailsRecords = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == SalesRecordNumber).ToList();
                                        if (SalesOrderDetailsRecords != null && SalesOrderDetailsRecords.Count > 0)
                                        {
                                            int? SalesOrderDetailsRecordsQuantity = SalesOrderDetailsRecords.Where(x => x.SalesRecordNumber == SalesRecordNumber).Sum(x => x.Quantity);
                                            if (SalesOrderDetailsRecordsQuantity == lineItemsQuantity)

                                            {
                                                goto DoNotAddDataInSalesOrderDetailsTable;
                                            }
                                            else
                                            {
                                                goto AddDataInSalesOrderDetailsTable;
                                            }
                                        }
                                        else
                                        {
                                            goto AddDataInSalesOrderDetailsTable;
                                        }

                                    AddDataInSalesOrderDetailsTable:

                                        foreach (var LIten in item.lineItems)
                                        {
                                            if (item.lineItems.Count < 1)
                                            {
                                                continue;
                                            }
                                            try
                                            {
                                                bool IsCancelled = false;
                                                double US_TaX = 0;
                                                if (item.cancelStatus != null && item.cancelStatus.cancelState == "CANCELED")
                                                {
                                                    IsCancelled = true;
                                                }
                                                if (item.pricingSummary.tax != null)
                                                {
                                                    US_TaX = Convert.ToDouble(item.pricingSummary.tax.value);
                                                }
                                                EbaySalesHelper ebaySales = new EbaySalesHelper
                                                {
                                                    SalesRecordNumber = Convert.ToInt32(item.salesRecordReference),
                                                    OrderId = item.orderId,
                                                    PaymentMethod = item.paymentSummary.payments[0].paymentMethod,
                                                    lineItemId = LIten.lineItemId,
                                                    BuyerFullName = item.buyer.username,
                                                    SaleDate = item.creationDate,
                                                    SKU = LIten.sku,
                                                    ItemNumber = LIten.legacyItemId,
                                                    ItemTitle = LIten.title,
                                                    Quantity = LIten.quantity,
                                                    SalePrice = Convert.ToDouble(LIten.lineItemCost.value),
                                                    TotalPrice = Convert.ToDouble(LIten.total.value),
                                                    UserId = item.buyer.username,
                                                    PaidOnDate = item.creationDate,
                                                    ShippedOnDate = LIten.lineItemFulfillmentInstructions != null ? LIten.lineItemFulfillmentInstructions.shipByDate : DateTime.Now,
                                                    orderFulfillmentStatus = item.orderFulfillmentStatus,
                                                    IsCancelled = IsCancelled,
                                                    US_TaX = US_TaX
                                                };
                                                lst.Add(ebaySales);
                                            }
                                            catch (Exception ex)
                                            {
                                                var err = ex;
                                            }
                                        }

                                        try
                                        {
                                            lst = lst.Where(x => x.IsCancelled == false).ToList();
                                            if (lst != null && lst.Count > 0)
                                            {
                                                foreach (var lstItem in lst)
                                                {
                                                    int? quantity = lstItem.Quantity;
                                                    var salesOrderDetails = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == lstItem.SalesRecordNumber).FirstOrDefault();
                                                    if (salesOrderDetails != null)
                                                    {
                                                        var salesOrderDetailsQuantity = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == lstItem.SalesRecordNumber && x.SKU == lstItem.SKU).Sum(x => x.Quantity);
                                                        quantity = lstItem.Quantity - salesOrderDetailsQuantity;
                                                    }


                                                    var Logs = dbContext.UniquelogsLocations.FromSqlRaw("GET_LOGS_LOCATION_BY_SKU @p0", parameters: new[] { lstItem.SKU }).ToList();
                                                    Logs = Logs.OrderBy(x => PadNumbers(x.Location)).ToList();
                                                    if (Logs != null && Logs.Count > 0)
                                                    {
                                                        foreach (var Log in Logs)
                                                        {
                                                            if (quantity > 0)
                                                            {
                                                                int? LogQuantity = Log.Quantity;
                                                                if (LogQuantity > quantity)
                                                                {
                                                                    LogQuantity = quantity;
                                                                    quantity = 0;
                                                                }
                                                                else
                                                                {
                                                                    quantity -= LogQuantity;
                                                                }
                                                                for (int i = 0; i < LogQuantity; i++)
                                                                {
                                                                    var salesOrder = new SalesOrderDetails
                                                                    {
                                                                        SalesRecordNumber = lstItem.SalesRecordNumber,
                                                                        UserId = lstItem.UserId,
                                                                        BuyerFullName = lstItem.BuyerFullName,
                                                                        ItemNumber = lstItem.ItemNumber,
                                                                        ItemTitle = lstItem.ItemTitle,
                                                                        SKU = lstItem.SKU,
                                                                        UPC = lstItem.UPC,
                                                                        Quantity = 1,
                                                                        SalePrice = lstItem.SalePrice,
                                                                        ShippingAndHandling = lstItem.ShippingAndHandling,
                                                                        US_TaX = lstItem.US_TaX,
                                                                        TotalPrice = lstItem.TotalPrice,
                                                                        PaymentMethod = lstItem.PaymentMethod,
                                                                        PaidOnDate = lstItem.PaidOnDate,
                                                                        SaleDate = lstItem.SaleDate,
                                                                        ShippedOnDate = lstItem.ShippedOnDate,
                                                                        SaleDateConverted = lstItem.SaleDateConverted,
                                                                        Condition = Log.Condition,
                                                                        Location = Log.Location,
                                                                        AddedDateTime = DateTime.Now,
                                                                        NotFoundInInventory = false,
                                                                        StoreName = Store.StoreName
                                                                    };
                                                                    dbContext.SalesOrderDetails.Add(salesOrder);
                                                                    dbContext.SaveChanges();

                                                                    var logs = dbContext.Logs.Where(x => x.Id == Log.LogId).FirstOrDefault();
                                                                    var logNew = new Logs
                                                                    {
                                                                        LogId = logs.LogId,
                                                                        Print = logs.Print,
                                                                        ProductName = logs.ProductName,
                                                                        UPC = logs.UPC,
                                                                        Platform = logs.Platform,
                                                                        UniqueID = logs.UniqueID,
                                                                        SKU = logs.SKU.ToString(),
                                                                        SalePrice = null,
                                                                        Quantity = -1,
                                                                        Category = logs.Category,
                                                                        Condition = logs.Condition,
                                                                        Location = logs.Location,
                                                                        dateTime = DateTime.Now,
                                                                        TransactionType = "sold",
                                                                        Status = logs.Status,
                                                                        Note = logs.Note
                                                                    };
                                                                    dbContext.Logs.Add(logNew);
                                                                    dbContext.SaveChanges();
                                                                }
                                                            }
                                                            else
                                                            {
                                                                break;
                                                            }
                                                        }
                                                    }

                                                    if (quantity > 0)
                                                    {
                                                        for (int i = 0; i < quantity; i++)
                                                        {
                                                            var salesOrder = new SalesOrderDetails
                                                            {
                                                                SalesRecordNumber = lstItem.SalesRecordNumber,
                                                                UserId = lstItem.UserId,
                                                                BuyerFullName = lstItem.BuyerFullName,
                                                                ItemNumber = lstItem.ItemNumber,
                                                                ItemTitle = lstItem.ItemTitle,
                                                                SKU = lstItem.SKU,
                                                                UPC = lstItem.UPC,
                                                                Quantity = 1,
                                                                SalePrice = lstItem.SalePrice,
                                                                ShippingAndHandling = lstItem.ShippingAndHandling,
                                                                US_TaX = lstItem.US_TaX,
                                                                TotalPrice = lstItem.TotalPrice,
                                                                PaymentMethod = lstItem.PaymentMethod,
                                                                PaidOnDate = lstItem.PaidOnDate,
                                                                SaleDate = lstItem.SaleDate,
                                                                ShippedOnDate = lstItem.ShippedOnDate,
                                                                SaleDateConverted = lstItem.SaleDateConverted,
                                                                Condition = null,
                                                                Location = null,
                                                                AddedDateTime = DateTime.Now,
                                                                NotFoundInInventory = true,
                                                                StoreName = Store.StoreName
                                                            };
                                                            dbContext.SalesOrderDetails.Add(salesOrder);
                                                            dbContext.SaveChanges();
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            ApiLogs("GetOrdersMissedInSalesOrderDetails/AddDataInSalesOrderDetailsTable/Store/" + Store.StoreName, ex.Message, false);
                                        }

                                    DoNotAddDataInSalesOrderDetailsTable:

                                        var x = 0;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ApiLogs("GetOrdersMissedInSalesOrderDetails/UnshippedItems/Store/" + Store.StoreName, ex.Message, false);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ApiLogs("GetOrdersMissedInSalesOrderDetails/Store/" + Store.StoreName, ex.Message, false);
                }
            }
        }

        public async void RefreshEbayListingAndOrders(ApplicationDbContext dbContext)
        {
            ApiLogs("Refresh ebay listing Data", DateTime.Now.ToString(), true);

            await Task.Run(() =>
            {
                eBaySalesOrdersDAL _eBaySalesOrdersDAL = new eBaySalesOrdersDAL();
                ActiveListingHelper activeListingHelper = new ActiveListingHelper();

                _eBaySalesOrdersDAL.GetOrders(dbContext, 200, 0);
                //GetOrdersMissedInSalesOrderDetails(dbContext);
            });
            ApiLogs("Refreshed ebay listing Data(end)", DateTime.Now.ToString(), true);
        }

        public string ReviseEbayActiveListingItemPriceList(string ItemId, double? StartPrice, string Refresh_Token = null)
        {
            // ConstantHelpers.ApiLogs("delay testing before", DateTime.Now.ToString(), true);
            //Thread.Sleep(2000);
            //ConstantHelpers.ApiLogs("delay testing after", DateTime.Now.ToString(), true);
            if (env == prodEnvironment)
            {
                string quantity = "";
                string price = "";

                if (StartPrice != null)
                {
                    price = @"<StartPrice>" + StartPrice + @"</StartPrice>";
                }
                if (Refresh_Token == null || Refresh_Token == "")
                {
                    var token = RefreshEbayToken(ConstantHelpers.RefreshToken);
                    Refresh_Token = token.access_token;
                    ConstantHelpers.ApiLogs("Ebay API Call Revise Item", Refresh_Token, true);

                }
                var client = new RestClient("https://api.ebay.com/ws/api.dll");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-EBAY-API-SITEID", "0");
                request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
                request.AddHeader("X-EBAY-API-CALL-NAME", "ReviseItem");
                request.AddHeader("X-EBAY-API-IAF-TOKEN", Refresh_Token);
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Cookie", "__uzma=cf26fdd6-9fec-48d9-8cea-049d03b0f0ad; __uzmb=1637253491; __uzmc=892282542562; __uzmd=1637326048; __uzme=8194; __uzmf=7f3000e18f2bb8-7447-4f61-abac-0099424e4b6cebe6ccd26280464b25; cid=9yND4MXzwh1wIN61%23267471016; dp1=bpbf/%2320000000000000000000000000004638223fa^u1p/QEBfX0BAX19AQA**6563577a^bl/PK6563577a^; nonsession=CgADKACBlY1d6MzNlNjkyMDYxN2QwYTBmMmNlODI0N2I2ZmZmZmY3NzRrO+fk");
                var body = @"<?xml version=""1.0"" encoding=""utf-8""?>
" + "\n" +
                @"<ReviseItemRequest xmlns=""urn:ebay:apis:eBLBaseComponents"">
" + "\n" +
                @"    <ErrorLanguage>en_US</ErrorLanguage>
" + "\n" +
                @"    <WarningLevel>High</WarningLevel>
" + "\n" +
                @"    <Item>
" + "\n" +
                @"        <!-- Enter the ItemID and the information you want to revise-->
" + "\n" +
                @"        <ItemID>" + ItemId + @"</ItemID>
" + "\n" +
                @"        <!-- <Title>Harry Potter and the Goblet of Fire - First Edition</Title> -->
" + "\n" + price + "\n" + "\n" + quantity + "\n" +
                @"    </Item>
" + "\n" +
                @"</ReviseItemRequest>";
                request.AddParameter("application/xml", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                var ResponseString = response.Content;
                string tempStr = "xmlns=\"urn:ebay:apis:eBLBaseComponents\"";
                if (ResponseString.Contains(tempStr))
                {
                    ResponseString = ResponseString.Replace(tempStr, "");
                }
                //XmlSerializer serializer = new XmlSerializer(typeof(ReviseItemResponse));
                //StringReader str_rdr = new StringReader(ResponseString);
                //ReviseItemResponse outputResult = (ReviseItemResponse)serializer.Deserialize(str_rdr);

                //return outputResult;
                return ResponseString;
            }
            else
            {
                return null;
            }
        }

        public AddItemListingResponse AddItemListing(GET_READY_LOGS_FOR_LISTING_Helper ReadyLogsForListing, ApplicationDbContext dbContext, EbayStores ebayStore)
        {
            if (env == prodEnvironment)
            {
                string baseUrl = "https://idreamtechnology.io";
                AddItemListingResponse restResponse = new AddItemListingResponse();
                bool IsCallEbayAPI = false;
                int RetryCount = 0;

            AfterCallEbayApiToGetConditions:

                string EbayImagesList = "";
                var ebayMappingByCategoryId = dbContext.eBayMapping.Where(x => x.Condition.ToLower() == ReadyLogsForListing.Condition.ToLower() && x.CategoryId == ReadyLogsForListing.CategoryId).FirstOrDefault();
                var ebayMapping = new eBayMapping();
                if (ebayMappingByCategoryId == null)
                {
                    var tempDefault_ebayMapping = dbContext.eBayMapping.Where(x => x.Condition.ToLower() == ReadyLogsForListing.Condition.ToLower() && x.Category.ToLower() == ebayMappingDefaultCategory.ToLower()).FirstOrDefault();
                    if (tempDefault_ebayMapping != null)
                    {
                        ebayMapping = tempDefault_ebayMapping;
                    }
                    else
                    {
                        ebayMapping = CallEbayApiToGetConditions((int)ReadyLogsForListing.CategoryId, ReadyLogsForListing.Condition, ReadyLogsForListing.Category, dbContext);
                    }
                }
                else
                {
                    ebayMapping = ebayMappingByCategoryId;
                }
                if (ebayMapping != null)

                {
                    ReadyLogsForListing.ConditionID = Convert.ToInt32(ebayMapping.ConditionIdListing ?? 0);
                }
                var images = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == ReadyLogsForListing.SKU).Select(x => x.Images).FirstOrDefault();
                if (images != null)
                {

                    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(images);
                    if (imagesArray != null && imagesArray.Count > 0)
                    {
                        for (int i = 0; i < imagesArray.Count; i++)
                        {
                            if (ebayStore.StoreName == "GamerChoice")
                            {
                                EbayImagesList += "<PictureURL>" + baseUrl + imagesArray[i].EditedImageUrl + "</PictureURL>";
                            }
                            else
                            {
                                EbayImagesList += "<PictureURL>" + baseUrl + imagesArray[i].imageUrl + "</PictureURL>";
                            }
                        }
                    }
                }

                ReadyLogsForListing.Images = EbayImagesList;
                var client = new RestClient("https://api.ebay.com/ws/api.dll")
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-EBAY-API-SITEID", "0");
                request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
                request.AddHeader("X-EBAY-API-CALL-NAME", "AddFixedPriceItem");
                request.AddHeader("X-EBAY-API-IAF-TOKEN", ebayStore.AccessToken);
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Cookie", "__uzma=cf26fdd6-9fec-48d9-8cea-049d03b0f0ad; __uzmb=1637253491; __uzmc=892282542562; __uzmd=1637326048; __uzme=8194; __uzmf=7f3000e18f2bb8-7447-4f61-abac-0099424e4b6cebe6ccd26280464b25; cid=9yND4MXzwh1wIN61%23267471016; dp1=bpbf/%232000000000000000000000000000463b80718^u1p/QEBfX0BAX19AQA**65993a98^bl/PK65993a98^; nonsession=CgADKACBlmTqYMzNlNjkyMDYxN2QwYTBmMmNlODI0N2I2ZmZmZmY3NzT7mXOS");
                var body = @"<?xml version=""1.0"" encoding=""utf-8""?>
" + "\n" +
                @"<AddFixedPriceItemRequest xmlns=""urn:ebay:apis:eBLBaseComponents"">     
" + "\n" +
                @"  
" + "\n" +
                @"<ErrorLanguage>en_US</ErrorLanguage>
" + "\n" +
                @"<WarningLevel>High</WarningLevel>
" + "\n" +
                @"<Item>
" + "\n" +
                @"      <SKU>" + ReadyLogsForListing.SKU + @"</SKU>
" + "\n" +
                @"      <InventoryTrackingMethod>SKU</InventoryTrackingMethod>
" + "\n" +
                @"      <ProductListingDetails>
" + "\n" +
                @"      <UPC>" + ReadyLogsForListing.UPC + @"</UPC>
" + "\n" +
                @"      </ProductListingDetails>
" + "\n" +
                @"    <Title>" + ReadyLogsForListing.ProductName + @"</Title>
" + "\n" +
                @"    <Description><![CDATA[" + ReadyLogsForListing.ListingHtml + @"]]></Description>
" + "\n" +
                @"    <ConditionDescription>" + ebayMapping.ConditionDescription + @"</ConditionDescription>
" + "\n" +
                @"<PrimaryCategory>
" + "\n" +
                @"      <CategoryID>" + ReadyLogsForListing.CategoryId + @"</CategoryID>
" + "\n" +
                @"    </PrimaryCategory>" + ReadyLogsForListing.Specifics +
                @"    <StartPrice>" + ReadyLogsForListing.FinalPrice + @"</StartPrice>
" + "\n" +
                @"    <CategoryMappingAllowed>true</CategoryMappingAllowed>
" + "\n" +
                @"    <Country>US</Country>
" + "\n" +
                @"    <Currency>USD</Currency>
" + "\n" +
                @"    <ConditionID>" + ReadyLogsForListing.ConditionID + @"</ConditionID> <!-- 1000 -->
" + "\n" +
                @"    <DispatchTimeMax>3</DispatchTimeMax> <!-- 1000 -->
" + "\n" +
                @"    <ListingDuration>GTC</ListingDuration> <!-- Days_7 -->
" + "\n" +
                @"    <ListingType>FixedPriceItem</ListingType>
" + "\n" +
                @"    <PictureDetails>
" + "\n" +
                 //@"      <PictureURL>" + AddFixedPriceObj.Image + @"</PictureURL>
                 ReadyLogsForListing.Images +
    @"" + "\n" +
                @"    </PictureDetails>
" + "\n" +
                @"    <PostalCode>61705</PostalCode> <!-- 95125 -->
" + "\n" +
                @"    <Quantity>" + ReadyLogsForListing.WareHouseQuantity + @"</Quantity>
" + "\n" +
                @"    <ShippingPackageDetails>  
" + "\n" +
                @"        <MeasurementUnit>English</MeasurementUnit>
" + "\n" +
                @"        <PackageDepth>" + ReadyLogsForListing.skuPackageDepth + @"</PackageDepth>
" + "\n" +
                @"        <ShippingPackage>" + ReadyLogsForListing.SkuPackageType + @"</ShippingPackage>
" + "\n" +
                @"        <PackageLength>" + ReadyLogsForListing.skuPackageLength + @"</PackageLength>
" + "\n" +
                @"        <PackageWidth>" + ReadyLogsForListing.SkuPackageWidth + @"</PackageWidth>
" + "\n" +
                @"        <WeightMajor unit=""" + ReadyLogsForListing.SkuWeightUnit + @""">" + ReadyLogsForListing.SkuWeightMajor + @"</WeightMajor> <!-- <WeightMajor unit=""lbs"">0</WeightMajor>  -->
" + "\n" +
                @"        <WeightMinor unit=""" + ReadyLogsForListing.SkuWeightUnit + @""">" + ReadyLogsForListing.SkuWeightMinor + @"</WeightMinor>  <!-- <WeightMinor unit=""oz"">14</WeightMinor> -->
" + "\n" +
                @"    </ShippingPackageDetails>
" + "\n" +
                @"    
" + "\n" +
                @"    <Site>US</Site>
" + "\n" +
                @"      <!-- If the seller is subscribed to Business Policies, use the <SellerProfiles> Container
" + "\n" +
                @"		     instead of the <ShippingDetails>, <PaymentMethods> and <ReturnPolicy> containers. For help, see the 
" + "\n" +
                @"         API Reference for Business Policies:
" + "\n" +
                @"		     http://developer.ebay.com/Devzone/business-policies/CallRef/index.html -->
" + "\n" +
                @"        <SellerProfiles>
" + "\n" +
                @"      		<SellerShippingProfile>
" + "\n" +
                @"       			 <ShippingProfileName>" + ReadyLogsForListing.SkuShippingProfile + @"</ShippingProfileName>
" + "\n" +
                @"    		  	</SellerShippingProfile>
" + "\n" +
                @"      		<SellerReturnProfile>
" + "\n" +
                @"        			<ReturnProfileID>137280943011</ReturnProfileID>
" + "\n" +
                @"      		</SellerReturnProfile>
" + "\n" +
                @"      		<SellerPaymentProfile>
" + "\n" +
                @"        			<PaymentProfileID>72244421011</PaymentProfileID>
" + "\n" +
                @"      		</SellerPaymentProfile>
" + "\n" +
                @"    </SellerProfiles>  
" + "\n" +
                @" </Item>
" + "\n" +
                @"</AddFixedPriceItemRequest>";
                body = body.Replace("&", "&amp;");
                request.AddParameter("application/xml", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                XmlSerializer serializer = new XmlSerializer(typeof(AddFixedPriceItemResponse));
                StringReader reader = new StringReader(response.Content);
                AddFixedPriceItemResponse ListedItemResponse = (AddFixedPriceItemResponse)serializer.Deserialize(reader);
                ActiveListingHelper activeListingHelper = new ActiveListingHelper();
                int SuccessCount = 0;
                if (ListedItemResponse.Ack != "Failure")
                {
                    SuccessCount++;
                    var existingEfActiveListing = dbContext.EF_Active_Listings.FirstOrDefault(ef => ef.SKU == ListedItemResponse.SKU);
                    if (existingEfActiveListing == null)
                    {
                        EF_Active_Listings ActiveListing = new EF_Active_Listings
                        {
                            SKU = ListedItemResponse.SKU,
                            ItemId = ListedItemResponse.ItemID,
                            Title = ReadyLogsForListing.ProductName,
                            BuyItNowPrice = ReadyLogsForListing.FinalPrice,
                            Quantity = ReadyLogsForListing.WareHouseQuantity,
                            CurrentPrice = ReadyLogsForListing.FinalPrice,
                            QuantityAvailable = ReadyLogsForListing.WareHouseQuantity,
                            StartDate = ListedItemResponse.StartTime,
                            eBayUrl = "ebay.com/itm/" + ListedItemResponse.ItemID, // hardcode get from ebay website
                            UpdatedDateTime = DateTime.Now,
                            Store = ebayStore.StoreName,
                            CategoryId = ReadyLogsForListing.CategoryId,
                            UpdateOnEbayCheck = 0
                        };
                        activeListingHelper.AddActiveListing(ActiveListing, dbContext);
                    }
                    else
                    {
                        existingEfActiveListing.SKU = ListedItemResponse.SKU;
                        existingEfActiveListing.ItemId = ListedItemResponse.ItemID;
                        existingEfActiveListing.Title = ReadyLogsForListing.ProductName;
                        existingEfActiveListing.BuyItNowPrice = ReadyLogsForListing.FinalPrice;
                        existingEfActiveListing.Quantity = ReadyLogsForListing.WareHouseQuantity;
                        existingEfActiveListing.CurrentPrice = ReadyLogsForListing.FinalPrice;
                        existingEfActiveListing.QuantityAvailable = ReadyLogsForListing.WareHouseQuantity;
                        existingEfActiveListing.StartDate = ListedItemResponse.StartTime;
                        existingEfActiveListing.eBayUrl = "ebay.com/itm/" + ListedItemResponse.ItemID; // hardcode get from ebay website
                        existingEfActiveListing.UpdatedDateTime = DateTime.Now;
                        existingEfActiveListing.Store = ebayStore.StoreName;
                        existingEfActiveListing.CategoryId = ReadyLogsForListing.CategoryId;
                        existingEfActiveListing.UpdateOnEbayCheck = 0;
                    }
                    EF_Active_ListingDate eF_Active_ListingDate = new EF_Active_ListingDate
                    {
                        SKU = ListedItemResponse.SKU,
                        StartDate = ListedItemResponse.StartTime,
                        Store = ebayStore.StoreName
                    };
                    dbContext.EF_Active_ListingDate.Add(eF_Active_ListingDate);

                    ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                    {
                        SKU = ReadyLogsForListing.SKU,
                        ItemId = ListedItemResponse.ItemID,
                        ProductName = ReadyLogsForListing.ProductName,
                        Quantity = (int)ReadyLogsForListing.WareHouseQuantity,
                        Condition = ReadyLogsForListing.Condition,
                        Category = ReadyLogsForListing.Category,
                        AddedDateTime = DateTime.Now,
                        StoreName = ebayStore.StoreName
                    };

                    dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                    dbContext.SaveChanges();
                    restResponse.Id = ActiveListingLogsObj.Id;
                    restResponse.status = true;
                    return restResponse;
                }
                else
                {
                    int Id;
                    string errorString = "SKU: " + ReadyLogsForListing.SKU + "\n";
                    foreach (var error in ListedItemResponse.Errors)
                    {
                        if (error.SeverityCode == "Error")
                        {
                            if (error.ErrorCode == "21916883" && IsCallEbayAPI == false) // invalid condition 
                            {
                                CallEbayApiToGetConditions((int)ReadyLogsForListing.CategoryId, ReadyLogsForListing.Condition, ReadyLogsForListing.Category, dbContext);
                                if (RetryCount < 2)
                                {
                                    RetryCount++;
                                    goto AfterCallEbayApiToGetConditions;
                                }
                            }
                            ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                            {
                                SKU = ReadyLogsForListing.SKU,
                                ShortError = error.ShortMessage,
                                LongError = error.LongMessage,
                                ErrorCode = error.ErrorCode,
                                AddedDateTime = DateTime.Now,
                                Quantity = 0,
                                StoreName = ebayStore.StoreName
                            };
                            dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                            dbContext.SaveChanges();
                            Id = ActiveListingLogsObj.Id;
                            errorString += "Error Message: " + error.LongMessage + "\n";
                            errorString += "Error Code: " + error.ErrorCode + "\n";
                            restResponse.Id = Id;
                        }
                    }
                    restResponse.status = false;
                    return restResponse;
                }
            }
            else
            {
                return null;
            }
        }

        public AddItemListingResponse ReviseFixedPriceItem(GET_READY_LOGS_FOR_LISTING_Helper ReadyLogsForListing, ApplicationDbContext dbContext, EbayStores ebayStore)
        {
            if (env == prodEnvironment)
            {
                string baseUrl = "https://idreamtechnology.io";
                string EbayImagesList = "";
                AddItemListingResponse restResponse = new AddItemListingResponse();
                bool IsCallEbayAPI = false;

            AfterCallEbayApiToGetConditions:

                var ebayMappingByCategoryId = dbContext.eBayMapping.Where(x => x.Condition.ToLower() == ReadyLogsForListing.Condition.ToLower() && x.CategoryId == ReadyLogsForListing.CategoryId).FirstOrDefault();
                var ebayMapping = new eBayMapping();
                if (ebayMappingByCategoryId == null)
                {
                    var tempDefault_ebayMapping = dbContext.eBayMapping.Where(x => x.Condition.ToLower() == ReadyLogsForListing.Condition.ToLower() && x.Category.ToLower() == ebayMappingDefaultCategory.ToLower()).FirstOrDefault();
                    if (tempDefault_ebayMapping != null)
                    {
                        ebayMapping = tempDefault_ebayMapping;
                    }
                    else
                    {
                        ebayMapping = CallEbayApiToGetConditions((int)ReadyLogsForListing.CategoryId, ReadyLogsForListing.Condition, ReadyLogsForListing.Category, dbContext);
                    }
                }
                else
                {
                    ebayMapping = ebayMappingByCategoryId;
                }
                if (ebayMapping != null)
                {
                    ReadyLogsForListing.ConditionID = Convert.ToInt32(ebayMapping.ConditionIdListing ?? 0);
                }
                var images = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == ReadyLogsForListing.SKU).Select(x => x.Images).FirstOrDefault();
                if (images != null)
                {
                    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(images);
                    if (imagesArray != null && imagesArray.Count > 0)
                    {
                        for (int i = 0; i < imagesArray.Count; i++)
                        {
                            if (ebayStore.StoreName == "GamerChoice")
                            {
                                EbayImagesList += "<PictureURL>" + baseUrl + imagesArray[i].EditedImageUrl + "</PictureURL>";
                            }
                            else
                            {
                                EbayImagesList += "<PictureURL>" + baseUrl + imagesArray[i].imageUrl + "</PictureURL>";
                            }
                        }
                    }
                }

                ReadyLogsForListing.Images = EbayImagesList;
                var client = new RestClient("https://api.ebay.com/ws/api.dll")
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-EBAY-API-SITEID", "0");
                request.AddHeader("X-EBAY-API-COMPATIBILITY-LEVEL", "967");
                request.AddHeader("X-EBAY-API-CALL-NAME", "ReviseFixedPriceItem");
                request.AddHeader("X-EBAY-API-IAF-TOKEN", ebayStore.AccessToken);
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**663b19d6^bl/US663b19d6^; nonsession=CgADKACBmOxnWODc5YTcxMGMxN2YwYWJlMzU3MTY4MDVhZmZmZmQ2OWPUjL3W");
                var body = @"<?xml version=""1.0"" encoding=""utf-8""?>
" + "\n" +
                @"<ReviseFixedPriceItemRequest xmlns=""urn:ebay:apis:eBLBaseComponents"">
" + "\n" +
                @"    <Item>
" + "\n" +
                @"        <CategoryMappingAllowed>true</CategoryMappingAllowed>
" + "\n" +
                @"        <ConditionDescription>" + ebayMapping.ConditionDescription + @"</ConditionDescription>
" + "\n" +
                @"        <ConditionID>" + ReadyLogsForListing.ConditionID + @"</ConditionID>
" + "\n" +
                @"        <Country>US</Country>
" + "\n" +
                @"        <Description><![CDATA[" + ReadyLogsForListing.ListingHtml + @"]]></Description>
" + "\n" +
                @"        <DispatchTimeMax>3</DispatchTimeMax>
" + "\n" +
                @"        <ItemID>" + ReadyLogsForListing.ItemId + @"</ItemID>
" + "\n" +
                            ReadyLogsForListing.Specifics + @"
" + "\n" +
                @"        <ListingDuration>GTC</ListingDuration>
" + "\n" +
                @"        <PictureDetails>
" + "\n" +
                                ReadyLogsForListing.Images + @"
" + "\n" +
                @"        </PictureDetails>
" + "\n" +
                @"        <PostalCode>" + ebayStore.MerchantLocationKey.Replace("US_", "") + @"</PostalCode>
" + "\n" +
                @"        <PrimaryCategory>
" + "\n" +
                @"            <CategoryID>" + ReadyLogsForListing.CategoryId + @"</CategoryID>
" + "\n" +
                @"        </PrimaryCategory>
" + "\n" +
                @"        <ProductListingDetails>
" + "\n" +
                @"            <UPC>" + ReadyLogsForListing.UPC + @"</UPC>
" + "\n" +
                @"        </ProductListingDetails>
" + "\n" +
                @"        <Quantity>" + ReadyLogsForListing.WareHouseQuantity + @"</Quantity>
" + "\n" +
                @"        <SellerProfiles>
" + "\n" +
                @"            <SellerPaymentProfile>
" + "\n" +
                @"                <PaymentProfileID>" + ebayStore.PaymentPolicyId + @"</PaymentProfileID>
" + "\n" +
                @"            </SellerPaymentProfile>
" + "\n" +
                @"            <SellerReturnProfile>
" + "\n" +
                @"                <ReturnProfileID>" + ebayStore.ReturnPolicyId + @"</ReturnProfileID>
" + "\n" +
                @"            </SellerReturnProfile>
" + "\n" +
                @"            <SellerShippingProfile>
" + "\n" +
                @"                <ShippingProfileName>" + ReadyLogsForListing.SkuShippingProfile + @"</ShippingProfileName>
" + "\n" +
                @"            </SellerShippingProfile>
" + "\n" +
                @"        </SellerProfiles>
" + "\n" +
                @"        <ShippingPackageDetails>
" + "\n" +
                @"            <MeasurementUnit>English</MeasurementUnit>
" + "\n" +
                @"            <PackageDepth>" + ReadyLogsForListing.skuPackageDepth + @"</PackageDepth>
" + "\n" +
                @"            <PackageLength>" + ReadyLogsForListing.skuPackageLength + @"</PackageLength>
" + "\n" +
                @"            <PackageWidth>" + ReadyLogsForListing.SkuPackageWidth + @"</PackageWidth>
" + "\n" +
                @"            <ShippingPackage>" + ReadyLogsForListing.SkuPackageType + @"</ShippingPackage>
" + "\n" +
                @"            <WeightMajor unit=""" + ReadyLogsForListing.SkuWeightUnit + @""">" + ReadyLogsForListing.SkuWeightMajor + @"</WeightMajor>
" + "\n" +
                @"            <WeightMinor unit=""" + ReadyLogsForListing.SkuWeightUnit + @""">" + ReadyLogsForListing.SkuWeightMinor + @"</WeightMinor>
" + "\n" +
                @"        </ShippingPackageDetails>
" + "\n" +
                @"        <SKU>" + ReadyLogsForListing.SKU + @"</SKU>
" + "\n" +
                @"        <StartPrice>" + ReadyLogsForListing.FinalPrice + @"</StartPrice>
" + "\n" +
                @"        <Title>" + ReadyLogsForListing.ProductName + @"</Title>
" + "\n" +
                @"    </Item>
" + "\n" +
                @"    <!-- Standard Input Fields -->
" + "\n" +
                @"    <ErrorLanguage>en_US</ErrorLanguage>
" + "\n" +
                @"    <WarningLevel>High</WarningLevel>
" + "\n" +
                @"</ReviseFixedPriceItemRequest>";
                request.AddParameter("application/xml", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                XmlSerializer serializer = new XmlSerializer(typeof(ReviseFixedPriceItemResponse));
                StringReader reader = new StringReader(response.Content);
                ReviseFixedPriceItemResponse ReviseItemResponse = (ReviseFixedPriceItemResponse)serializer.Deserialize(reader);
                //return ReviseItemResponse;
                int SuccessCount = 0;
                if (ReviseItemResponse.Ack != "Failure")
                {
                    SuccessCount++;
                    ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                    {
                        SKU = ReadyLogsForListing.SKU,
                        ItemId = ReviseItemResponse.ItemID,
                        ProductName = ReadyLogsForListing.ProductName,
                        Quantity = (int)ReadyLogsForListing.WareHouseQuantity,
                        Condition = ReadyLogsForListing.Condition,
                        Category = ReadyLogsForListing.Category,
                        AddedDateTime = DateTime.Now,
                        StoreName = ebayStore.StoreName
                    };

                    dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                    dbContext.SaveChanges();
                    restResponse.Id = ActiveListingLogsObj.Id;
                    restResponse.status = true;
                    return restResponse;
                }
                else
                {
                    int Id;
                    string errorString = "SKU: " + ReadyLogsForListing.SKU + "\n";
                    //foreach (
                    var error = ReviseItemResponse.Errors;
                    {
                        if (error.SeverityCode == "Error")
                        {
                            if (error.ErrorCode == "21916883" && IsCallEbayAPI == false) // invalid condition 
                            {
                                CallEbayApiToGetConditions((int)ReadyLogsForListing.CategoryId, ReadyLogsForListing.Condition, ReadyLogsForListing.Category, dbContext);
                                goto AfterCallEbayApiToGetConditions;
                            }
                            ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                            {
                                SKU = ReadyLogsForListing.SKU,
                                ShortError = error.ShortMessage,
                                LongError = error.LongMessage,
                                ErrorCode = error.ErrorCode,
                                AddedDateTime = DateTime.Now,
                                Quantity = 0,
                                StoreName = ebayStore.StoreName
                            };
                            dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                            dbContext.SaveChanges();
                            Id = ActiveListingLogsObj.Id;
                            errorString += "Error Message: " + error.LongMessage + "\n";
                            errorString += "Error Code: " + error.ErrorCode + "\n";
                            restResponse.Id = Id;
                        }
                    }
                    restResponse.status = false;
                    return restResponse;
                }
            }
            else
            {
                return null;
            }
        }

        public GetItemConditionsList GetItemConditionsByCategoryId(int categoryId)
        {
            var store = constantHelpers.GetAllEbayStores().FirstOrDefault();
            var client = new RestClient("https://api.ebay.com/sell/metadata/v1/marketplace/EBAY_US/get_item_condition_policies?filter=categoryIds:{" + categoryId + "}")
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", "Bearer " + store.AccessToken);
            request.AddHeader("Cookie", "__uzma=cf26fdd6-9fec-48d9-8cea-049d03b0f0ad; __uzmb=1637253491; __uzmc=892282542562; __uzmd=1637326048; __uzme=8194; __uzmf=7f3000e18f2bb8-7447-4f61-abac-0099424e4b6cebe6ccd26280464b25; cid=9yND4MXzwh1wIN61%23267471016; dp1=bpbf/%232000000000000000000000000000463ca3cd0^u1p/QEBfX0BAX19AQA**65ab7050^bl/PK65ab7050^; ebay=%5Esbf%3D%23%5E; nonsession=CgADKACBlq3BQMzNlNjkyMDYxN2QwYTBmMmNlODI0N2I2ZmZmZmY3NzSKo1zJ");
            IRestResponse response = client.Execute(request);

            var x = response.Content;
            var GetItemConditionsResponse = JsonConvert.DeserializeObject<GetItemConditionsList>(response.Content);
            return GetItemConditionsResponse;
        }

        #region eBay API Response Classes
        public class AddItemListingResponse
        {
            public bool status { get; set; }
            public int Id { get; set; }
        }
        public class TokenResponse
        {
            public string access_token { get; set; }
            public int expires_in { get; set; }
            public string refresh_token { get; set; }
            public int refresh_token_expires_in { get; set; }
            public string token_type { get; set; }
        }

        public class RefreshTokenResponse
        {
            public string access_token { get; set; }
            public int expires_in { get; set; }
            public string token_type { get; set; }
        }
        #endregion

        #region Inventory APIs
        /// <summary>
        /// Create or Update Inventory Item on Ebay upto 25 Items in Single Request
        /// </summary>
        /// <param name="bulkCreateInventoryItemRequest"></param>
        /// <param name="dbContext"></param>
        /// <param name="Access_token"></param>
        /// <returns>CreateInventoryItemResponses</returns>
        public CreateInventoryItemResponses BulkCreateOrUpdateInventoryItem(BulkCreateInventoryItemRequest bulkCreateInventoryItemRequest, ApplicationDbContext dbContext, string Access_token)
        {
            BulkCreateInventoryItemRequest bulkCreateInventoryItemRequestTemp = new BulkCreateInventoryItemRequest
            {
                createInventoryItemRequests = new List<CreateInventoryItemRequest>()
            };
            CreateInventoryItemResponses CreateInventoryItemResponseList = new CreateInventoryItemResponses
            {
                responses = new List<CreateInventoryItemResponse>(),
                errors = new List<CreateInventoryItemError>(),
                warnings = new List<CreateInventoryItemWarning>()
            };

            bulkCreateInventoryItemRequestTemp.createInventoryItemRequests = bulkCreateInventoryItemRequest.createInventoryItemRequests;

            EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext);
            int FailCount = 0;
        AfterCallEbayApiToGetConditions:
            var Item = "";
            foreach (var createInventoryItemRequest in bulkCreateInventoryItemRequestTemp.createInventoryItemRequests.Distinct())
            {
                var ebayMappingByCategoryId = dbContext.eBayMapping.Where(x => x.Condition.ToLower() == createInventoryItemRequest.condition.ToLower() && x.CategoryId == createInventoryItemRequest.CategoryID).FirstOrDefault();
                var ebayMapping = new eBayMapping();
                if (ebayMappingByCategoryId == null)
                {
                    var tempDefault_ebayMapping = dbContext.eBayMapping.Where(x => x.Condition.ToLower() == createInventoryItemRequest.condition.ToLower() && x.Category.ToLower() == ConstantHelpers.ebayMappingDefaultCategory.ToLower()).FirstOrDefault();
                    if (tempDefault_ebayMapping != null)
                    {
                        ebayMapping = tempDefault_ebayMapping;
                    }
                    else
                    {
                        ebayMapping = CallEbayApiToGetConditions(createInventoryItemRequest.CategoryID, createInventoryItemRequest.condition, createInventoryItemRequest.Category, dbContext);
                    }
                }
                else
                {
                    ebayMapping = ebayMappingByCategoryId;
                }
                if (ebayMapping != null)
                {
                    createInventoryItemRequest.ConditionID = Convert.ToInt32(ebayMapping.ConditionIdListing ?? 0);
                    createInventoryItemRequest.conditionDescription = ebayMapping.ConditionDescription;
                    createInventoryItemRequest.eBayConditionEnum = ebayMapping.eBayConditionEnum;
                }
                string splittedUPC = null;
                if (createInventoryItemRequest.product.upc[0].Contains("|"))
                {
                    splittedUPC = createInventoryItemRequest.product.upc[0].Split("|")[0];
                }
                else
                {
                    splittedUPC = createInventoryItemRequest.product.upc[0];
                }
                Item += @"{" + "\n" +
                @"    ""availability"": {" + "\n" +
                @"        ""shipToLocationAvailability"": {" + "\n" +
                @"            ""quantity"": """ + createInventoryItemRequest.availability.shipToLocationAvailability.quantity.Trim() + "\"" + "\n" +
                @"        }" + "\n" +
                @"    }," + "\n" +
                @"    ""condition"": """ + createInventoryItemRequest.eBayConditionEnum.Trim() + "\"," + "\n" +
                @"    ""conditionDescription"": """ + createInventoryItemRequest.conditionDescription.Trim() + "\"," + "\n" +
                @"    ""locale"": ""en_US""," + "\n" +
                @"    ""packageWeightAndSize"": {" + "\n" +
                @"        ""dimensions"": {" + "\n" +
                @"            ""height"": """ + createInventoryItemRequest.packageWeightAndSize.dimensions.height.Trim() + "\"," + "\n" +
                @"            ""length"": """ + createInventoryItemRequest.packageWeightAndSize.dimensions.length.Trim() + "\"," + "\n" +
                @"            ""unit"": """ + createInventoryItemRequest.packageWeightAndSize.dimensions.unit.Trim() + "\"," + "\n" +
                @"            ""width"": """ + createInventoryItemRequest.packageWeightAndSize.dimensions.width.Trim() + "\"" + "\n" +
                @"        }," + "\n" +
                @"        ""packageType"": """ + createInventoryItemRequest.packageWeightAndSize.packageType.Trim() + "\"," + "\n" +
                @"        ""weight"": {" + "\n" +
                @"            ""unit"": """ + createInventoryItemRequest.packageWeightAndSize.weight.unit.Trim() + "\"," + "\n" +
                @"            ""value"": """ + createInventoryItemRequest.packageWeightAndSize.weight.value.Trim() + "\"" + "\n" +
                @"        }" + "\n" +
                @"    }," + "\n" +
                @"    ""product"": {" + "\n" +
                @"        ""aspects"":       {" + createInventoryItemRequest.product.aspect + "" +
                "}," + "\n" +
                @"        ""description"": """ + createInventoryItemRequest.conditionDescription.Trim() + "\"," + "\n" +
                @"        ""imageUrls"": [" + "\n" +
                @"            " + createInventoryItemRequest.product.imageUrls[0] + "" + "\n" +
                @"        ]," + "\n" +
                @"        ""title"": """ + createInventoryItemRequest.product.title.Trim() + "\"," + "\n" +
                @"        ""upc"": [" + "\n" +
                @"            " + "\"" + splittedUPC.Trim() + "\"" + "" + "\n" +
                @"        ]" + "\n" +
                @"    }, ""sku"": """ + createInventoryItemRequest.sku.Trim() + "\"" + "\n" +
                @"},";
            }

            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/bulk_create_or_replace_inventory_item")
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Bearer " + Access_token);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65bce46c^; ebay=%5Esbf%3D%23%5E");
            var body = @"{" + "\n" +
            @"    ""requests"": [" + "\n" + Item.Remove(Item.Length - 1) +
            @"    ]" + "\n" +
            @"}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            var CreateInventoryItemResponseObj = JsonConvert.DeserializeObject<CreateInventoryItemResponses>(response.Content);
            var bulkCreateInventoryItemRequestError = new BulkCreateInventoryItemRequest
            {
                createInventoryItemRequests = new List<CreateInventoryItemRequest>()
            };
            if (CreateInventoryItemResponseObj.responses != null)
            {
                for (int i = 0; i < CreateInventoryItemResponseObj.responses.Count(); i++)
                {
                    if (CreateInventoryItemResponseObj.responses[i].statusCode == 200)
                    {
                        CreateInventoryItemResponseList.responses.Add(CreateInventoryItemResponseObj.responses[i]);
                    }
                    else if (CreateInventoryItemResponseObj.responses[i].errors.Any(x => x.errorId == 25021) && FailCount < 2)
                    {
                        var ObjToGetConditions = bulkCreateInventoryItemRequestTemp.createInventoryItemRequests.Where(x => x.sku == CreateInventoryItemResponseObj.responses[i].sku).FirstOrDefault();
                        CallEbayApiToGetConditions(ObjToGetConditions.CategoryID, ObjToGetConditions.condition, ObjToGetConditions.Category, dbContext);
                        bulkCreateInventoryItemRequestError.createInventoryItemRequests.Add(ObjToGetConditions);
                    }
                    else
                    {
                        CreateInventoryItemResponseList.responses.Add(CreateInventoryItemResponseObj.responses[i]);
                    }
                }
                if (bulkCreateInventoryItemRequestError.createInventoryItemRequests.Count > 0)
                {
                    if (FailCount <= 2)
                    {
                        FailCount++;
                        bulkCreateInventoryItemRequestTemp = new BulkCreateInventoryItemRequest
                        {
                            createInventoryItemRequests = new List<CreateInventoryItemRequest>()
                        };
                        bulkCreateInventoryItemRequestTemp.createInventoryItemRequests = bulkCreateInventoryItemRequestError.createInventoryItemRequests;
                        goto AfterCallEbayApiToGetConditions;
                    }
                }
            }
            else if (CreateInventoryItemResponseObj.errors.Count > 0)
            {
                foreach (var error in CreateInventoryItemResponseObj.errors)
                {
                    CreateInventoryItemResponseList.errors.Add(error);
                }
            }
            else if (CreateInventoryItemResponseObj.warnings.Count > 0)
            {
                foreach (var warning in CreateInventoryItemResponseObj.warnings)
                {
                    CreateInventoryItemResponseList.warnings.Add(warning);
                }
            }
            return CreateInventoryItemResponseList;
        }

        /// <summary>
        /// Create offer of Item of Ebay Inventory Item upto 25 Items in Single Request
        /// </summary>
        /// <param name="bulkCreateOfferRequest"></param>
        /// <param name="Access_token"></param>
        /// <returns>BulkCreateOfferResponse</returns>
        public BulkCreateOfferResponse BulkCreateOffer(BulkCreateOfferRequest bulkCreateOfferRequest, EbayStores ebayStores)
        {
            var SingleOffer = "";
            foreach (var createOfferRequest in bulkCreateOfferRequest.createOfferRequests)
            {
                SingleOffer += @"{" + "\n" +
                @"    ""availableQuantity"": " + createOfferRequest.availableQuantity + "," + "\n" +
                @"    ""categoryId"": """ + createOfferRequest.categoryId + "\"," + "\n" +
                @"    ""format"": """ + ListingType + "\"," + "\n" +
                @"    ""hideBuyerDetails"": true," + "\n" +
                @"    ""includeCatalogProductDetails"": false," + "\n" +
                @"    ""listingDescription"": """ + createOfferRequest.listingDescription + "\"," + "\n" +
                @"    ""listingDuration"": """ + listingDuration + "\"," + "\n" +
                @"    ""listingPolicies"": {" + "\n" +
                @"        ""fulfillmentPolicyId"": """ + createOfferRequest.listingPolicies.fulfillmentPolicyId + "\"," + "\n" +
                @"        ""paymentPolicyId"": """ + ebayStores.PaymentPolicyId + "\"," + "\n" +
                @"        ""returnPolicyId"": """ + ebayStores.ReturnPolicyId + "\"" + "\n" +
                @"    }," + "\n" +
                @"    ""marketplaceId"": """ + marketplaceId + "\"," + "\n" +
                @"    ""merchantLocationKey"": """ + ebayStores.MerchantLocationKey + "\"," + "\n" +
                @"    ""pricingSummary"": {" + "\n" +
                @"        ""price"": {" + "\n" +
                @"            ""currency"": """ + Currency + "\"," + "\n" +
                @"            ""value"": """ + createOfferRequest.pricingSummary.price.value + "\"" + "\n" +
                @"        }" + "\n" +
                @"    }," + "\n" +
                @"    ""sku"": """ + createOfferRequest.sku + "\"" + "\n" +
                @"},";
            }
            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/bulk_create_offer")
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Bearer " + ebayStores.AccessToken);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65bd0081^");
            var body = @"{" + "\n" +
            @"    ""requests"": [" + "\n" + SingleOffer.Remove(SingleOffer.Length - 1) +
            @"    ]" + "\n" +
            @"}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            var BulkCreateOfferResponseObj = JsonConvert.DeserializeObject<BulkCreateOfferResponse>(response.Content);
            return BulkCreateOfferResponseObj;
        }

        /// <summary>
        /// Update offer of Item of Ebay Inventory Item
        /// </summary>
        /// <param name="CreateOfferRequest"></param>
        /// <param name="Access_token"></param>
        /// <param name="OfferId"></param>
        /// <returns>BulkOfferResponse</returns>
        public BulkOfferResponse UpdateOffer(CreateOfferRequest CreateOfferRequest, string Access_token, string OfferId)
        {
            var SingleOffer = @"{" + "\n" +
                @"    ""availableQuantity"": " + CreateOfferRequest.availableQuantity + "," + "\n" +
                @"    ""categoryId"": """ + CreateOfferRequest.categoryId + "\"," + "\n" +
                @"    ""format"": """ + ListingType + "\"," + "\n" +
                @"    ""hideBuyerDetails"": true," + "\n" +
                @"    ""includeCatalogProductDetails"": false," + "\n" +
                @"    ""listingDescription"": """ + CreateOfferRequest.listingDescription + "\"," + "\n" +
                @"    ""listingDuration"": """ + listingDuration + "\"," + "\n" +
                @"    ""listingPolicies"": {" + "\n" +
                @"        ""fulfillmentPolicyId"": """ + CreateOfferRequest.listingPolicies.fulfillmentPolicyId + "\"," + "\n" +
                @"        ""paymentPolicyId"": """ + paymentPolicyId + "\"," + "\n" +
                @"        ""returnPolicyId"": """ + returnPolicyId + "\"" + "\n" +
                @"    }," + "\n" +
                @"    ""marketplaceId"": """ + marketplaceId + "\"," + "\n" +
                @"    ""merchantLocationKey"": """ + merchantLocationKey + "\"," + "\n" +
                @"    ""pricingSummary"": {" + "\n" +
                @"        ""price"": {" + "\n" +
                @"            ""currency"": """ + Currency + "\"," + "\n" +
                @"            ""value"": """ + CreateOfferRequest.pricingSummary.price.value + "\"" + "\n" +
                @"        }" + "\n" +
                @"    }," + "\n" +
                @"    ""sku"": """ + CreateOfferRequest.sku + "\"" + "\n" +
                @"}";

            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/offer/" + OfferId)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.PUT);
            request.AddHeader("Content-Language", "en-US");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Bearer " + Access_token);

            var body = @"{" + "\n" +
            @"    ""requests"": [" + "\n" + SingleOffer +
            @"    ]" + "\n" +
            @"}";
            request.AddParameter("application/json", SingleOffer, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            var BulkCreateOfferResponseObj = JsonConvert.DeserializeObject<BulkOfferResponse>(response.Content);
            return BulkCreateOfferResponseObj;
        }

        /// <summary>
        /// Publish offers upto 25 Offers in Single Request
        /// </summary>
        /// <param name="offerIds"></param>
        /// <param name="Access_token"></param>
        /// <returns>BulkPublishOfferResponse</returns>
        public BulkPublishOfferResponse BulkPublishOffer(List<string> offerIds, string Access_token)
        {
            var Offer = "";
            foreach (var offerId in offerIds)
            {
                Offer += "{ \"offerId\": \"" + offerId.Trim() + "\" },";
            }
            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/bulk_publish_offer")
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Bearer " + Access_token);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65bdef11^; ebay=%5Esbf%3D%23%5E");
            var body = @"{" + "\n" +
            @"    ""requests"": [" + "\n" + Offer.Remove(Offer.Length - 1) +
            @"    ]" + "\n" +
            @"}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            var BulkPublishOfferResponseObj = JsonConvert.DeserializeObject<BulkPublishOfferResponse>(response.Content);
            return BulkPublishOfferResponseObj;
        }

        /// <summary>
        /// Bulk Update Price and Quantity on eBay Active Listing
        /// </summary>
        /// <param name="bulkUpdatePriceQuantityRequest"></param>
        /// <param name="Access_token"></param>
        /// <returns>List of BulkUpdatePriceQuantityResponses</returns>
        public List<BulkUpdatePriceQuantityResponses> BulkUpdatePriceQuantity(BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantityRequest, string Access_token)
        {
            List<BulkUpdatePriceQuantityResponses> bulkUpdatePriceQuantityResponses = new List<BulkUpdatePriceQuantityResponses>();
            int Count = bulkUpdatePriceQuantityRequest.requests.Count();
            decimal NoOfCalls = Math.Ceiling((decimal)Count / 25);
            int Skip = 0;
            for (int i = 0; i < NoOfCalls; i++)
            {
                var bulk = bulkUpdatePriceQuantityRequest.requests.Skip(Skip).Take(25).ToList();
                var Obj = "";
                foreach (var requests in bulk)
                {
                    if (!string.IsNullOrEmpty(requests.offers.availableQuantity) && !string.IsNullOrEmpty(requests.offers.price.value))
                    {
                        Obj += @"{
                    " + "\n" +
                        @"    ""offers"": [
                    " + "\n" +
                        @"        {
                    " + "\n" +
                        @"            ""availableQuantity"": " + Convert.ToInt32(requests.offers.availableQuantity) + "," + "\n" +
                        @"            ""offerId"": """ + requests.offers.offerId + "\", " + "\n" +
                        @"            ""price"": {
                    " + "\n" +
                        @"                ""currency"": """ + requests.offers.price.currency + "\", " + "\n" +
                        @"                ""value"": """ + requests.offers.price.value + "\" " + "\n" +
                        @"            }
                    " + "\n" +
                        @"        }
                    " + "\n" +
                        @"    ]
                    " + "\n" +
                        @"},";
                    }
                    else if (!string.IsNullOrEmpty(requests.offers.availableQuantity))
                    {
                        Obj += @"{
                    " + "\n" +
                        @"    ""offers"": [
                    " + "\n" +
                        @"        {
                    " + "\n" +
                        @"            ""availableQuantity"": " + Convert.ToInt32(requests.offers.availableQuantity) + "," + "\n" +
                        @"            ""offerId"": """ + requests.offers.offerId + "\" " + "\n" +
                        @"        }
                    " + "\n" +
                        @"    ]
                    " + "\n" +
                        @"},";
                    }
                    else if (!string.IsNullOrEmpty(requests.offers.price.value))
                    {
                        Obj += @"{
                    " + "\n" +
                        @"    ""offers"": [
                    " + "\n" +
                        @"        {
                    " + "\n" +
                        @"            ""offerId"": """ + requests.offers.offerId + "\", " + "\n" +
                        @"            ""price"": {
                    " + "\n" +
                        @"                ""currency"": """ + requests.offers.price.currency + "\", " + "\n" +
                        @"                ""value"": """ + requests.offers.price.value + "\" " + "\n" +
                        @"            }
                    " + "\n" +
                        @"        }
                    " + "\n" +
                        @"    ]
                    " + "\n" +
                        @"},";
                    }
                }
                var client = new RestClient("https://api.ebay.com/sell/inventory/v1/bulk_update_price_quantity")
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Authorization", "Bearer " + Access_token);
                request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65bf3b07^; ebay=%5Esbf%3D%23%5E");
                var body = @"{
            " + "\n" +
                @"    ""requests"": [ " + Obj.Remove(Obj.Length - 1) + " " + "\n" +
                @"    ]
            " + "\n" +
                @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                var BulkUpdatePriceQuantityResponsesObj = JsonConvert.DeserializeObject<BulkUpdatePriceQuantityResponses>(response.Content);
                bulkUpdatePriceQuantityResponses.Add(BulkUpdatePriceQuantityResponsesObj);
                Skip += 25;
            }

            return bulkUpdatePriceQuantityResponses;
        }

        /// <summary>
        /// Delete Inventory Item from eBay
        /// </summary>
        /// <param name="SKU"></param>
        /// <param name="Access_token"></param>
        public void DeleteInventoryItem(string SKU, string Access_token)
        {
            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/inventory_item/" + SKU)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.DELETE);
            request.AddHeader("Authorization", "Bearer " + Access_token);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65bc865b^; ebay=%5Esbf%3D%23%5E");
            var abc = client.Execute(request);
        }

        /// <summary>
        /// Delete Offer from eBay 
        /// </summary>
        /// <param name="offerId"></param>
        /// <param name="Access_token"></param>
        public void DeleteOffer(string offerId, string Access_token)
        {
            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/offer/" + offerId)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.DELETE);
            request.AddHeader("Authorization", "Bearer " + Access_token);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65bc8bf7^; ebay=%5Esbf%3D%23%5E");
            client.Execute(request);
        }

        public InventoryItems GetInventoryItems(int limit, int offset, string Access_token)
        {
            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/inventory_item?limit=" + limit + "&offset=" + offset)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Bearer " + Access_token);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65b26d35^; ebay=%5Esbf%3D%23%5E");
            IRestResponse response = client.Execute(request);
            var InventoryItemsObj = JsonConvert.DeserializeObject<InventoryItems>(response.Content);
            return InventoryItemsObj;
        }

        /// <summary>
        /// Get Inventory Offers from eBay
        /// </summary>
        /// <param name="SKU"></param>
        /// <param name="Access_token"></param>
        /// <returns>GetOffersResponse</returns>
        public GetOffersResponse GetInventoryOffers(string SKU, string Access_token)
        {
            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/offer?format=FIXED_PRICE&limit=10&marketplace_id=EBAY_US&offset=0&sku=" + SKU)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", "Bearer " + Access_token);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65c3512b^; ebay=%5Esbf%3D%23%5E");
            IRestResponse response = client.Execute(request);
            var GetOffersResponseObj = JsonConvert.DeserializeObject<GetOffersResponse>(response.Content);
            return GetOffersResponseObj;
        }

        /// <summary>
        /// Get Inventory Offer by OfferId from eBay
        /// </summary>
        /// <param name="OfferId"></param>
        /// <returns>GetOfferResponse</returns>
        public GetOfferResponse GetInventoryOffer(string OfferId, string Access_token)
        {
            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/offer/" + OfferId)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", "Bearer " + Access_token);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65c3512b^; ebay=%5Esbf%3D%23%5E");
            IRestResponse response = client.Execute(request);
            var OfferObj = JsonConvert.DeserializeObject<GetOfferResponse>(response.Content);
            return OfferObj;
        }

        /// <summary>
        /// Get Inventory Item By SKU from eBay
        /// </summary>
        /// <param name="SKU"></param>
        /// <param name="Access_token"></param>
        /// <returns>InventoryItem</returns>
        public InventoryItem GetInventoryItemBySKU(string SKU, string Access_token)
        {
            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/inventory_item/" + SKU)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", "Bearer " + Access_token);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65ba583d^; ebay=%5Esbf%3D%23%5E");
            IRestResponse response = client.Execute(request);
            var InventoryItemObj = JsonConvert.DeserializeObject<InventoryItem>(response.Content);
            return InventoryItemObj;
        }
        #endregion

        public GetFulfillmentPolicyResponse GetFulfillmentPolicyByName(string policyName, string Access_token)
        {
            var client = new RestClient("https://api.ebay.com/sell/account/v1/fulfillment_policy/get_by_policy_name?marketplace_id=EBAY_US&name=" + policyName)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", "Bearer " + Access_token);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65bcc75f^; ebay=%5Esbf%3D%23%5E");
            IRestResponse response = client.Execute(request);
            var GetFulfillmentPolicyResponseObj = JsonConvert.DeserializeObject<GetFulfillmentPolicyResponse>(response.Content);
            return GetFulfillmentPolicyResponseObj;
        }

        public BulkMigrateListing BulkMigrateListing(List<string> ListingIds)
        {
            var TokenObj = RefreshEbayToken(ConstantHelpers.RefreshToken);
            string ListingId = "";
            for (int i = 0; i < 5; i++)
            {
                ListingId += "{\"listingId\" : \"" + ListingIds[i] + "\"},";
            }
            var client = new RestClient("https://api.ebay.com/sell/inventory/v1/bulk_migrate_listing")
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Bearer " + TokenObj.access_token);
            request.AddHeader("Cookie", "dp1=bu1p/QEBfX0BAX19AQA**65c6322e^");
            var body = @"{" + "\n" +
            @"    ""requests"": [" + "\n" +
            ListingId.Remove(ListingId.Length - 1) + "\n" +
            @"    ]" + "\n" +
            @"}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            ConstantHelpers.ApiLogs("eBayAPIsHelper/BulkMigrateListing", response.Content, true);
            var BulkMigrateListingObj = JsonConvert.DeserializeObject<BulkMigrateListing>(response.Content);
            return BulkMigrateListingObj;
        }

        public CreateInventoryItemRequest CreateInventoryObj(FixedPriceItemObj fixedPriceItemObj, ApplicationDbContext Context, string StoreName)
        {
            try
            {
                int IsRescrapCount = 0;
                bool AllowMPN = false;
                ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();
                UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                string baseUrl = "https://idreamtechnology.io";
                var packingInfo = Context.SkuPackingInfo.Where(x => x.SkuTitle == fixedPriceItemObj.SKU).FirstOrDefault();
                var logs = Context.Logs.Where(x => x.SKU == fixedPriceItemObj.SKU).FirstOrDefault();
            AfterIsRescrap:
                var UPCScraped_Data = Context.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { logs.UPC }).ToList();
                string specs = "";
                if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                {
                    var UPCFieldsData = UPCScraped_Data[0].ItemSpecifics;
                    var categorySpecifics = UPCScraped_Data[0].CategorySpecifics;
                    var UPCFieldsDataList = new List<ItemSpecifics>();
                    try
                    {
                        if (UPCFieldsData != null)
                        {
                            UPCFieldsDataList = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsData);
                        }
                    }
                    catch (Exception ex)
                    {
                        UPCFieldsDataList = null;
                    }
                    if (categorySpecifics != null)
                    {
                        var CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                        try
                        {
                            List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                            if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                            {
                                var FieldsList = categorySpecifics.Split("+++");
                                if (FieldsList != null && FieldsList.Length > 0)
                                {
                                    var CategorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                                    var ValuesList = FieldsList[0].Split(";");
                                    if (ValuesList != null && ValuesList.Length > 0)
                                    {
                                        CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                        CategorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                                        foreach (var value in ValuesList)
                                        {
                                            CategorySpecificsAndVisibility categorySpecifics_Visbility = new CategorySpecificsAndVisibility();
                                            categorySpecifics_Visbility.Name = value;
                                            categorySpecifics_Visbility.IsVisible = true;
                                            CategorySpecificUsageConstaintValuesObj.NameList.Add(categorySpecifics_Visbility);
                                        }
                                        CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                    }
                                }
                            }
                            else
                            {
                                CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(categorySpecifics);
                            }
                        }
                        catch (Exception ex)
                        {
                            CategorySpecificUsageConstaintValuesList = null;
                        }
                        var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();
                        if (RequiredConstraintItemsObj != null)
                        {
                            if (RequiredConstraintItemsObj.NameList.Where(x => x.Name == "MPN").Any())
                            {
                                AllowMPN = true;
                            }
                        }
                    }
                    ItemSpecs itemSpecs = new ItemSpecs();
                    List<NameValueList> list = new List<NameValueList>();
                    int SpecCounter = 0;
                    bool IsRescrap = false;
                    foreach (var field in UPCFieldsDataList)
                    {
                        if (SpecCounter < 44)
                        {
                            if (field.Name != "MPN" || (field.Name == "MPN" && AllowMPN == true) || (field.Name == "MPN" && fixedPriceItemObj.Category != "Video Games"))
                            {
                                if (field.Name == "Video Game Name" && specs.ToLower().Contains("game name") == false)
                                {
                                    field.Name = "Game Name";
                                }
                                string Value = Regex.Replace(field.Value, @"[^0-9a-zA-Z:,./ -]+", "").Trim();
                                if (!string.IsNullOrEmpty(Value))
                                {
                                    if (Value.Length <= 65)
                                    {
                                        specs += "\"" + Regex.Replace(field.Name, @"[^0-9a-zA-Z:,./ -()]+", "").Replace("\"", "\\\"") + "\":";
                                        specs += "[\"" + Regex.Replace(field.Value, @"[^0-9a-zA-Z:,./ -()]+", "").Replace("\"", "\\\"") + "\"],";
                                    }
                                    else
                                    {
                                        if (IsRescrapCount <= 2)
                                        {
                                            specs = "";
                                            IsRescrap = true;
                                            IsRescrapCount++;
                                            goto outofloop;
                                        }
                                        else
                                        {
                                            specs += "\"" + Regex.Replace(field.Name, @"[^0-9a-zA-Z:,./ -]+", "") + "\":";
                                            specs += "[\"" + Regex.Replace(field.Value, @"[^0-9a-zA-Z:,./ -]+", "") + "\"],";
                                        }
                                    }
                                }
                            }
                        }
                        SpecCounter++;
                    }
                outofloop:
                    if (IsRescrap)
                    {
                        var UPCFieldsDatatoUpdate = Context.UPCFieldsData.Where(x => x.UniqueId == logs.UniqueID && x.CategoryId == UPCScraped_Data[0].EbayCategoryID).FirstOrDefault();
                        if (UPCFieldsDatatoUpdate != null && UPCFieldsDatatoUpdate.FieldValues != null)
                        {
                            var UPCFieldsDataListToUpdate = new List<ItemSpecifics>();
                            UPCFieldsDataListToUpdate = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsData);
                            for (int i = 0; i < UPCFieldsDataListToUpdate.Count; i++)
                            {
                                string Value = Regex.Replace(UPCFieldsDataListToUpdate[i].Value, @"[^0-9a-zA-Z:,./ -]+", "").Trim();
                                if (!string.IsNullOrEmpty(Value))
                                {
                                    if (Value.Length > 65)
                                    {
                                        UPCFieldsDataListToUpdate[i].Value = null;
                                    }
                                }
                            }
                            UPCFieldsDatatoUpdate.FieldValues = JsonConvert.SerializeObject(UPCFieldsDataListToUpdate);
                            Context.SaveChanges();
                            GetLogsForScanningProductHelper objhelper = new GetLogsForScanningProductHelper
                            {
                                Category = null,
                                isForScrap = false,
                                ScrapPartialData = true,
                                UPC = logs.UPC,
                                ProductName = null,
                                Condition = null
                            };
                            var UpdatedUPCFieldsData = uPCScrapedDataDAL.ScrapUPCData(objhelper, Context, "CreateInventoryObj", "if Field Value if > 65");
                            var UPCFieldsDataUpdate = Context.UPCFieldsData.Where(x => x.UniqueId == logs.UniqueID && x.CategoryId == UPCScraped_Data[0].EbayCategoryID).FirstOrDefault();
                            if (UPCFieldsDataUpdate != null && UPCFieldsDataUpdate.FieldValues != null)
                            {
                                var UPCFieldsDataListUpdate = new List<ItemSpecifics>();
                                UPCFieldsDataUpdate.FieldValues = UpdatedUPCFieldsData.uPCFieldsData.FieldValues;
                                Context.SaveChanges();
                            }
                        }
                        goto AfterIsRescrap;
                    }
                }
                var images = Context.CapturePictureSKUs.Where(x => x.SkuTitle == fixedPriceItemObj.SKU).Select(x => x.Images).FirstOrDefault();
                string imagesurls = "";
                if (images != null)
                {
                    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(images);
                    if (imagesArray != null && imagesArray.Count > 0)
                    {
                        if (StoreName == "GamerChoice")
                        {
                            for (int j = 0; j < imagesArray.Count; j++)
                            {
                                imagesurls += "\"" + baseUrl + imagesArray[j].EditedImageUrl + "\",";
                            }
                        }
                        else
                        {
                            for (int j = 0; j < imagesArray.Count; j++)
                            {
                                imagesurls += "\"" + baseUrl + imagesArray[j].imageUrl + "\",";
                            }
                        }
                    }
                }
                string aspects = null;
                if (!string.IsNullOrEmpty(specs))
                {
                    aspects = specs.Remove(specs.Length - 1);
                }
                double WeightToPass = Convert.ToDouble(fixedPriceItemObj.SkuWeightMajor) + Convert.ToDouble(fixedPriceItemObj.SkuWeightMinor) / 16;

                CreateInventoryItemRequest createInventoryItemRequest = new CreateInventoryItemRequest
                {
                    availability = new Availability
                    {
                        shipToLocationAvailability = new Shiptolocationavailability
                        {
                            quantity = fixedPriceItemObj.Quantity.ToString()
                        },
                    },
                    packageWeightAndSize = new Packageweightandsize
                    {
                        dimensions = new Dimensions
                        {
                            unit = LengthUnitOfMeasureEnum[0],
                            width = packingInfo.SkuPackageWidth,
                            length = packingInfo.SkuPackageLength,
                            height = packingInfo.SkuPackageDepth
                        },
                        weight = new Weight
                        {
                            unit = WeightUnit,
                            value = WeightToPass.ToString()
                        },
                        packageType = packingInfo.SkuPackageTypeEnum
                    },
                    product = new Product
                    {
                        aspect = aspects,
                        title = fixedPriceItemObj.Title.Replace("\"", "\\\""),
                        upc = new string[] { fixedPriceItemObj.UPC },
                        imageUrls = new string[] { imagesurls.Remove(imagesurls.Length - 1) }
                    },
                    condition = fixedPriceItemObj.Condition,
                    sku = fixedPriceItemObj.SKU,
                    CategoryID = fixedPriceItemObj.CategoryID,
                    Category = fixedPriceItemObj.Category,
                    StartPrice = fixedPriceItemObj.Start_Price.ToString("#.##")
                };
                return createInventoryItemRequest;
            }
            catch (Exception ex)
            {
                ApiLogs("eBayAPIsHelper/CreateInventoryObj", ex.Message, false);
                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                {
                    SKU = fixedPriceItemObj.SKU,
                    ShortError = "Inventory",
                    LongError = ex.Message,
                    AddedDateTime = DateTime.Now,
                    Quantity = 0,
                    StoreName = StoreName
                };
                Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                Context.SaveChanges();
                return null;
            }
        }

        public eBayMapping CallEbayApiToGetConditions(int CategoryID, string condition, string Category, ApplicationDbContext dbContext)
        {
            EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext);
            var ebayMapping = new eBayMapping();
            eBayMapping ebayMapping_temp = dbContext.eBayMapping.Where(x => x.CategoryId == CategoryID && x.Condition == condition).FirstOrDefault();
            if (ebayMapping_temp == null)
            {
                var Default_ebayMapping = dbContext.eBayMapping.Where(x => x.Condition.ToLower() == condition.ToLower() && x.Category.ToLower() == ConstantHelpers.ebayMappingDefaultCategory.ToLower()).FirstOrDefault();
                var ItemConditions = GetItemConditionsByCategoryId(CategoryID);
                if (ItemConditions != null && ItemConditions.itemConditionPolicies != null && ItemConditions.itemConditionPolicies.Length > 0
                    && ItemConditions.itemConditionPolicies[0] != null && ItemConditions.itemConditionPolicies[0].itemConditions != null
                    && ItemConditions.itemConditionPolicies[0].itemConditions.Length > 0)
                {
                    var itemConditions = ItemConditions.itemConditionPolicies[0].itemConditions;
                    if (condition == "New")
                    {
                        var itemCondition = itemConditions.Where(x => x.conditionId == "1000").FirstOrDefault();
                        if (itemCondition != null)
                        {
                            ebayMapping = new eBayMapping
                            {
                                eBayCondition = itemCondition.conditionDescription,
                                ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                CategoryId = CategoryID,
                                Category = Category,
                                eBayConditionEnum = EMap.GetConditionEnum(Convert.ToInt32(itemCondition.conditionId))
                            };
                        }
                    }
                    else if (condition == "New Other")
                    {
                        var itemCondition = itemConditions.Where(x => x.conditionId == "1500").FirstOrDefault() ??
                                            itemConditions.Where(x => x.conditionId == "2750").FirstOrDefault() ??
                                            itemConditions.Where(x => x.conditionId == "3000").FirstOrDefault();
                        if (itemCondition != null)
                        {
                            ebayMapping = new eBayMapping
                            {
                                eBayCondition = itemCondition.conditionDescription,
                                ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                CategoryId = CategoryID,
                                Category = Category,
                                eBayConditionEnum = EMap.GetConditionEnum(Convert.ToInt32(itemCondition.conditionId))
                            };
                        }
                    }
                    else if (condition == "Refurbished Complete")
                    {
                        var itemCondition = itemConditions.Where(x => x.conditionId == "2750").FirstOrDefault();
                        if (itemCondition != null)
                        {
                            ebayMapping = new eBayMapping
                            {
                                eBayCondition = itemCondition.conditionDescription,
                                ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                CategoryId = CategoryID,
                                Category = Category,
                                eBayConditionEnum = EMap.GetConditionEnum(Convert.ToInt32(itemCondition.conditionId))
                            };
                        }
                    }
                    else if (condition == "Refurbished Incomplete")
                    {
                        var itemCondition = itemConditions.Where(x => x.conditionId == "4000").FirstOrDefault();
                        if (itemCondition != null)
                        {
                            ebayMapping = new eBayMapping
                            {
                                eBayCondition = itemCondition.conditionDescription,
                                ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                CategoryId = CategoryID,
                                Category = Category,
                                eBayConditionEnum = EMap.GetConditionEnum(Convert.ToInt32(itemCondition.conditionId))
                            };
                        }
                    }
                    else if (condition == "Grade A")
                    {
                        var itemCondition = itemConditions.Where(x => x.conditionId == "2500").FirstOrDefault() ??
                                            itemConditions.Where(x => x.conditionId == "2750").FirstOrDefault() ??
                                            itemConditions.Where(x => x.conditionId == "3000").FirstOrDefault();
                        if (itemCondition != null)
                        {
                            ebayMapping = new eBayMapping
                            {
                                eBayCondition = itemCondition.conditionDescription,
                                ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                CategoryId = CategoryID,
                                Category = Category,
                                eBayConditionEnum = EMap.GetConditionEnum(Convert.ToInt32(itemCondition.conditionId))
                            };
                        }
                    }
                    else if (condition == "Grade B" || condition == "Grade C")
                    {
                        var itemCondition = itemConditions.Where(x => x.conditionId == "3000").FirstOrDefault();
                        if (itemCondition != null)
                        {
                            ebayMapping = new eBayMapping
                            {
                                eBayCondition = itemCondition.conditionDescription,
                                ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                CategoryId = CategoryID,
                                Category = Category,
                                eBayConditionEnum = EMap.GetConditionEnum(Convert.ToInt32(itemCondition.conditionId))
                            };
                        }
                    }
                    if (ebayMapping == null || (ebayMapping != null && ebayMapping.Category == null))
                    {
                        ebayMapping = Default_ebayMapping;
                    }
                    else
                    {
                        ebayMapping.Condition = Default_ebayMapping.Condition;
                        ebayMapping.ConditionDescription = Default_ebayMapping.ConditionDescription;
                        ebayMapping.Description1 = Default_ebayMapping.Description1;
                        ebayMapping.Description2 = Default_ebayMapping.Description2;
                        ebayMapping.Description3 = Default_ebayMapping.Description3;
                        ebayMapping.Description3 = EMap.GetConditionEnum(Convert.ToInt32(Default_ebayMapping.ConditionIdListing));
                        var Result = EMap.AddEbayMapping(ebayMapping);
                        ebayMapping = Result;
                    }
                }
            }
            else
            {
                ebayMapping = ebayMapping_temp;
            }
            return ebayMapping;
        }

        public void UpdateExcessQuantityListedOneBay(ApplicationDbContext dbContext)
        {
            if (env == prodEnvironment)
            {
                //var env = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("environmentSettings")["environment"];
                AutomatedListingHelper automatedListingHelper = new AutomatedListingHelper();
                ConstantHelpers constantHelpers = new ConstantHelpers();
                var Store = constantHelpers.GetAllEbayStores().FirstOrDefault();
                //foreach (var store in Stores)
                {
                    var ExcessQuantityListedOnEbayTotal = dbContext.ExcessQuantityListedOnEbay_Result.FromSqlRaw("GetExcessQuantityListedOnEbay").ToList();
                    decimal NoOFCalls = Math.Ceiling(Convert.ToDecimal(ExcessQuantityListedOnEbayTotal.Count) / 25);
                    int Skip = 0;
                    for (int j = 0; j < NoOFCalls; j++)
                    {
                        try
                        {
                            var ExcessQuantityListedOnEbay = new List<ExcessQuantityListedOnEbay_Result>();

                            BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantityRequest = new BulkUpdatePriceQuantityRequest
                            {
                                requests = new List<UpdatePriceQuantityRequest>()
                            };

                            ExcessQuantityListedOnEbay = ExcessQuantityListedOnEbayTotal.Skip(Skip).Take(25).ToList();
                            for (int i = 0; i < ExcessQuantityListedOnEbay.Count; i++)
                            {
                                try
                                {
                                    if (ExcessQuantityListedOnEbay[i].Quantity > 0)
                                    {
                                        ExcessQuantityListedOnEbay[i].Quantity = (int)automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, ExcessQuantityListedOnEbay[i].Quantity, dbContext);
                                    }
                                    else if (ExcessQuantityListedOnEbay[i].Quantity < 0)
                                    {
                                        ExcessQuantityListedOnEbay[i].Quantity = 0;
                                    }
                                    UpdatePriceQuantityRequest updatePriceQuantityRequests = new UpdatePriceQuantityRequest
                                    {
                                        offers = new Offer
                                        {
                                            offerId = ExcessQuantityListedOnEbay[i].OfferId,
                                            ItemId = ExcessQuantityListedOnEbay[i].ItemId,
                                            availableQuantity = ExcessQuantityListedOnEbay[i].Quantity.ToString(),
                                            price = new Price
                                            {
                                                currency = Currency,
                                                value = null,
                                            }
                                        }
                                    };
                                    var response = ReviseEbayActiveListingItem(updatePriceQuantityRequests.offers.ItemId, null, Convert.ToInt32(updatePriceQuantityRequests.offers.availableQuantity), Store.AccessToken);
                                    if (response.Contains("Success") == true || response.Contains("Warning"))
                                    {
                                        Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();
                                        pricing_Db_DAL.UpdateActiveListingItems(updatePriceQuantityRequests.offers.ItemId, null, Convert.ToInt32(updatePriceQuantityRequests.offers.availableQuantity), dbContext, "UpdateExcessQuantityListedOnEbay", "", Store.AccessToken);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    ApiLogs("UpdateExcessQuantityListedOnEbay", "ExcessQuantityListedOnEbay: " + i + "--" + ex.ToString(), false);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ApiLogs("UpdateExcessQuantityListedOnEbay/" + Store.StoreName, "NoOFCalls: " + NoOFCalls + "--" + ex.ToString(), false);
                        }
                        Skip += 25;
                    }
                }
            }
        }
    }
}