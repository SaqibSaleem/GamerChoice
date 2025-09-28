namespace Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers
{
    public class ViewShippingRates
    {

        public class ShippingDetail
        {
            public From_Address from_address { get; set; }
            public To_Address to_address { get; set; }
            public string service_type { get; set; }
            public Package package { get; set; }
            public string delivery_confirmation_type { get; set; }
            public Insurance insurance { get; set; }
            public Customs customs { get; set; }
            public string ship_date { get; set; }
            public bool is_return_label { get; set; }
            public Advanced_Options advanced_options { get; set; }
        }

        public class From_Address
        {
            public string company_name { get; set; }
            public string name { get; set; }
            public string address_line1 { get; set; }
            public string address_line2 { get; set; }
            public string address_line3 { get; set; }
            public string city { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string phone { get; set; }
            public string email { get; set; }
            public string residential_indicator { get; set; }
        }

        public class To_Address
        {
            public string company_name { get; set; }
            public string name { get; set; }
            public string address_line1 { get; set; }
            public string address_line2 { get; set; }
            public string address_line3 { get; set; }
            public string city { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string phone { get; set; }
            public string email { get; set; }
            public string residential_indicator { get; set; }
        }

        public class Package
        {
            public string packaging_type { get; set; }
            public int weight { get; set; }
            public string weight_unit { get; set; }
            public int length { get; set; }
            public int width { get; set; }
            public int height { get; set; }
            public string dimension_unit { get; set; }
        }

        public class Insurance
        {
            public string insurance_provider { get; set; }
            public Insured_Value insured_value { get; set; }
        }

        public class Insured_Value
        {
            public int amount { get; set; }
            public string currency { get; set; }
        }

        public class Customs
        {
            public string contents_type { get; set; }
            public string contents_description { get; set; }
            public string non_delivery_option { get; set; }
            public Sender_Info sender_info { get; set; }
            public Recipient_Info recipient_info { get; set; }
            public Customs_Items[] customs_items { get; set; }
        }

        public class Sender_Info
        {
            public string license_number { get; set; }
            public string certificate_number { get; set; }
            public string invoice_number { get; set; }
            public string internal_transaction_number { get; set; }
            public string passport_number { get; set; }
            public string passport_issue_date { get; set; }
            public string passport_expiration_date { get; set; }
        }

        public class Recipient_Info
        {
            public string tax_id { get; set; }
        }

        public class Customs_Items
        {
            public string item_description { get; set; }
            public int quantity { get; set; }
            public Unit_Value unit_value { get; set; }
            public int item_weight { get; set; }
            public string weight_unit { get; set; }
            public string harmonized_tariff_code { get; set; }
            public string country_of_origin { get; set; }
            public string sku { get; set; }
        }

        public class Unit_Value
        {
            public int amount { get; set; }
            public string currency { get; set; }
        }

        public class Advanced_Options
        {
            public bool non_machinable { get; set; }
            public bool saturday_delivery { get; set; }
            public bool delivered_duty_paid { get; set; }
            public bool hold_for_pickup { get; set; }
            public bool certified_mail { get; set; }
            public bool return_receipt { get; set; }
            public bool return_receipt_electronic { get; set; }
            public Collect_On_Delivery collect_on_delivery { get; set; }
            public Registered_Mail registered_mail { get; set; }
            public bool sunday_delivery { get; set; }
            public bool holiday_delivery { get; set; }
            public bool restricted_delivery { get; set; }
            public bool notice_of_non_delivery { get; set; }
            public Special_Handling special_handling { get; set; }
            public No_Label no_label { get; set; }
            public bool is_pay_on_use { get; set; }
            public Return_Options return_options { get; set; }
        }

        public class Collect_On_Delivery
        {
            public int amount { get; set; }
            public string currency { get; set; }
        }

        public class Registered_Mail
        {
            public int amount { get; set; }
            public string currency { get; set; }
        }

        public class Special_Handling
        {
            public string special_contents_type { get; set; }
            public bool fragile { get; set; }
        }

        public class No_Label
        {
            public bool is_drop_off { get; set; }
            public bool is_prepackaged { get; set; }
        }

        public class Return_Options
        {
            public string outbound_label_id { get; set; }
        }

    }
}
