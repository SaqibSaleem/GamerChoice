using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class Notifications
    {
        [Key]
        public int Id { get; set; }
        public int IterationId { get; set; }
        public string ActiveListingLogId { get; set; }
        public string Detail { get; set; }
        public bool IsSeen { get; set; }
        public string status { get; set; }
        public DateTime NotificationDate { get; set; }
        public string EbayFilePath { get; set; }
        public string UpdatedPriceSKU { get; set; }
        public string UpdateImageandPacking { get; set; }
        public string StoreName { get; set; }
        public string TransactionId { get; set; }

    }
}
