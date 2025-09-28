namespace Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers
{
    public class GetAccountInfo
    {

        public class Account_Root
        {
            public Account account { get; set; }
        }

        public class Account
        {
            public int? customer_id { get; set; }
            public int? user_id { get; set; }
            public long account_id { get; set; }
            public int? corporation_id { get; set; }
            public string account_status { get; set; }
            public string gmt_offset_minutes { get; set; }
            public bool daylight_savings_time { get; set; }
            public Meter_Details meter_details { get; set; }
            public Terms terms { get; set; }
            public Customer_Details customer_details { get; set; }
            public string[] capabilities { get; set; }
            public Plan_Details plan_details { get; set; }
            public Globalpost globalpost { get; set; }
            public Pay_On_Use_Details pay_on_use_details { get; set; }
            public Configured_Carriers[] configured_carriers { get; set; }
            public Date_Advance date_advance { get; set; }
            public Internal_Account_Details internal_account_details { get; set; }
        }

        public class Meter_Details
        {
            public int? meter_number { get; set; }
            public Meter_Address meter_address { get; set; }
            public string meter_provider { get; set; }
        }

        public class Meter_Address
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

        public class Terms
        {
            public bool gp { get; set; }
            public bool ar { get; set; }
            public bool sl { get; set; }
            public bool dx { get; set; }
            public bool fx { get; set; }
            public bool ups { get; set; }
            public bool cp { get; set; }
            public bool pg { get; set; }
        }

        public class Customer_Details
        {
            public string username { get; set; }
            public string verification_phone_number { get; set; }
            public string verification_phone_extension { get; set; }
            public Address address { get; set; }
            public string creation_date { get; set; }
            public long per_print_limit { get; set; }
            public int? max_image_count { get; set; }
        }

        public class Address
        {
        }

        public class Plan_Details
        {
            public string plan_id { get; set; }
            public string pending_plan_id { get; set; }
            public int? cost_code_limit { get; set; }
            public int? max_users { get; set; }
        }

        public class Globalpost
        {
            public string first_mile_carrier { get; set; }
        }

        public class Pay_On_Use_Details
        {
            public int? outstanding_label_balance { get; set; }
            public int? max_outstanding_label_balance { get; set; }
        }

        public class Date_Advance
        {
            public int? max_date_advance_envelope { get; set; }
            public int? max_date_advance_mailing_label { get; set; }
            public int? max_date_advance_shipping_label { get; set; }
        }

        public class Internal_Account_Details
        {
            public bool usps_rep { get; set; }
            public string merchant { get; set; }
            public bool endicia_ported_user { get; set; }
            public string balance_id { get; set; }
            public string rateset_type { get; set; }
            public string rateset_id { get; set; }
            public string[] internal_capabilities { get; set; }
            public string rate_token { get; set; }
            public string customer_data { get; set; }
            public Resubmit resubmit { get; set; }
        }

        public class Resubmit
        {
        }

        public class Configured_Carriers
        {
            public string carrier { get; set; }
            public bool customer_owned_account { get; set; }
        }

    }
}
