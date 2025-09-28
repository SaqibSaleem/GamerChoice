using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RestSharp;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper;
using Sku_scanning_app.Models.Helpers.ShippingHelper;
using System;
using System.Collections.Generic;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper.BulkRateShipmentRequest;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper.CreateShipmentRequest;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper.GetShipmentRatesRequest;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper.ShipEngineGetLabelRequest;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.BulkRateShipmentResponse;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.CreateManifestResponse;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.CreateShipmentResponce;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.GetRatesResponce;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.GetShipmentRatesResponse;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.PrintLabelResponseError;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.ShipEngineGetLabelResponse;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.ShipEngineValidateAddressResponse;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.VoidLabelResponse;

namespace Sku_scanning_app.Models.Shipping
{
    public class ShipEngineAPI
    {
        readonly string env = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("environmentSettings")["environment"];
        //ConstantHelpers constantHelpers = new ConstantHelpers();
        private readonly static string devEnvironment = "dev";
        private readonly static string prodEnvironment = "prod";
        public List<ParentValidateAddress> ShipEngineValidateAddress(List<ShipEngineValidateAddressRequest> Obj)
        {
            try
            {
                var JsonList = "";
                foreach (var item in Obj)
                {
                    JsonList +=

                            @"        {   ""address_line1"": """ + item.address_line1 + "\"," + "\n" +
                            @"            ""address_line2"": """ + item.address_line2 + "\", " + "\n" +
                            @"            ""city_locality"": """ + item.city_locality + "\", " + "\n" +
                            @"            ""state_province"": """ + item.state_province + "\", " + "\n" +
                            @"            ""postal_code"": """ + item.postal_code + "\", " + "\n" +
                            @"            ""country_code"": """ + item.country_code + "\" " + "\n" +
                            @"        },
                      ";
                }
                var Key = ConstantHelpersShippingLabels.ProductionKey;
                var client = new RestClient("https://api.shipengine.com/v1/addresses/validate");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("API-Key", Key);
                request.AddHeader("Content-Type", "application/json");
                var body = @" [ " + JsonList.Remove(JsonList.Length - 1) + " " + "\n" +
                    @"    ]
            ";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                List<ParentValidateAddress> List = new List<ParentValidateAddress>();
                List = JsonConvert.DeserializeObject<List<ParentValidateAddress>>(response.Content);
                return List;
            }
            catch (Exception)
            {

                return null;
            }


        }
        public GetLabelParent ShipEngineBuyLabel(Shipment ObjShipment,bool UPSPortoRico = false)
        {
            try
            {
                var client = new RestClient("https://api.shipengine.com/v1/labels");
                if (ObjShipment.packageType == null || ObjShipment.packageType == "null")
                {
                    ObjShipment.packageType = "package";
                }
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                //request.AddHeader("API-Key", ConstantHelpersShippingLabels.ProductionKey);
                if (env == prodEnvironment)
                {
                    request.AddHeader("API-Key", ConstantHelpersShippingLabels.ProductionKey);
                }
                else
                {
                    request.AddHeader("API-Key", ConstantHelpersShippingLabels.TestAPIKey);
                }    
                request.AddHeader("Content-Type", "application/json");
                var body = "";
                if (UPSPortoRico == true)
                {
                    body = @"{" + "\n" +
                @"  ""shipment"": {" + "\n" +
                @"       ""customs"": {
" + "\n" +
@"      ""contents"": ""merchandise"",
" + "\n" +
@"      ""non_delivery"": ""return_to_sender"",
" + "\n" +
@"      ""customs_items"": [
" + "\n" +
@"        {
" + "\n" +
@"          ""quantity"": "+ ObjShipment .Quantity+ "," + "\n" +

@"          ""value"": {
" + "\n" +
@"            ""currency"": ""usd"",
" + "\n" +
@"            ""amount"": 75
" + "\n" +
@"          },
" + "\n" +
@"          ""country_of_origin"": ""US"",
" + "\n" +
@"          ""description"": ""video games""
" + "\n" +
@"        }
" + "\n" +
@"      ]
" + "\n" +
@"    },
" + "\n" +
@"
" + "\n" +
@"
" + "\n" +
                 @"    ""packages"": [" + "\n" +
                @"      {" + "\n" +
                @"        ""package_code"": """ + ObjShipment.packageType + "\"," + "\n" +
                @"        ""weight"": {" + "\n" +
                @"          ""value"": """ + ObjShipment.packages[0].weight.value + "\"," + "\n" +
                @"          ""unit"":""" + ObjShipment.packages[0].weight.unit + "\"," + "\n" +
                @"        }," + "\n" +
                @"        ""dimensions"": {" + "\n" +
                @"          ""height"": """ + ObjShipment.packages[0].dimensions.height + "\"," + "\n" +
                @"          ""width"":""" + ObjShipment.packages[0].dimensions.width + "\"," + "\n" +
                @"          ""length"": """ + ObjShipment.packages[0].dimensions.length + "\"," + "\n" +
                @"          ""unit"": """ + ObjShipment.packages[0].dimensions.unit + "\"" + "\n" +
                @"        }" + "\n" +
                @"      }" + "\n" +
                @"    ]," + "\n" +

                @"    ""service_code"": """ + ObjShipment.service_code + "\"," + "\n" +
                @"    ""ship_to"": {" + "\n" +
                @"      ""name"": """ + ObjShipment.ship_to.name + "\"," + "\n" +
                @"      ""company_name"": """ + ObjShipment.ship_to.name + "\"," + "\n" +
                @"      ""address_line1"":""" + ObjShipment.ship_to.address_line1 + "\"," + "\n" +
                @"      ""address_line2"":""" + ObjShipment.ship_to.address_line2 + "\"," + "\n" +
                @"      ""city_locality"": """ + ObjShipment.ship_to.city_locality + "\"," + "\n" +
                @"      ""state_province"": """ + ObjShipment.ship_to.state_province + "\"," + "\n" +
                @"      ""postal_code"":""" + ObjShipment.ship_to.postal_code + "\"," + "\n" +
                @"      ""country_code"":""" + ObjShipment.ship_to.country_code + "\"," + "\n" +
                @"      ""address_residential_indicator"": """ + ObjShipment.ship_to.address_residential_indicator + "\"," + "\n" +
                @"      ""phone"": """ + ObjShipment.ship_to.PhoneNo + "\"" + "\n" +
                @"    }," + "\n" +
                @"    ""ship_from"": {" + "\n" +
                @"      ""name"": """ + ObjShipment.ship_from.name + "\"," + "\n" +
                @"      ""company_name"":""" + ObjShipment.ship_from.company_name + "\"," + "\n" +
                @"      ""phone"": """ + ObjShipment.ship_from.phone + "\"," + "\n" +
                @"      ""address_line1"": """ + ObjShipment.ship_from.address_line1 + "\"," + "\n" +
                @"      ""city_locality"": """ + ObjShipment.ship_from.city_locality + "\"," + "\n" +
                @"      ""state_province"": """ + ObjShipment.ship_from.state_province + "\"," + "\n" +
                @"      ""postal_code"":""" + ObjShipment.ship_from.postal_code + "\"," + "\n" +
                @"      ""country_code"":""" + ObjShipment.ship_from.country_code + "\"," + "\n" +
                @"      ""address_residential_indicator"": """ + ObjShipment.ship_from.address_residential_indicator + "\"" + "\n" +
                @"    }," + "\n" +
                @"  }" + "\n" +
                @"  " + "\n" +
                @"}";
                }
                else
                {
                    body = @"{" + "\n" +
                @"  ""shipment"": {" + "\n" +

                 @"    ""packages"": [" + "\n" +
                @"      {" + "\n" +
                @"        ""package_code"": """ + ObjShipment.packageType + "\"," + "\n" +
                @"        ""weight"": {" + "\n" +
                @"          ""value"": """ + ObjShipment.packages[0].weight.value + "\"," + "\n" +
                @"          ""unit"":""" + ObjShipment.packages[0].weight.unit + "\"," + "\n" +
                @"        }," + "\n" +
                @"        ""dimensions"": {" + "\n" +
                @"          ""height"": """ + ObjShipment.packages[0].dimensions.height + "\"," + "\n" +
                @"          ""width"":""" + ObjShipment.packages[0].dimensions.width + "\"," + "\n" +
                @"          ""length"": """ + ObjShipment.packages[0].dimensions.length + "\"," + "\n" +
                @"          ""unit"": """ + ObjShipment.packages[0].dimensions.unit + "\"" + "\n" +
                @"        }" + "\n" +
                @"      }" + "\n" +
                @"    ]," + "\n" +

                @"    ""service_code"": """ + ObjShipment.service_code + "\"," + "\n" +
                @"    ""ship_to"": {" + "\n" +
                @"      ""name"": """ + ObjShipment.ship_to.name + "\"," + "\n" +
                @"      ""address_line1"":""" + ObjShipment.ship_to.address_line1 + "\"," + "\n" +
                @"      ""address_line2"":""" + ObjShipment.ship_to.address_line2 + "\"," + "\n" +
                @"      ""city_locality"": """ + ObjShipment.ship_to.city_locality + "\"," + "\n" +
                @"      ""state_province"": """ + ObjShipment.ship_to.state_province + "\"," + "\n" +
                @"      ""postal_code"":""" + ObjShipment.ship_to.postal_code + "\"," + "\n" +
                @"      ""country_code"":""" + ObjShipment.ship_to.country_code + "\"," + "\n" +
                @"      ""address_residential_indicator"": """ + ObjShipment.ship_to.address_residential_indicator + "\"" + "\n" +
                @"    }," + "\n" +
                @"    ""ship_from"": {" + "\n" +
                @"      ""name"": """ + ObjShipment.ship_from.name + "\"," + "\n" +
                @"      ""company_name"":""" + ObjShipment.ship_from.company_name + "\"," + "\n" +
                @"      ""phone"": """ + ObjShipment.ship_from.phone + "\"," + "\n" +
                @"      ""address_line1"": """ + ObjShipment.ship_from.address_line1 + "\"," + "\n" +
                @"      ""city_locality"": """ + ObjShipment.ship_from.city_locality + "\"," + "\n" +
                @"      ""state_province"": """ + ObjShipment.ship_from.state_province + "\"," + "\n" +
                @"      ""postal_code"":""" + ObjShipment.ship_from.postal_code + "\"," + "\n" +
                @"      ""country_code"":""" + ObjShipment.ship_from.country_code + "\"," + "\n" +
                @"      ""address_residential_indicator"": """ + ObjShipment.ship_from.address_residential_indicator + "\"" + "\n" +
                @"    }," + "\n" +
                @"  }" + "\n" +
                @"  " + "\n" +
                @"}";
                }
                
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                GetLabelParent GetLabelParent = new GetLabelParent();
                if (response.StatusDescription == "Bad Request")
                {
                    LabelErrorParent ObjLabelErrorParent = JsonConvert.DeserializeObject<LabelErrorParent>(response.Content);
                    GetLabelParent.ErrorMessage = ObjLabelErrorParent.errors[0].message;
                    return GetLabelParent;
                }
                //GetLabelParent GetLabelParent = new GetLabelParent();
                GetLabelParent = JsonConvert.DeserializeObject<GetLabelParent>(response.Content);
                return GetLabelParent;
            }
            catch (Exception)
            {

                return null;
            }
        }

        public List<GetShipmentRatesResponseParent> GetShipmentRates(GetShipmentRatesRequestParent ObjGetShipmentRatesRequestParent)
        {
            try
            {
                var USPS = ConstantHelpersShippingLabels.USPS;
                var UPS = ConstantHelpersShippingLabels.UPS;
                var Key = ConstantHelpersShippingLabels.ProductionKey;
                var client = new RestClient("https://api.shipengine.com/v1/rates/estimate");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("API-Key", Key);
                request.AddHeader("Content-Type", "application/json");
                var body = @"{" + "\n" +
                @"  ""carrier_ids"": [" + "\n" +
                @"    """ + USPS + "\"," + "\n" +
                @"    """ + UPS + "\"" + "\n" +
                @"  ]," + "\n" +
                @"  ""from_country_code"": """ + ObjGetShipmentRatesRequestParent.from_country_code + "\"," + "\n" +
                @"  ""from_postal_code"": """ + ObjGetShipmentRatesRequestParent.from_postal_code + "\"," + "\n" +
                @"  ""to_country_code"": """ + ObjGetShipmentRatesRequestParent.to_country_code + "\"," + "\n" +
                @"  ""to_postal_code"": """ + ObjGetShipmentRatesRequestParent.to_postal_code + "\"," + "\n" +
                @"  ""to_city_locality"": """ + ObjGetShipmentRatesRequestParent.to_city_locality + "\"," + "\n" +
                @"  ""to_state_province"": """ + ObjGetShipmentRatesRequestParent.to_state_province + "\"," + "\n" +
                @"  ""weight"": {" + "\n" +
                @"    ""value"":  """ + ObjGetShipmentRatesRequestParent.weight.value + "\"," + "\n" +
                @"    ""unit"": """ + ObjGetShipmentRatesRequestParent.weight.unit + "\"" + "\n" +
                @"  }," + "\n" +
                @"  ""dimensions"": {" + "\n" +
                @"    ""unit"":  """ + ObjGetShipmentRatesRequestParent.dimensions.unit + "\"," + "\n" +
                @"    ""length"": """ + ObjGetShipmentRatesRequestParent.dimensions.length + "\"," + "\n" +
                @"    ""width"": """ + ObjGetShipmentRatesRequestParent.dimensions.width + "\"," + "\n" +
                @"    ""height"": """ + ObjGetShipmentRatesRequestParent.dimensions.height + "\"" + "\n" +
                @"  }," + "\n" +
                @"  ""confirmation"": """ + ObjGetShipmentRatesRequestParent.confirmation + "\"," + "\n" +
                @"  ""address_residential_indicator"": """ + ObjGetShipmentRatesRequestParent.address_residential_indicator + "\"" + "\n" +
                @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                List<GetShipmentRatesResponseParent> List = new List<GetShipmentRatesResponseParent>();
                List = JsonConvert.DeserializeObject<List<GetShipmentRatesResponseParent>>(response.Content);
                return List;
            }
            catch (Exception)
            {

                return null;
            }


        }

        public CreateShipmentResponceParent CreateShipment(CreateShipmentRequestParent lstCreateShipmentRequestParent)
        {
            try
            {

                var JsonList = "";
                foreach (var item in lstCreateShipmentRequestParent.shipments)
                {
                    var scode = "ups_2nd_day_air";
                    JsonList +=

                            @"{
                    " + "\n" +
                    @"            ""validate_address"": """ + item.validate_address + "\", " + "\n" +
                    @"            ""service_code"": """ + item.service_code + "\", " + "\n" +
                    //@"            ""service_code"": """ + scode + "\", " + "\n" +
                    @"            ""confirmation"": """ + item.confirmation + "\", " + "\n" +
                    @"            ""insurance_provider"": """ + item.insurance_provider + "\", " + "\n" +

                        @"            ""ship_to"": {
                    " + "\n" +
                        @"                ""name"": """ + item.ship_to.name + "\", " + "\n" +
                        @"                ""phone"": """ + item.ship_to.phone + "\", " + "\n" +
                        @"                ""address_line1"": """ + item.ship_to.address_line1 + "\", " + "\n" +
                        @"                ""city_locality"": """ + item.ship_to.city_locality + "\", " + "\n" +
                        @"                ""state_province"": """ + item.ship_to.state_province + "\", " + "\n" +
                        @"                ""postal_code"": """ + item.ship_to.postal_code + "\", " + "\n" +
                        @"                ""country_code"": """ + item.ship_to.country_code + "\", " + "\n" +
                        @"                ""address_residential_indicator"": """ + item.ship_to.address_residential_indicator + "\" " + "\n" +
                        @"            },
                        
                    " + "\n" +
                    @"            ""ship_from"": {
                    " + "\n" +
                        @"                ""company_name"": """ + item.ship_from.company_name + "\", " + "\n" +
                        @"                ""name"": """ + item.ship_from.name + "\", " + "\n" +
                        @"                ""phone"": """ + item.ship_from.phone + "\", " + "\n" +
                        @"                ""address_line1"": """ + item.ship_from.address_line1 + "\", " + "\n" +
                        @"                ""city_locality"": """ + item.ship_from.city_locality + "\", " + "\n" +
                        @"                ""state_province"": """ + item.ship_from.state_province + "\", " + "\n" +
                        @"                ""postal_code"": """ + item.ship_from.postal_code + "\", " + "\n" +
                        @"                ""country_code"": """ + item.ship_from.country_code + "\", " + "\n" +
                        @"                ""address_residential_indicator"": """ + item.ship_from.address_residential_indicator + "\", " + "\n" +

                        @"            },
                         " + "\n" +
                        @"    ""packages"": [
                    " + "\n" +
                        @"{ " + "\n" +

                        @"            ""weight"": {
                    " + "\n" +
                        @"                ""value"": """ + item.packages[0].weight.value + "\", " + "\n" +
                        @"                ""unit"": """ + item.packages[0].weight.unit + "\" " + "\n" +

                        @"        }
                    " + "\n" +
                    @"} " + "\n" +
                        @"    ]
                    " + "\n" +
                        @"},";
                }
                var Key = ConstantHelpersShippingLabels.ProductionKey;
                var client = new RestClient("https://api.shipengine.com/v1/shipments");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("API-Key", Key);
                request.AddHeader("Content-Type", "application/json");
                var body = @"{
            " + "\n" +
                @"    ""shipments"": [ " + "\n" + JsonList.Remove(JsonList.Length - 1) + " " + "\n" +
                @"    ]
            " + "\n" +
                @"}";
                CreateShipmentResponceParent CreateShipmentResponceParentObj = new CreateShipmentResponceParent();
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                CreateShipmentResponceParentObj = JsonConvert.DeserializeObject<CreateShipmentResponceParent>(response.Content);
                return CreateShipmentResponceParentObj;

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public List<BulkRateShipmentResponseParent> BulkRateShipment(List<BulkRateShipment> lstBulkRateShipment)
        {
            try
            {
                string ShipmentId = "";
                string CareerId = "";
                foreach (var item in lstBulkRateShipment)
                {
                    ShipmentId += "\"" + item.shipment_ids + "\",";
                    CareerId += "\"" + item.carrier_ids + "\",";
                }
                var Key = ConstantHelpersShippingLabels.ProductionKey;
                var client = new RestClient("https://api.shipengine.com/v1/rates/bulk")
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("API-Key", Key);
                request.AddHeader("Content-Type", "application/json");
                var body = @"{" + "\n" +
                @"  ""shipment_ids"": [" + "\n" +
                @"   " + ShipmentId.Remove(ShipmentId.Length - 1) + "" + "\n" +
                @"  ]," + "\n" +
                @"  ""rate_options"": {" + "\n" +
                @"    ""carrier_ids"": [" + "\n" +
                @"      " + CareerId.Remove(CareerId.Length - 1) + "" + "\n" +
                @"    ]" + "\n" +
                @"  }" + "\n" +
                @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                List<BulkRateShipmentResponseParent> BulkRateShipmentResponseParentObj = new List<BulkRateShipmentResponseParent>();
                BulkRateShipmentResponseParentObj = JsonConvert.DeserializeObject<List<BulkRateShipmentResponseParent>>(response.Content);
                return BulkRateShipmentResponseParentObj;
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public List<GetRatesResponceParent> GetRates(string ShipmentId)
        {
            try
            {
                var Key = ConstantHelpersShippingLabels.ProductionKey;
                var client = new RestClient("https://api.shipengine.com/v1/shipments/" + ShipmentId + "/rates")
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                request.AddHeader("API-Key", Key);
                request.AddHeader("Content-Type", "application/json");
                IRestResponse response = client.Execute(request);

                List<GetRatesResponceParent> list = new List<GetRatesResponceParent>();
                list = JsonConvert.DeserializeObject<List<GetRatesResponceParent>>(response.Content);
                return list;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("ShipEngineAPI/GetRates", ex.Message, false);
                return new List<GetRatesResponceParent>();
            }
        }

        public CreateManifestResponseParent CreateManifest(List<CreateManifestRequest> lst)
        {
            try
            {
                string stringList = "";
                //List<string> ShipId = new List<string>();
                //List<string> CareerId = new List<string>();
                var Key = "";
                var JsonList = "";
                foreach (var item in lst)
                {
                    stringList += "\"" + item.label_ids + "\",";
                }
                //var Key = ConstantHelpersShippingLabels.ProductionKey;
                if (env == prodEnvironment)
                {
                    Key = ConstantHelpersShippingLabels.ProductionKey;
                }
                else
                {
                    Key = ConstantHelpersShippingLabels.TestAPIKey;
                }
                    //var Key = ConstantHelpersShippingLabels.TestAPIKey;
                var client = new RestClient("https://api.shipengine.com/v1/manifests");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("API-Key", Key);
                request.AddHeader("Content-Type", "application/json");
                var body = @"{" + "\n" +
                @"  ""label_ids"": [" + stringList.Remove(stringList.Length - 1) + "]" + "\n" +
                @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
                CreateManifestResponseParent ObjCreateManifestResponseParent = new CreateManifestResponseParent();
                ObjCreateManifestResponseParent = JsonConvert.DeserializeObject<CreateManifestResponseParent>(response.Content);
                return ObjCreateManifestResponseParent;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public object AddFunds(double Amount = 0, string CarrierId = null)
        {
            try
            {
                var client = new RestClient("https://api.shipengine.com/v1/carriers/"+CarrierId+"/add_funds");
                client.Timeout = -1;
                var request = new RestRequest(Method.PUT);
                if (env == prodEnvironment)
                {
                    request.AddHeader("API-Key", ConstantHelpersShippingLabels.ProductionKey);
                }
                else
                {
                    request.AddHeader("API-Key", ConstantHelpersShippingLabels.TestAPIKey);
                }
                
                request.AddHeader("Content-Type", "application/json");
                var body = @"{" + "\n" +
                @"  ""currency"": ""usd""," + "\n" +
                @"  ""amount"": " + Amount + "," + "\n" +
                @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
            
        }

        public VoidLabelResponseParent voidLabel(string LabelId)
        {
            var Key = "";
            if (env == prodEnvironment)
            {
                Key = ConstantHelpersShippingLabels.ProductionKey;
            }
            else
            {
                Key = ConstantHelpersShippingLabels.TestAPIKey;
            }
            var client = new RestClient("https://api.shipengine.com/v1/labels/" + LabelId + "/void");
            client.Timeout = -1;
            var request = new RestRequest(Method.PUT);
            request.AddHeader("API-Key", Key);
            IRestResponse response = client.Execute(request);
            VoidLabelResponseParent ObjVoidLabelResponseParent = new VoidLabelResponseParent();
            ObjVoidLabelResponseParent = JsonConvert.DeserializeObject<VoidLabelResponseParent>(response.Content);
            return ObjVoidLabelResponseParent;
        }

        public static string GetServiceTypeEnum(string ServiceType)
        {
            string TypeEnum = "";
            if (ServiceType == "USPSFirstClass")
            {
                TypeEnum = "usps_first_class_mail";
            }
            if (ServiceType == "USPSPriority")
            {
                TypeEnum = "usps_priority_mail";
            }
            if (ServiceType == "usps_priority_mail")
            {
                TypeEnum = "usps_priority_mail";
            }
            if (ServiceType == "UPSGround")
            {
                TypeEnum = "ups_ground";
            }
            if (ServiceType== "ups_ground")
            {
                TypeEnum = "ups_ground";
            }
            if (ServiceType == "USPSPriorityMailPaddedFlatRateEnvelope")
            {
                TypeEnum = "usps_priority_mail";
            }
            if (ServiceType == "USPSPriorityFlatRateBox")
            {
                TypeEnum = "usps_priority_mail";
            }
            if (ServiceType == "usps_first_class_mail")
            {
                TypeEnum = "usps_first_class_mail";
            }
            return TypeEnum;
        }

        // Uppload Tracking No On Ebay
        public object UploadTrackingNo(List<string> lst,string Service,string TrackingId, string token,string OrderId)
        {
            if (env == prodEnvironment)
            {
                var id = "";
                foreach (var item in lst)
                {
                    id = item.ToString();
                }
                var client = new RestClient("https://api.ebay.com/sell/fulfillment/v1/order/" + OrderId + "/shipping_fulfillment");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddHeader("Content-Type", "application/json");
                var body = @"{
                    " + "\n" +
                                    @"    ""lineItems"": [
                    " + "\n" +
                                    @"        {
                    " + "\n" +
                                    @"            ""lineItemId"": """ + id + "\" " + "\n" +
                                    @"        }
                    " + "\n" +
                                    @"    ],
                    " + "\n" +
                                    @"    ""shippingCarrierCode"": """ + Service + "\", " + "\n" +

                                    @"    ""trackingNumber"": """ + TrackingId + "\" " + "\n" +

                                    @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
            }
            
            return true;
        }
        //public object RatesWebHook()
        //{
        //    try
        //    {
        //        var Key = ConstantHelpersShippingLabels.ProductionKey;
        //        var client = new RestClient("https://api.shipengine.com/v1/environment/webhooks");
        //        client.Timeout = -1;
        //        var request = new RestRequest(Method.POST);
        //        request.AddHeader("API-Key", Key);
        //        request.AddHeader("Content-Type", "application/json");
        //        var body = @"{" + "\n" +
        //        @"  ""resource_url"": ""https://api.shipengine.com/v1/shipments/se-371612386/rates""," + "\n" +
        //        @"  ""resource_type"": ""rate""" + "\n" +
        //        @"}";
        //        request.AddParameter("application/json", body, ParameterType.RequestBody);
        //        IRestResponse response = client.Execute(request);
        //        Console.WriteLine(response.Content);
        //        ConstantHelpers.ApiLogs("RatesWebHook", response.ToString(), true);
        //        return true;
        //    }
        //    catch (Exception)
        //    {

        //        return false;
        //    }

        public object DummyData(int id)
        {
            var client = new RestClient("http://209.145.48.135:8098/api/SalesOrderDetails/UpdateSalesOrderDetail");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            var body = @"{
" + "\n" +
            @"  ""id"": """ + id + "\"," + "\n" +

            @"  ""IsProcessed"" : true,
" + "\n" +
            @"  ""IsMissing"" : false
" + "\n" +
            @"}
" + "\n" +
            @"";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
            return true;
        }

    
        
    }
}

