using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;
using Sku_scanning_app.Models.Helpers.ShippingHelper;
using Sku_scanning_app.Models.Helpers.ShippingHelper.HelpingClasses;
using Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers;
using System;
using System.Collections.Generic;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers.AddFundsToAccount;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers.ValidateAnAddress;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers.ViewShippingRates;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers.CreateLabelResponse;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers.GetAccountInfo;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers.GetCurrentBalance;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers.RefreshTokenResponce;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers.ShippingRatesResponse;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers.TrackShipmentResponse;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers.ValidateAnAddress;

namespace Sku_scanning_app.Models
{
    public class ShippingApisHelper
    {

        public static Refresh_Token StampsRefreshToken()
        {
            var RefreshToken = ConstantHelpersShippingLabels.Refresh_Token;
            var client = new RestClient("https://signin.testing.stampsendicia.com/oauth/token");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", "did=s%3Av0%3Ae7beb910-a6aa-11ec-aab6-2da8769e309c.XvrwnIr9n14O4bcAte1h4NL%2FT3JLosH6q0tkqgKJxOM; did_compat=s%3Av0%3Ae7beb910-a6aa-11ec-aab6-2da8769e309c.XvrwnIr9n14O4bcAte1h4NL%2FT3JLosH6q0tkqgKJxOM");
            var body = @"{" + "\n" +
            @"  ""grant_type"": ""refresh_token""," + "\n" +
            @"  ""client_id"": ""Y5wOIzRcKB39mo59npvKP8BDAu6RfKgp""," + "\n" +
            @"  ""client_secret"": ""JM9MnM1OiszcQmW5uCF7uQDd5QtY7_5iODNiN5Tr88RWSOGm0iq99Pu3QNWyb9vv""," + "\n" +
            @"  ""refresh_token"": """ + RefreshToken + "\"" + "\n" +
            //@"  ""refresh_token"": ""B484B_IllWP9Hge5Om4gO5MmANgqu_ALzKmmZI4FIlcQt""" + "\n" +
            @"}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            var Refresh_TokenObj = JsonConvert.DeserializeObject<Refresh_Token>(response.Content);
            return Refresh_TokenObj;

        }
        public static Account_Root GetAccountInformation()
        {
            try
            {
                var GetToken = StampsRefreshToken();
                var token = GetToken.access_token;
                Account_Root accountInfo = new Account_Root();
                var client = new RestClient("https://api.testing.stampsendicia.com/sera/v1/account");
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", "Bearer " + token);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                accountInfo = JsonConvert.DeserializeObject<Account_Root>(response.Content);
                return accountInfo;
            }
            catch (Exception)
            {

                throw;
            }
            
        }
        public static Balance GetCurrentAccountBalance()
        {
            try
            {
                var GetToken = StampsRefreshToken();
                var token = GetToken.access_token;
                var client = new RestClient("https://api.testing.stampsendicia.com/sera/v1/balance");
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", "Bearer " + token);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
                Balance currentBalance = new Balance();
                currentBalance = JsonConvert.DeserializeObject<Balance>(response.Content);
                return currentBalance;
            }
            catch (Exception)
            {

                throw;
            }
           
        }
        public static Balance AddFundsToAccount(Fund fund)
        {
            try
            {
                var GetToken = StampsRefreshToken();
                var token = GetToken.access_token;
                Balance newbalance = new Balance();
                var client = new RestClient("https://api.testing.stampsendicia.com/sera/v1/balance/add-funds");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Idempotency-Key", "19ece329-e1ba-4206-b3c5-d7c5120df944");
                request.AddHeader("Authorization", "Bearer " + token);
                var body = @"{" + "\n" +
                @"  ""amount"": """ + fund.amount + "\"," + "\n" +
                @"  ""currency"": """ + fund.currency + "\"" + "\n" +
                @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                newbalance = JsonConvert.DeserializeObject<Balance>(response.Content);
                return newbalance;
            }
            catch (Exception)
            {

                throw;
            }
           
        }

       public static List<ValidationstatusAndcandidateAddress> ValidateAnAddress(List<AddressToShip> addresses)
        {
            List<ValidationstatusAndcandidateAddress> validationstatusAndcandidateAddresses = new List<ValidationstatusAndcandidateAddress>();
            var GetToken = StampsRefreshToken();
            var token = GetToken.access_token;
            var client = new RestClient("https://api.testing.stampsendicia.com/sera/v1/addresses/validate");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Authorization", "Bearer " + token);
            var body = @"[" + "\n";
            foreach (var item in addresses)
            {
                body +=
           @"  {" + "\n" +
           @"    ""address_line1"": """ + item.address_line1 + "\"," + "\n" +
           @"    ""city"": """ + item.city + "\"," + "\n" +
           @"    ""state_province"": """ + item.state_province + "\"," + "\n" +
           @"    ""postal_code"": """ + item.postal_code + "\"," + "\n" +
           @"    ""country_code"": """ + item.country_code + "\"," + "\n" +
           @"  }" +","+ "\n";
            }
            body += @"]";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            validationstatusAndcandidateAddresses = JsonConvert.DeserializeObject<List<ValidationstatusAndcandidateAddress>>(response.Content);
            return validationstatusAndcandidateAddresses;
        }
        public List<ShippingRates> ShippingRates(ShippingRatesParmsHelper ObjShippingRatesParmsHelper)
        {
            try
            {
                
                var GetToken = StampsRefreshToken();
                var token = GetToken.access_token;
                var client = new RestClient("https://api.testing.stampsendicia.com/sera/v1/rates");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", "Bearer " + token);
                var body = @"{" + "\n" +
                @"  ""from_address"": {" + "\n" +
                @"    ""company_name"": """ + ObjShippingRatesParmsHelper.from_address.company_name + "\"," + "\n" +
                @"    ""name"": """ + ObjShippingRatesParmsHelper.from_address.name + "\"," + "\n" +
                @"    ""address_line1"": """ + ObjShippingRatesParmsHelper.from_address.address_line1 + "\"," + "\n" +
                @"    ""city"": """ + ObjShippingRatesParmsHelper.from_address.city + "\"," + "\n" +
                @"    ""state_province"": """ + ObjShippingRatesParmsHelper.from_address.state_province + "\"," + "\n" +
                @"    ""postal_code"": """ + ObjShippingRatesParmsHelper.from_address.postal_code + "\"," + "\n" +
                @"    ""country_code"": """ + ObjShippingRatesParmsHelper.from_address.country_code + "\"," + "\n" +
                @"    ""phone"": """ + ObjShippingRatesParmsHelper.from_address.phone + "\"" + "\n" +
                @"    " + "\n" +
                @"  }," + "\n" +
                @"  ""to_address"": {" + "\n" +

               @"   ""name"": """ + ObjShippingRatesParmsHelper.to_address.name + "\"," + "\n" +

                @"    ""address_line1"": """ + ObjShippingRatesParmsHelper.to_address.address_line1 + "\"," + "\n" +
                @"    ""city"": """ + ObjShippingRatesParmsHelper.to_address.city + "\"," + "\n" +
                @"    ""state_province"": """ + ObjShippingRatesParmsHelper.to_address.phone + "\"," + "\n" +
                @"    ""postal_code"": """ + ObjShippingRatesParmsHelper.to_address.postal_code + "\"," + "\n" +
                @"    ""country_code"": """ + ObjShippingRatesParmsHelper.to_address.country_code + "\"" + "\n" +
                @"  }," + "\n" +
                @"  ""service_type"": """ + ObjShippingRatesParmsHelper.service_type + "\"," + "\n" +
                @"  ""package"": {" + "\n" +
                @"     ""packaging_type"": """ + ObjShippingRatesParmsHelper.package.packaging_type + "\"," + "\n" +
                @"    ""weight"": " + ObjShippingRatesParmsHelper.package.weight + "," + "\n" +
                @"    ""weight_unit"": """ + ObjShippingRatesParmsHelper.package.weight_unit + "\"," + "\n" +
                @"    ""length"": " + ObjShippingRatesParmsHelper.package.length + "," + "\n" +
                @"    ""width"": " + ObjShippingRatesParmsHelper.package.width + "," + "\n" +
                @"    ""height"": " + ObjShippingRatesParmsHelper.package.height +"," + "\n" +
                @"    ""dimension_unit"": """ + ObjShippingRatesParmsHelper.package.dimension_unit + "\"" + "\n" +
                @"  }" +","+ "\n" +
                @"  ""delivery_confirmation_type"": """ + ObjShippingRatesParmsHelper.delivery_confirmation_type + "\"," + "\n" +
                @"  " + "\n" +
                @"  ""ship_date"": """ + ObjShippingRatesParmsHelper.ship_date + "\"" + "\n" +
                @"  " + "\n" +
                @"  " + "\n" +
                @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
                List<ShippingRates> lst = new List<ShippingRates>();
                if (response.StatusDescription.ToString() != "OK")
                {
                    return lst;
                }
                lst = JsonConvert.DeserializeObject<List<ShippingRates>>(response.Content);
                return lst;
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        public CreateLabel CreateLabel(ShippingRatesParmsHelper ObjShippingRatesParmsHelper)
        {
            try
            {
                Guid myuuid = Guid.NewGuid();
                string UUID = myuuid.ToString();
                var GetToken = StampsRefreshToken();
                var token = GetToken.access_token;
                var client = new RestClient("https://api.testing.stampsendicia.com/sera/v1/labels");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Idempotency-Key", UUID);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddHeader("Content-Type", "application/json");
                var body = @"{" + "\n" +
                @"  ""from_address"": {" + "\n" +
                @"    ""company_name"": """ + ObjShippingRatesParmsHelper.from_address.company_name + "\"," + "\n" +
                @"    ""name"": """ + ObjShippingRatesParmsHelper.from_address.name + "\"," + "\n" +
                @"    ""address_line1"": """ + ObjShippingRatesParmsHelper.from_address.address_line1 + "\"," + "\n" +
                @"    ""city"": """ + ObjShippingRatesParmsHelper.from_address.city + "\"," + "\n" +
                @"    ""state_province"": """ + ObjShippingRatesParmsHelper.from_address.state_province + "\"," + "\n" +
                @"    ""postal_code"": """ + ObjShippingRatesParmsHelper.from_address.postal_code + "\"," + "\n" +
                @"    ""country_code"": """ + ObjShippingRatesParmsHelper.from_address.country_code + "\"," + "\n" +
                @"    ""phone"": """ + ObjShippingRatesParmsHelper.from_address.phone + "\"" + "\n" +
                @"  }," + "\n" +
                @"  ""return_address"": {" + "\n" +
                @"    ""company_name"": """ + ObjShippingRatesParmsHelper.return_address.company_name + "\"," + "\n" +
                @"    ""name"": """ + ObjShippingRatesParmsHelper.return_address.name + "\"," + "\n" +
                @"    ""address_line1"": """ + ObjShippingRatesParmsHelper.return_address.address_line1 + "\"," + "\n" +
                @"    ""city"": """ + ObjShippingRatesParmsHelper.return_address.city + "\"," + "\n" +
                @"    ""state_province"": """ + ObjShippingRatesParmsHelper.return_address.state_province + "\"," + "\n" +
                @"    ""postal_code"": """ + ObjShippingRatesParmsHelper.return_address.postal_code + "\"," + "\n" +
                @"    ""country_code"": """ + ObjShippingRatesParmsHelper.return_address.country_code + "\"," + "\n" +
                @"    ""phone"": """ + ObjShippingRatesParmsHelper.return_address.phone + "\"" + "\n" +
                @"  }," + "\n" +
                @"  ""to_address"": {" + "\n" +
                @"   ""name"": """ + ObjShippingRatesParmsHelper.to_address.name + "\"," + "\n" +
                @"    ""address_line1"": """ + ObjShippingRatesParmsHelper.to_address.address_line1 + "\"," + "\n" +
                @"    ""city"": """ + ObjShippingRatesParmsHelper.to_address.city + "\"," + "\n" +
                @"    ""state_province"": """ + ObjShippingRatesParmsHelper.to_address.phone + "\"," + "\n" +
                @"    ""postal_code"": """ + ObjShippingRatesParmsHelper.to_address.postal_code + "\"," + "\n" +
                @"    ""country_code"": """ + ObjShippingRatesParmsHelper.to_address.country_code + "\"" + "\n" +
                @"  }," + "\n" +
                @"  ""service_type"": """ + ObjShippingRatesParmsHelper.service_type + "\"," + "\n" +
                @"  ""package"": {" + "\n" +
                @"     ""packaging_type"": """ + ObjShippingRatesParmsHelper.package.packaging_type + "\"," + "\n" +
                @"    ""weight"": " + ObjShippingRatesParmsHelper.package.weight + "," + "\n" +
                @"    ""weight_unit"": """ + ObjShippingRatesParmsHelper.package.weight_unit + "\"," + "\n" +
                @"    ""length"": " + ObjShippingRatesParmsHelper.package.length + "," + "\n" +
                @"    ""width"": " + ObjShippingRatesParmsHelper.package.width + "," + "\n" +
                @"    ""height"": " + ObjShippingRatesParmsHelper.package.height + "," + "\n" +
                @"    ""dimension_unit"": """ + ObjShippingRatesParmsHelper.package.dimension_unit + "\"" + "\n" +
                @"  }," + "\n" +
                @"  ""delivery_confirmation_type"": """ + ObjShippingRatesParmsHelper.delivery_confirmation_type + "\"," + "\n" +
                @" " + "\n" +
                @"  ""ship_date"": """ + ObjShippingRatesParmsHelper.ship_date + "\"," + "\n" +
                @"  ""is_return_label"": true," + "\n" +
                @" " + "\n" +
                @"  ""label_options"": {" + "\n" +
                @"    ""label_size"": """ + ObjShippingRatesParmsHelper.label_options.label_size + "\"," + "\n" +
                @"    ""label_format"": """ + ObjShippingRatesParmsHelper.label_options.label_format + "\"," + "\n" +
                @"   " + "\n" +
                @"    ""label_output_type"": ""url""" + "\n" +
                @"  }," + "\n" +
                @"  ""email_label"": {" + "\n" +
                @"    ""email"": """ + ObjShippingRatesParmsHelper.email_label.email + "\"," + "\n" +
                @"    ""email_notes"": """ + ObjShippingRatesParmsHelper.email_label.email_notes + "\"," + "\n" +
                @"    ""bcc_email"": """ + ObjShippingRatesParmsHelper.email_label.bcc_email + "\"" + "\n" +
                @"  }," + "\n" +
                @"  ""is_test_label"":true" + "\n" +
                @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
                CreateLabel ObjCreateLabel = new CreateLabel();
                ObjCreateLabel = JsonConvert.DeserializeObject<CreateLabel>(response.Content);
                return ObjCreateLabel;
            }
            catch (Exception)
            {

                throw;
            }
            
        }
        public TrackShipment TrackShipment()
        {
            try
            {
                var GetToken = StampsRefreshToken();
                var token = GetToken.access_token;
                var client = new RestClient("https://api.testing.stampsendicia.com/sera/v1/tracking?carrier=usps&tracking_number=9402111899560255196652");
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", "Bearer " + token);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
                TrackShipment ObjTrackShipment = new TrackShipment();
                ObjTrackShipment = JsonConvert.DeserializeObject<TrackShipment>(response.Content);
                return ObjTrackShipment;
            }
            catch (Exception)
            {

                throw;
            }
            
        }
        

    }
}
