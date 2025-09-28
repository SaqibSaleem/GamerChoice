using System;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class ClientAlertsLoginResponse
    {
        public DateTime Timestamp { get; set; }
        public string Ack { get; set; }
        public string Build { get; set; }
        public string Version { get; set; }
        public string SessionID { get; set; }
        public string SessionData { get; set; }
    }

}
