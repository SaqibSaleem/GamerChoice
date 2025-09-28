using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    //public class SKU_Db
    //{
    //    [Key]
    //    public int Id { get; set; }
    //    [Column(TypeName = "varchar(10)")]
    //    public string SKU { get; set; }
    //    public string SKU_Value { get; set; }
    //    public int? UniqueId { get; set; }
    //    public string Condition { get; set; }
    //    public string COMP { get; set; }
    //    //public DateTime? UpdatedDateTime { get; set; }
    //    //public DateTime? AddedDateTime { get; set; } = DateTime.Now;
    //}

    public class SKUDb
    {
        [Key]
        public int PK_SKU_Value { get; set; }
        [Column(TypeName = "varchar(10)")]
        public string SKU { get; set; }
        public int? UniqueId { get; set; }
        public string Condition { get; set; }
        public string COMP { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
    }

    public class MissingDetailsLogs
    {
        public long LogId { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public long? RestockingsId { get; set; }
        public int? LogsKey { get; set; }
        public int? dimensionId { get; set; }
        public string dimensionSku { get; set; }
        public long? PictureId { get; set; }
        public string picturesSku { get; set; }
        public long? PricingId { get; set; }
        public string PricingSku { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public string Category { get; set; }
        public double? UniqueID { get; set; }
    }
    public class ItemAndCategorySpecifics
    { 
        public int? EbayCategoryID { get; set; }
        public string CategorySpecifics { get; set; }
        public string ItemSpecifics { get; set; }
    }
}
