using System;

namespace Sku_scanning_app.Models
{
    public class NewEggApiResult
    {
        public int Id { get; set; }
        public int Eggid { get; set; }
        public string title { get; set; }
        public string price { get; set; }
        public string shipping { get; set; }
        public string image { get; set; }
        public string link { get; set; }
        public DateTime InsertedDate { get; set; }

        public string upc { get; set; }
    }
}
