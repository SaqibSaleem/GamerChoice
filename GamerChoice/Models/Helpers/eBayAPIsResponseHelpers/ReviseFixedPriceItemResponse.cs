namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
    [System.Xml.Serialization.XmlRoot(Namespace = "urn:ebay:apis:eBLBaseComponents", IsNullable = false)]
    public partial class ReviseFixedPriceItemResponse
    {
        private string category2IDField;

        private string categoryIDField;

        private string discountReasonField;

        private string endTimeField;

        private ReviseFixedPriceItemResponseFees feesField;

        private string itemIDField;

        private ReviseFixedPriceItemResponseProductSuggestions productSuggestionsField;

        private string sKUField;

        private string startTimeField;

        private string ackField;

        private string buildField;

        private string correlationIDField;

        private string duplicateInvocationDetailsField;

        private ReviseFixedPriceItemResponseErrors errorsField;

        private string hardExpirationWarningField;

        private string messageField;

        private string timestampField;

        private string versionField;

        /// <remarks/>
        public string Category2ID
        {
            get
            {
                return this.category2IDField;
            }
            set
            {
                this.category2IDField = value;
            }
        }

        /// <remarks/>
        public string CategoryID
        {
            get
            {
                return this.categoryIDField;
            }
            set
            {
                this.categoryIDField = value;
            }
        }

        /// <remarks/>
        public string DiscountReason
        {
            get
            {
                return this.discountReasonField;
            }
            set
            {
                this.discountReasonField = value;
            }
        }

        /// <remarks/>
        public string EndTime
        {
            get
            {
                return this.endTimeField;
            }
            set
            {
                this.endTimeField = value;
            }
        }

        /// <remarks/>
        public ReviseFixedPriceItemResponseFees Fees
        {
            get
            {
                return this.feesField;
            }
            set
            {
                this.feesField = value;
            }
        }

        /// <remarks/>
        public string ItemID
        {
            get
            {
                return this.itemIDField;
            }
            set
            {
                this.itemIDField = value;
            }
        }

        /// <remarks/>
        public ReviseFixedPriceItemResponseProductSuggestions ProductSuggestions
        {
            get
            {
                return this.productSuggestionsField;
            }
            set
            {
                this.productSuggestionsField = value;
            }
        }

        /// <remarks/>
        public string SKU
        {
            get
            {
                return this.sKUField;
            }
            set
            {
                this.sKUField = value;
            }
        }

        /// <remarks/>
        public string StartTime
        {
            get
            {
                return this.startTimeField;
            }
            set
            {
                this.startTimeField = value;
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
        public string CorrelationID
        {
            get
            {
                return this.correlationIDField;
            }
            set
            {
                this.correlationIDField = value;
            }
        }

        /// <remarks/>
        public string DuplicateInvocationDetails
        {
            get
            {
                return this.duplicateInvocationDetailsField;
            }
            set
            {
                this.duplicateInvocationDetailsField = value;
            }
        }

        /// <remarks/>
        public ReviseFixedPriceItemResponseErrors Errors
        {
            get
            {
                return this.errorsField;
            }
            set
            {
                this.errorsField = value;
            }
        }

        /// <remarks/>
        public string HardExpirationWarning
        {
            get
            {
                return this.hardExpirationWarningField;
            }
            set
            {
                this.hardExpirationWarningField = value;
            }
        }

        /// <remarks/>
        public string Message
        {
            get
            {
                return this.messageField;
            }
            set
            {
                this.messageField = value;
            }
        }

        /// <remarks/>
        public string Timestamp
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
        public string Version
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
    }

    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
    public partial class ReviseFixedPriceItemResponseFees
    {

        private ReviseFixedPriceItemResponseFeesFee feeField;

        private string[] textField;

        /// <remarks/>
        public ReviseFixedPriceItemResponseFeesFee Fee
        {
            get
            {
                return this.feeField;
            }
            set
            {
                this.feeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlText()]
        public string[] Text
        {
            get
            {
                return this.textField;
            }
            set
            {
                this.textField = value;
            }
        }
    }

    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
    public partial class ReviseFixedPriceItemResponseFeesFee
    {

        private ReviseFixedPriceItemResponseFeesFeeFee feeField;

        private string nameField;

        private ReviseFixedPriceItemResponseFeesFeePromotionalDiscount promotionalDiscountField;

        private string[] textField;

        /// <remarks/>
        public ReviseFixedPriceItemResponseFeesFeeFee Fee
        {
            get
            {
                return this.feeField;
            }
            set
            {
                this.feeField = value;
            }
        }

        /// <remarks/>
        public string Name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        public ReviseFixedPriceItemResponseFeesFeePromotionalDiscount PromotionalDiscount
        {
            get
            {
                return this.promotionalDiscountField;
            }
            set
            {
                this.promotionalDiscountField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlText()]
        public string[] Text
        {
            get
            {
                return this.textField;
            }
            set
            {
                this.textField = value;
            }
        }
    }

    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
    public partial class ReviseFixedPriceItemResponseFeesFeeFee
    {

        private string currencyIDField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string currencyID
        {
            get
            {
                return this.currencyIDField;
            }
            set
            {
                this.currencyIDField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlText()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
    public partial class ReviseFixedPriceItemResponseFeesFeePromotionalDiscount
    {

        private string currencyIDField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string currencyID
        {
            get
            {
                return this.currencyIDField;
            }
            set
            {
                this.currencyIDField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlText()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
    public partial class ReviseFixedPriceItemResponseProductSuggestions
    {

        private ReviseFixedPriceItemResponseProductSuggestionsProductSuggestion productSuggestionField;

        private string[] textField;

        /// <remarks/>
        public ReviseFixedPriceItemResponseProductSuggestionsProductSuggestion ProductSuggestion
        {
            get
            {
                return this.productSuggestionField;
            }
            set
            {
                this.productSuggestionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlText()]
        public string[] Text
        {
            get
            {
                return this.textField;
            }
            set
            {
                this.textField = value;
            }
        }
    }

    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
    public partial class ReviseFixedPriceItemResponseProductSuggestionsProductSuggestion
    {

        private string ePIDField;

        private string recommendedField;

        private string stockPhotoField;

        private string titleField;

        private string[] textField;

        /// <remarks/>
        public string EPID
        {
            get
            {
                return this.ePIDField;
            }
            set
            {
                this.ePIDField = value;
            }
        }

        /// <remarks/>
        public string Recommended
        {
            get
            {
                return this.recommendedField;
            }
            set
            {
                this.recommendedField = value;
            }
        }

        /// <remarks/>
        public string StockPhoto
        {
            get
            {
                return this.stockPhotoField;
            }
            set
            {
                this.stockPhotoField = value;
            }
        }

        /// <remarks/>
        public string Title
        {
            get
            {
                return this.titleField;
            }
            set
            {
                this.titleField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlText()]
        public string[] Text
        {
            get
            {
                return this.textField;
            }
            set
            {
                this.textField = value;
            }
        }
    }

    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
    public partial class ReviseFixedPriceItemResponseErrors
    {

        private string errorClassificationField;

        private string errorCodeField;

        private ReviseFixedPriceItemResponseErrorsErrorParameters errorParametersField;

        private string longMessageField;

        private string severityCodeField;

        private string shortMessageField;

        private string[] textField;

        /// <remarks/>
        public string ErrorClassification
        {
            get
            {
                return this.errorClassificationField;
            }
            set
            {
                this.errorClassificationField = value;
            }
        }

        /// <remarks/>
        public string ErrorCode
        {
            get
            {
                return this.errorCodeField;
            }
            set
            {
                this.errorCodeField = value;
            }
        }

        /// <remarks/>
        public ReviseFixedPriceItemResponseErrorsErrorParameters ErrorParameters
        {
            get
            {
                return this.errorParametersField;
            }
            set
            {
                this.errorParametersField = value;
            }
        }

        /// <remarks/>
        public string LongMessage
        {
            get
            {
                return this.longMessageField;
            }
            set
            {
                this.longMessageField = value;
            }
        }

        /// <remarks/>
        public string SeverityCode
        {
            get
            {
                return this.severityCodeField;
            }
            set
            {
                this.severityCodeField = value;
            }
        }

        /// <remarks/>
        public string ShortMessage
        {
            get
            {
                return this.shortMessageField;
            }
            set
            {
                this.shortMessageField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlText()]
        public string[] Text
        {
            get
            {
                return this.textField;
            }
            set
            {
                this.textField = value;
            }
        }
    }

    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
    public partial class ReviseFixedPriceItemResponseErrorsErrorParameters
    {

        private string valueField;

        private string[] textField;

        private string paramIDField;

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlText()]
        public string[] Text
        {
            get
            {
                return this.textField;
            }
            set
            {
                this.textField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string ParamID
        {
            get
            {
                return this.paramIDField;
            }
            set
            {
                this.paramIDField = value;
            }
        }
    }
}