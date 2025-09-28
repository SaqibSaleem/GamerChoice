using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class PackingPresetCategories
    {
        [Key]
        public int Id { get; set; }
        public int PackingPresetId { get; set; }
        public int CategoryId { get; set; }
    }

    public class eBayToken
    {
        [Key]
        public int Id { get; set; }
        public string token { get; set; }
        public string refreshToken { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.UtcNow; 
        public long refreshTokenExpiryTime { get; set; }
        public DateTime? TokenUpdateTime { get; set; }
    }

}
