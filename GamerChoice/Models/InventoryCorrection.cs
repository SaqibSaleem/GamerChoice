using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class InventoryCorrection
    {
        [Key]
        public long Id { get; set; }
        public string Location { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public string SKU { get; set; }
        public int LogId { get; set; }
        public bool IsAdded { get; set; } = false;
        public bool IsMissing { get; set; } = true;
        public bool IsProcessed { get; set; } = false;
        public DateTime AddedDateTime { get; set; } = DateTime.UtcNow;
        public bool IsDone { get; set; } = false;
        public string Username { get; set; } 
        public string UserEmail { get; set; }
        //public long? UserID { get; set; }
        public DateTime? UpdateDateTime { get; set; } = DateTime.Now;
    }
    public class InventoryCorrectionList
    {
        public List<InventoryCorrection> inventoryCorrectionList { get; set; }
    }

    public class Helper_InventoryCorrection
    { 
        public long? Id { get; set; }
        public string Location { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public object SKU { get; set; }
        public int LogId { get; set; }
        public bool IsAdded { get; set; } = false;
        public bool IsMissing { get; set; } = true;
        public bool IsProcessed { get; set; } = false;
        public DateTime AddedDateTime { get; set; } = DateTime.UtcNow;
        public bool IsDone { get; set; } = false;
        public string Username { get; set; }
        public string UserEmail { get; set; }
        public DateTime? UpdateDateTime { get; set; } = DateTime.Now;
        public bool IsPending { get; set; } = false; 
    }


    public class InventoryCorrectionResult
    {
        public long? Id { get; set; }
        public string Location { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public string SKU { get; set; }
        public int LogId { get; set; }
        public bool IsAdded { get; set; } = false;
        public bool IsMissing { get; set; } = true;
        public bool IsProcessed { get; set; } = false;
        public DateTime AddedDateTime { get; set; } = DateTime.UtcNow;
        public bool IsDone { get; set; } = false;
        public string Username { get; set; }
        public string UserEmail { get; set; }
        public DateTime? UpdateDateTime { get; set; } = DateTime.Now;
        public int? IsPending { get; set; }
        //public long? SalesOrderDetailId { get; set; } = 0;
        //public int? Quantity { get; set; } = 0;
    }
}
