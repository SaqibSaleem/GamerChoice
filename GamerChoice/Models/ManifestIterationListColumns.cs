using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ManifestIterationListColumns
    {
        [Key]
        public int Id { get; set; }
        public string ColumnName { get; set; }
        public bool IsShow { get; set; }
        public int OderNo { get; set; }
        public int IdentityNo { get; set; }
    }
}
