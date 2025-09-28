using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers
{
    public class SalesOrderHelper
    {
        public class SalesOrder
        {
            public string locationId { get; set; }
            public DateTime? AddedDateTime { get; set; }
            public long? LogId { get; set; }
            public List<SalesOrderDetailsPickingHelper> data { get; set; }
        }
        public class SalesOrderPicking
        {
            public string locationId { get; set; }
            public DateTime? AddedDateTime { get; set; }
            public long? LogId { get; set; }
            public List<SaleOrderDetailsHelperPicking> data { get; set; }
        }

        public class SalesOrderDetailForPicking
        {
            public string locationId { get; set; }
            public DateTime? AddedDateTime { get; set; }
            public long? LogId { get; set; }
            public List<GetSalesOrderDetails> data { get; set; }
        }  
        
        public class SalesOrderDetailsProcessedData
        {
            public string locationId { get; set; }  
            public List<SalesOrderDetailsProcessedDataResult> data { get; set; }
        }
        public class SalesOrderLogId
        { 
            public long? LogId { get; set; }
            public List<SalesOrderDetailForPicking> data { get; set; }
        }

        public class SalesOrders
        {
            public List<SalesOrder> salesOrder { get; set; }
        }

        public class TempLog
        {
            public string SKU { get; set; }
            public double? Quantity { get; set; }
        }

        public class inventoryCorrection
        {
            public string Location { get; set; }
            public string Username { get; set; }
            public string UserEmail { get; set; }
            public List<TempLog> SKUs { get; set; }
        }

        public class RestockingStatsHelper
        {
            public string Location { get; set; } 
            public List<TempLog> SKUs { get; set; }
        }
    }
}
