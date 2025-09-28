using System;
using System.ComponentModel.DataAnnotations;

namespace Sku_scanning_app.Models
{
    public class JobsLogs
    {
        [Key]
        public int Id { get; set; }
        public string JobName { get; set; }
        public string Message { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool Success { get; set; }
    }
}
