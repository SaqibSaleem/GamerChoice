using System;
using System.ComponentModel.DataAnnotations;

namespace Sku_scanning_app.Models
{
    public class EbayStores
    {
        [Key]
        public int Id { get; set; }
        public string StoreName { get; set; }
        public string ClientID { get; set; }
        public string DevID { get; set; }
        public string ClientSecret { get; set; }
        public string encodedCredentials { get; set; }
        public string RefreshToken { get; set; }
        public string AccessToken { get; set; }
        public DateTime AccessToken_Expiry { get; set; }
        public DateTime AddedDate { get; set; }
        public DateTime UpdateTime { get; set; } = DateTime.Now;
        public bool IsActive { get; set; }
        public string PaymentPolicyId { get; set; }
        public string ReturnPolicyId { get; set; }
        public string MerchantLocationKey { get; set; }
        public string eBayAuthToken { get; set; }
        public string ClientAlertsAuthToken { get; set; }
        public DateTime ClientAlertsAuthToken_Expiry { get; set; }
        public string SessionID { get; set; }
        public string SessionData { get; set; }
        public DateTime SessionTimestamp { get; set; }
    }
    public class EbayStoreDD
    {
        public string StoreName { get; set; }
    }
}
