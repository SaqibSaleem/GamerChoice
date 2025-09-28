namespace Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers
{
    public class ValidateAnAddress
    {

       

        public class ValidationstatusAndcandidateAddress
        {
            public Original_Address original_address { get; set; }
            public Matched_Address matched_address { get; set; }
            public Candidate_Addresses[] candidate_addresses { get; set; }
            public bool is_po_box { get; set; }
            public bool is_apo_fpo { get; set; }
            public Validation_Results validation_results { get; set; }
        }

        public class Original_Address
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
            public string formatted_address { get; set; }
        }

        public class Matched_Address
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
            public string formatted_address { get; set; }
        }

        public class Validation_Results
        {
            public string result_code { get; set; }
            public string result_description { get; set; }
            public Result_Details[] result_details { get; set; }
        }

        public class Result_Details
        {
            public string detail_code { get; set; }
            public string detail_description { get; set; }
        }

        public class Candidate_Addresses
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
            public string formatted_address { get; set; }
        }

    }
}
