using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers
{
    public class ImagesJson
    {
        public class MyArray
        {
            public string imageUrl { get; set; }
            public string EditedImageUrl { get; set; }
        }

        //public class PackingConfigurations
        //{
        //    public string defaultShippingClass { get; set; }
        //    public string defaultWeightUnit { get; set; }

        //    public List<string> WeightUnits { get; set; }
        //    public List<string> ShippingClass { get; set; }
        //    public List<string> PackageTypes { get; set; }
        //    public string defaultPackageType { get; set; }
        //}


        public class PackingConfigurations
        {
            public string defaultShippingClass { get; set; }
            public string defaultWeightUnit { get; set; }
            public string[] WeightUnits { get; set; }
            public List<string> ShippingClass { get; set; }
            public string[] PackageTypes { get; set; }
            public string defaultPackageType { get; set; }
        }


        public class ImagesArray
        {
            public List<MyArray> MyArray { get; set; }
        }
    }
}
