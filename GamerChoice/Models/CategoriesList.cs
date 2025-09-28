using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    //public class CategoriesList
    //{
    //    [Key]
    //    public int Id { get; set; }
    //    public string InternalCategory { get; set; }
    //    public string EbayCategoryPath { get; set; }
    //    public int? EbayCategoryID { get; set; }
    //    public string Fields { get; set; }
    //    public string FieldValues { get; set; }
    //} 
    public class CategorySpecifics
    {
        [Key]
        public int Id { get; set; }
        public string InternalCategory { get; set; }
        public string EbayCategoryPath { get; set; }
        public int? EbayCategoryID { get; set; }
        public string Fields { get; set; }
        public string FieldValues { get; set; }
        //public DateTime? UpdatedDateTime { get; set; }
        //public DateTime? AddedDateTime { get; set; } = DateTime.Now;
    }
}
