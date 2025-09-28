namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
    [System.Xml.Serialization.XmlRoot(Namespace = "urn:ebay:apis:eBLBaseComponents", IsNullable = false)]
    public partial class GetClientAlertsAuthTokenResponse
    {

        private System.DateTime timestampField;

        private string ackField;

        private ushort versionField;

        private string buildField;

        private string clientAlertsAuthTokenField;

        private System.DateTime hardExpirationTimeField;

        /// <remarks/>
        public System.DateTime Timestamp
        {
            get
            {
                return this.timestampField;
            }
            set
            {
                this.timestampField = value;
            }
        }

        /// <remarks/>
        public string Ack
        {
            get
            {
                return this.ackField;
            }
            set
            {
                this.ackField = value;
            }
        }

        /// <remarks/>
        public ushort Version
        {
            get
            {
                return this.versionField;
            }
            set
            {
                this.versionField = value;
            }
        }

        /// <remarks/>
        public string Build
        {
            get
            {
                return this.buildField;
            }
            set
            {
                this.buildField = value;
            }
        }

        /// <remarks/>
        public string ClientAlertsAuthToken
        {
            get
            {
                return this.clientAlertsAuthTokenField;
            }
            set
            {
                this.clientAlertsAuthTokenField = value;
            }
        }

        /// <remarks/>
        public System.DateTime HardExpirationTime
        {
            get
            {
                return this.hardExpirationTimeField;
            }
            set
            {
                this.hardExpirationTimeField = value;
            }
        }
    }
}
