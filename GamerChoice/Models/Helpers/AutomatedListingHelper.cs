using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers
{
    public class AutomatedListingHelper
    {
        public object GetEbayMapping(string condition, string category, string APIName, string LogMessage, ApplicationDbContext dbContext)
        {
            try
            {
                var ebayMapping = dbContext.eBayMapping.Where(x => x.Condition == condition && x.Category == category).FirstOrDefault();
                if (ebayMapping == null)
                {
                    ebayMapping = dbContext.eBayMapping.Where(x => x.Condition == condition && x.Category == "Default").FirstOrDefault();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return ebayMapping;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }
        // discussion with Mubasher and Shahbzeb bhai (Oct/Nov 2021)
        public int? GetEbayListingQuantityByQuantityRule(string sku, int? WareHouseQuantity,/* string APIName, string LogMessage,*/ ApplicationDbContext dbContext)
        {
            try
            {
                int? ListingQuantity = 0;
                int? ListingStartValue = 3;
                int? MaxQuantity = 10;
                if ((WareHouseQuantity == null || WareHouseQuantity == 0) && sku != null)
                {
                    var Logs = dbContext.Logs.Where(x => x.SKU == sku && (x.Condition == "New Other" || x.Condition == "New" || x.Condition == "Refurbished Complete" || x.Condition == "Refurbished Incomplete" || x.Condition == "Grade A" || x.Condition == "Grade B" || x.Condition == "Grade C") && (x.Location.ToLower() != "temp" || x.Location.ToLower() != "shrk" || x.Location.ToLower() != "rfrb")).ToList();

                    if (Logs != null)
                    {
                        // get warehouse quantity for sku
                        WareHouseQuantity = (int?)Logs.Sum(x => x.Quantity);
                    }
                }
                if (WareHouseQuantity != null && WareHouseQuantity > 0)
                {
                    //if warehouse quantity is less than 3 then get the warehouse quantiy 
                    if (WareHouseQuantity <= 3)
                    {
                        ListingQuantity = WareHouseQuantity;
                    }
                    else // ware house quantity is greater than 3
                    {
                        for (int i = 0; i < (MaxQuantity - ListingStartValue); i++)
                        {
                            // add 1 in quantity after every multiple of 10  
                            if ((i * 10) <= WareHouseQuantity && WareHouseQuantity < ((i + 1) * 10))
                            {
                                ListingQuantity = ListingStartValue + i;
                                break;
                            }
                            if (WareHouseQuantity >= ((MaxQuantity - ListingStartValue) * 10))
                            {
                                ListingQuantity = MaxQuantity;
                            }
                        }
                    }
                    if (ListingQuantity > MaxQuantity) // maximum quantity can be 10
                    {
                        ListingQuantity = MaxQuantity;
                    }
                }
                //ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return ListingQuantity;
            }
            catch (Exception ex)
            {
                //ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                return -1;
            }
        }
        // Discussion with Shahzeb Bhai 3 jan 2022
        public int? GetEbayListingQuantityByNewQuantityRule(string sku, int? WareHouseQuantity,/* string APIName, string LogMessage,*/ ApplicationDbContext dbContext)
        {
            try
            {
                int? ListingQuantity = 0;
                int? ListingStartValue = 3;
                int? MaxQuantity = 10;
                if ((WareHouseQuantity == null || WareHouseQuantity == 0) && sku != null)
                {
                    var Logs = dbContext.Logs.Where(x => x.SKU == sku && (x.Condition == "New Other" || x.Condition == "New" || x.Condition == "Refurbished Complete" || x.Condition == "Refurbished Incomplete" || x.Condition == "Grade A" || x.Condition == "Grade B" || x.Condition == "Grade C") && (x.Location.ToLower() != "temp" || x.Location.ToLower() != "shrk" || x.Location.ToLower() != "rfrb")).ToList();

                    if (Logs != null)
                    {
                        // get warehouse quantity for sku
                        WareHouseQuantity = (int?)Logs.Sum(x => x.Quantity);
                    }
                }
                if (WareHouseQuantity != null && WareHouseQuantity > 0)
                {
                    //if warehouse quantity is less than 3 then get the warehouse quantiy 
                    if (WareHouseQuantity < 3)
                    {
                        ListingQuantity = WareHouseQuantity;
                    }
                    else if (WareHouseQuantity <= 30 && WareHouseQuantity >= 3)
                    {
                        ListingQuantity = 3;
                    }
                    else // ware house quantity is greater than 30
                    {
                        double temp = ((double)WareHouseQuantity) / 10; // 10% of the quantity
                        double val = Math.Round(temp, 0, MidpointRounding.AwayFromZero);
                        ListingQuantity = (int?)val;
                    }
                    if (ListingQuantity > MaxQuantity) // maximum quantity can be 10
                    {
                        ListingQuantity = MaxQuantity;
                    }
                }
                //ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return ListingQuantity;
            }
            catch (Exception ex)
            {
                //ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                return -1;
            }
        }
    }
}
