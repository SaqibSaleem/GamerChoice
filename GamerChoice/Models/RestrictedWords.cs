using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class RestrictedWords
    {
        public int Id { get; set; }
        public string RestrictedWord { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.UtcNow;
    }
    public class NegativeWords
    {
        public int Id { get; set; }
        public string NegativeWord { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.UtcNow;
    }

    public class NegativeWordScrapData
    {
        public int Id { get; set; }
        public string NegativeWord { get; set; }
        public DateTime AddedDateTime { get; set; }  

        public string TypeOfWord { get; set; }
    }
    public class RestrictedWordsHelper
    {
        public List<int> IdList { get; set; }
        public List<string> RestrictedWordList { get; set; } 
    }
    public class NegativeWordsHelper
    {
        public List<int> IdList { get; set; }
        public List<string> NegativeWordsList { get; set; } 
    }


    public class NegativeWordsScrapHelper
    {
        public List<int> IdListGene { get; set; }
        public List<int> IdListSpecific { get; set; }
        public List<string> NegativeWordsListGene { get; set; }
        public List<string> NegativeWordsListSpecific { get; set; }

        public string UPC { get; set; }
    }


    public class AppVersions
    {
        public int Id { get; set; }
        public string Version { get; set; } 
        public bool IsRequired { get; set; } 
        public string diawiLink { get; set; }
        public DateTime dateTime { get; set; } = DateTime.UtcNow;
    }
}
