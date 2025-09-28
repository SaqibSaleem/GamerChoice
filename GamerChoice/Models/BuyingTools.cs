using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class BuyingTools
    {
        public string TotalCost { get; set; }

        public string Msrp { get; set; }
        public string ShippingFeePer { get; set; }
        public List<string> ExcelFiles { get; set; }

        public string FileName { get; set; }

        public string ebayFee { get; set; }

    }

    public class BuyingToolMsrp
    {
        public int Id { get; set; }
        public string TotalCost { get; set; }

        public string Msrp { get; set; }
        public string ShippingFeePer { get; set; }
        public string ExcelFilePath { get; set; }
        public string ExcelSheetId { get; set; }
        public string FileName { get; set; }
        public string ebayFee { get; set; }
        public DateTime InsertedDate { get; set; }

        public int? execuationStatus { get; set; }

        public string TypeOfProcess { get; set; }

        public string sumExtNetShow { get; set; }
        public string extCostSum { get; set; }

        public string netAvg { get; set; }
        public string avgRoi { get; set; }

        public string costAvg { get; set; }

        public int? calculationStatus { get; set; }
    }

    public class BuyingToolExcelDetails
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Manufacturer { get; set; }

        public string Category { get; set; }
        public string Model { get; set; }
        public string Functionality { get; set; }
        public string Condition { get; set; }
        public string UPC { get; set; }
        public int? Quantity { get; set; }
        public string RetailPrice { get; set; }
        public string ExtendedRetailPrice { get; set; }
        public string Sell { get; set; }
        public string UniqueBTId { get; set; }


    }


    public class SettingsBuyingToll
    {
        public int Id { get; set; }

        public string PrimaryPref { get; set; }
        public string SecondaryPref { get; set; }
        public string TertiaryPref { get; set; }
        public DateTime UpdateTime { get; set; }
        public int NoOfDays { get; set; }
    }

    public class UpdateSellValue
    {
        public int id { get; set; }
        public string SellVal { get; set; }
    }

    public class USPSFirstClass
    {
        // obviously you find meaningful names of the 2 properties

        public string Weight { get; set; }
        public string Price { get; set; }
    }

    public class USPSPriorityMail
    {
        // obviously you find meaningful names of the 2 properties

        public string Weight { get; set; }
        public string Price { get; set; }
    }

}
