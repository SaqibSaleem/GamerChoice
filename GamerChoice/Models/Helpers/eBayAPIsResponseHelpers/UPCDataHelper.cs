using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{

    class CategorySpecificNameValues
    {
        public string Name { get; set; }
        public string UsageConstraint { get; set; }
    }
    class CategorySpecifics_Visbility
    {
        //public string Name { get; set; }
        public string UsageConstraint { get; set; }
        public List<CategorySpecificsAndVisibility> NameList { get; set; }
    }
    
    
     class fieldslist
    {
        public List<ItemSpecifics> itemspecifics { get; set; }
    }
    class CategorySpecificsAndVisibility
    {
        public string Name { get; set; }
        public bool? IsVisible { get; set; } = true;
    }



    class CategorySpecificUsageConstaintValues
    {
        public string UsageConstraint { get; set; }
        public List<string> NameList { get; set; }
    }
       

public class ProductPoints
    {
        public string ProductName { get; set; }
        public string Publisher { get; set; }
        public string ReleaseYear { get; set; }
        public string Platform { get; set; }
        public string Genre { get; set; }
        public string Rating { get; set; }
        public string pricecharting { get; set; }
        public string disccount { get; set; }
        public int Point { get; set; } = 0;
        public string ProductID { get; set; } 
    }

    //public class Products
    //{
    //    public string ProductName { get; set; } 
    //    public string ProductID { get; set; } 
    //}

}
