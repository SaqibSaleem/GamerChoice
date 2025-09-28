using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class Logs
    {
        [Key]
        public long Id { get; set; }
        public int? LogId { get; set; }
        public string Print { get; set; }
        public string ProductName { get; set; }
        public string UPC { get; set; }
        public string Platform { get; set; }
        public double? UniqueID { get; set; }
        public string SKU { get; set; }
        public double? SalePrice { get; set; }
        public double? Quantity { get; set; }
        public string Category { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public DateTime? dateTime { get; set; }
        public string TransactionType { get; set; }
        public bool Status { get; set; } = true;
        public string Note { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.Now;
        public DateTime? UpdateDateTime { get; set; } = DateTime.Now;
        public double? Price { get; set; }
        public string AddedByUserEmail { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public long? EbaySalesId { get; set; }
        //public Guid? StandardId { get; set; }
        //public Guid? EditionId { get; set; }
        //public bool? IsVerified { get; set; }
    }
    public class DeletedLogs
    {
        [Key]
        public long Id { get; set; }
        public int? LogId { get; set; }
        public string Print { get; set; }
        public string ProductName { get; set; }
        public string UPC { get; set; }
        public string Platform { get; set; }
        public double? UniqueID { get; set; }
        public string SKU { get; set; }
        public double? SalePrice { get; set; }
        public double? Quantity { get; set; }
        public string Category { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public DateTime? dateTime { get; set; }
        public string TransactionType { get; set; }
        public bool Status { get; set; } = true;
        public string Note { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.Now;
        public DateTime? UpdateDateTime { get; set; } = DateTime.Now;
        public double? Price { get; set; }
        public string AddedByUserEmail { get; set; }
        public bool? IsDeleted { get; set; } = false;
    }

    public class LogsIdList
    {
        public List<long> IdList { get; set; }
        public string AddedByUserEmail { get; set; }
    }

    public class LocallyScannedProductList
    {
        public List<Logs> locallyScannedProductList { get; set; }
    }
    
    

    
}
