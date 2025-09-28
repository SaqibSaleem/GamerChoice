using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ManifestPdf
    {
        public int Id { get; set; }
        public int ManifestIterationID { get; set; }
        public int PdfType { get; set; }
        public string  PdfSource { get; set; }
        public string FileName { get; set; }
        public string status { get; set; }

    }
}
