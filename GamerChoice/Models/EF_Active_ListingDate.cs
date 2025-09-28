using System;
using System.ComponentModel.DataAnnotations;

namespace Sku_scanning_app.Models
{
    public class EF_Active_ListingDate
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string SKU { get; set; }
        public string Store { get; set; }
        public DateTime? StartDate { get; set; }
    }
}
