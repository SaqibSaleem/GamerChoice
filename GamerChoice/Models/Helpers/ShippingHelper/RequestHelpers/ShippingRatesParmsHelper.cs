using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
namespace Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers
{
    public class ShippingRatesParmsHelper
    {
        public from_address from_address { get; set; }
        public return_address return_address { get; set; }
        public to_address to_address { get; set; }
        public package package { get; set; }
        public label_options label_options { get; set; }
        public email_label email_label { get; set; }
        public string service_type { get; set; }
        public string delivery_confirmation_type { get; set; }
        public string ship_date { get; set; }
        public bool? is_return_label { get; set; } = true;
        public bool? is_test_label { get; set; } = true;
    }
    public class from_address
    {
        public string company_name { get; set; }
        public string name { get; set; }
        public string address_line1 { get; set; }
        public string city { get; set; }
        public string state_province { get; set; }
        public string postal_code { get; set; }
        public string country_code { get; set; }
        public string phone { get; set; }
    }
    public class return_address
    {
        public string company_name { get; set; }
        public string name { get; set; }
        public string address_line1 { get; set; }
        public string city { get; set; }
        public string state_province { get; set; }
        public string postal_code { get; set; }
        public string country_code { get; set; }
        public string phone { get; set; }
    }
    public class to_address
    {
        public string name { get; set; }
        public string address_line1 { get; set; }
        public string address_line2 { get; set; }
        public string city { get; set; }
        public string state_province { get; set; }
        public string postal_code { get; set; }
        public string country_code { get; set; }
        public string phone { get; set; }
    }
    public class package
    {
        public string packaging_type { get; set; }
        public int? weight { get; set; }
        public string weight_unit { get; set; }
        public int? length { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
        public string dimension_unit { get; set; }
    }
    public class label_options
    {
        public string label_size { get; set; }
        public string label_format { get; set; }
    }
    public class email_label
    {
        public string email { get; set; }
        public string email_notes { get; set; }
        public string bcc_email { get; set; }
    }

    public class ShippingPackingInfoUpdated
    {
        public string ServiceCode { get; set; }
        public string SkuPackageDepth { get; set; }
        public string SkuPackageLength { get; set; }
        public string SkuPackageWidth { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string PackageType { get; set; }
    }
    public class GetLabelData
    {
        public string SalesRecordNumber { get; set; }
    }
    public class GetLabels
    {
        public List<GetLabelData> ItemsList { get; set; }
    }
    public class ServiceLimitCheck
    {
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string service_type { get; set; }
        public double? Length { get; set; }
        public double? Width { get; set; }
        public double? Height { get; set; }
        public double? Girth { get; set; }
        public double? MaxWeight { get; set; }
        public bool errorStatus { get; set; } = false;
    }
}
