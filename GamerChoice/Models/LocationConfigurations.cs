using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class LocationConfigurations
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public int RowCount { get; set; }
        public string RowStartPosition { get; set; }
        public string RowEndPosition { get; set; }
        public int FixtureCount { get; set; }
        public int FixtureStartPosition { get; set; }
        public int FixtureEndPosition { get; set; }
        public int ShelfCount { get; set; }
        public string ShelfStartPosition { get; set; }
        public string ShelfEndPosition { get; set; }
        public int BinCount { get; set; }
        public int BinStartPosition { get; set; }
        public int BinEndPosition { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDateTime { get; set; }
        public bool IsDeleted { get; set; } = false;

    } 
    
    public class LocationConfigurationsHelper
    { 
        public int Id { get; set; }
        public string Title { get; set; }
        public int RowCount { get; set; }
        public string RowStartPosition { get; set; }
        public string RowEndPosition { get; set; }
        public int FixtureCount { get; set; }
        public int FixtureStartPosition { get; set; }
        public int FixtureEndPosition { get; set; }
        public int ShelfCount { get; set; }
        public string ShelfStartPosition { get; set; }
        public string ShelfEndPosition { get; set; }
        public int BinCount { get; set; }
        public int BinStartPosition { get; set; }
        public int BinEndPosition { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDateTime { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string ManualLocation { get; set; } 

    }

    public class ActiveListingLogs
    {
        public int Id { get; set; }
        public string SKU { get; set; }
        public string ItemId { get; set; }
        public string OfferId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public string Condition { get; set; }
        public string Category { get; set; }
        public string ShortError { get; set; }
        public string LongError { get; set; }
        public string ErrorCode { get; set; }
        public string StoreName { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.Now;
    }
    
}
