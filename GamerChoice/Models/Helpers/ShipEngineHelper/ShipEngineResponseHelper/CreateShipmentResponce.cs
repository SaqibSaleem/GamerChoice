
using System;
using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper
{
    public class CreateShipmentResponce
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class CSResponceShipTo
        {
            public string name { get; set; }
            public string phone { get; set; }
            public object company_name { get; set; }
            public string address_line1 { get; set; }
            public object address_line2 { get; set; }
            public object address_line3 { get; set; }
            public string city_locality { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string address_residential_indicator { get; set; }
        }

        public class CSResponceShipFrom
        {
            public string name { get; set; }
            public string phone { get; set; }
            public string company_name { get; set; }
            public string address_line1 { get; set; }
            public string address_line2 { get; set; }
            public object address_line3 { get; set; }
            public string city_locality { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string address_residential_indicator { get; set; }
        }

        public class CSResponceReturnTo
        {
            public string name { get; set; }
            public string phone { get; set; }
            public string company_name { get; set; }
            public string address_line1 { get; set; }
            public string address_line2 { get; set; }
            public object address_line3 { get; set; }
            public string city_locality { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string address_residential_indicator { get; set; }
        }

        public class CSResponceCustoms
        {
            public string contents { get; set; }
            public List<object> customs_items { get; set; }
            public string non_delivery { get; set; }
            public object buyer_shipping_amount_paid { get; set; }
            public object duties_paid { get; set; }
        }

        public class CSResponceAdvancedOptions
        {
            public object bill_to_account { get; set; }
            public object bill_to_country_code { get; set; }
            public object bill_to_party { get; set; }
            public object bill_to_postal_code { get; set; }
            public bool contains_alcohol { get; set; }
            public bool delivered_duty_paid { get; set; }
            public bool non_machinable { get; set; }
            public bool saturday_delivery { get; set; }
            public bool dry_ice { get; set; }
            public object dry_ice_weight { get; set; }
            public object fedex_freight { get; set; }
            public bool third_party_consignee { get; set; }
            public object ancillary_endorsements_option { get; set; }
            public object freight_class { get; set; }
            public object custom_field1 { get; set; }
            public object custom_field2 { get; set; }
            public object custom_field3 { get; set; }
            public object collect_on_delivery { get; set; }
            public object return_pickup_attempts { get; set; }
        }

        public class CSResponceWeight
        {
            public double value { get; set; }
            public string unit { get; set; }
        }

        public class CSResponceDimensions
        {
            public string unit { get; set; }
            public double length { get; set; }
            public double width { get; set; }
            public double height { get; set; }
        }

        public class CSResponceInsuredValue
        {
            public string currency { get; set; }
            public double amount { get; set; }
        }

        public class CSResponceLabelMessages
        {
            public object reference1 { get; set; }
            public object reference2 { get; set; }
            public object reference3 { get; set; }
        }

        public class CSResponcePackage
        {
            public string package_code { get; set; }
            public CSResponceWeight weight { get; set; }
            public CSResponceDimensions dimensions { get; set; }
            public CSResponceInsuredValue insured_value { get; set; }
            public CSResponceLabelMessages label_messages { get; set; }
            public object external_package_id { get; set; }
        }

        public class TotalWeight
        {
            public double value { get; set; }
            public string unit { get; set; }
        }

        public class CSResponceShipment
        {
            public List<object> errors { get; set; }
            public object address_validation { get; set; }
            public string shipment_id { get; set; }
            public string carrier_id { get; set; }
            public string service_code { get; set; }
            public string external_shipment_id { get; set; }
            public DateTime ship_date { get; set; }
            public DateTime created_at { get; set; }
            public DateTime modified_at { get; set; }
            public string shipment_status { get; set; }
            public CSResponceShipTo ship_to { get; set; }
            public CSResponceShipFrom ship_from { get; set; }
            public object warehouse_id { get; set; }
            public CSResponceReturnTo return_to { get; set; }
            public string confirmation { get; set; }
            public CSResponceCustoms customs { get; set; }
            public object external_order_id { get; set; }
            public object order_source_code { get; set; }
            public CSResponceAdvancedOptions advanced_options { get; set; }
            public string insurance_provider { get; set; }
            public List<object> tags { get; set; }
            public List<CSResponcePackage> packages { get; set; }
            public TotalWeight total_weight { get; set; }
            public List<object> items { get; set; }
        }
        public class Error
        {
            public string error_source { get; set; }    
            public string error_type { get; set; }    
            public string error_code { get; set; }    
            public string message { get; set; }    
            public string field_name { get; set; }    
            public string field_value { get; set; }    
        }
        public class CreateShipmentResponceParent
        {
            public bool has_errors { get; set; }
            public List<CSResponceShipment> shipments { get; set; }
            public List<Error> errors { get; set; }
        }


    }
}
