using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ManifestBackgroundProcessing
    {
        public class Iterations
        {
            public string xpologisticFIle { get; set; }
            public string spreadType { get; set; }
            public string xpologisticInvoice { get; set; }
            public string xpologisticTotal { get; set; }
            public string productInvoice { get; set; }
            public string productTotal { get; set; }
            public string xpologisticInputType { get; set; }
            public string productinvoiceInputType { get; set; }
            public string dlshipmentTotal { get; set; }
            public string customspreadName { get; set; }
         

            public List<string> PdfFiles { get; set; }
            public List<string> ExcelFiles { get; set; }

        }
        
        public class ManifestData
        {
            public List<Iterations> ManifestIterationList { get; set; }
            public List<string> GetList { get; set; }
            public List<IFormFile> files { get; set; }
            

        }
       
    }

}
