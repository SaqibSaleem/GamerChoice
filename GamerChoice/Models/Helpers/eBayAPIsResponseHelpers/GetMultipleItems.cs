using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class GetMultipleItems
    { 
		[XmlRoot(ElementName = "ConvertedCurrentPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class ConvertedCurrentPrice
		{
			[XmlAttribute(AttributeName = "currencyID")]
			public string CurrencyID { get; set; }
			[XmlText]
			public string Text { get; set; }
		}

		[XmlRoot(ElementName = "NameValueList", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class NameValueList
		{
			[XmlElement(ElementName = "Name", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Name { get; set; }
			[XmlElement(ElementName = "Value", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Value { get; set; }
		}

		[XmlRoot(ElementName = "ItemSpecifics", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class ItemSpecifics
		{
			[XmlElement(ElementName = "NameValueList", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public List<NameValueList> NameValueList { get; set; }
		}

		[XmlRoot(ElementName = "Item", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class Item
		{
			[XmlElement(ElementName = "ItemID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ItemID { get; set; }
			[XmlElement(ElementName = "EndTime", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string EndTime { get; set; }
			[XmlElement(ElementName = "ViewItemURLForNaturalSearch", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ViewItemURLForNaturalSearch { get; set; }
			[XmlElement(ElementName = "ListingType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ListingType { get; set; }
			[XmlElement(ElementName = "Location", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Location { get; set; }
			[XmlElement(ElementName = "GalleryURL", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string GalleryURL { get; set; }
			[XmlElement(ElementName = "PictureURL", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public List<string> PictureURL { get; set; }
			[XmlElement(ElementName = "PrimaryCategoryID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string PrimaryCategoryID { get; set; }
			[XmlElement(ElementName = "PrimaryCategoryName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string PrimaryCategoryName { get; set; }
			[XmlElement(ElementName = "BidCount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string BidCount { get; set; }
			[XmlElement(ElementName = "ConvertedCurrentPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public ConvertedCurrentPrice ConvertedCurrentPrice { get; set; }
			[XmlElement(ElementName = "ListingStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ListingStatus { get; set; }
			[XmlElement(ElementName = "TimeLeft", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string TimeLeft { get; set; }
			[XmlElement(ElementName = "Title", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Title { get; set; }
			[XmlElement(ElementName = "ItemSpecifics", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public ItemSpecifics ItemSpecifics { get; set; }
			[XmlElement(ElementName = "HitCount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string HitCount { get; set; }
			[XmlElement(ElementName = "Country", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Country { get; set; }
			[XmlElement(ElementName = "AutoPay", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string AutoPay { get; set; }
			[XmlElement(ElementName = "ConditionID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ConditionID { get; set; }
			[XmlElement(ElementName = "ConditionDisplayName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ConditionDisplayName { get; set; }
			[XmlElement(ElementName = "GlobalShipping", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string GlobalShipping { get; set; }
			[XmlElement(ElementName = "QuantityAvailableHint", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string QuantityAvailableHint { get; set; }
			[XmlElement(ElementName = "DiscountPriceInfo", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public DiscountPriceInfo DiscountPriceInfo { get; set; }
			[XmlElement(ElementName = "ConditionDescription", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ConditionDescription { get; set; }
		}

		[XmlRoot(ElementName = "DiscountPriceInfo", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class DiscountPriceInfo
		{
			[XmlElement(ElementName = "PricingTreatment", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string PricingTreatment { get; set; }
		}

		[XmlRoot(ElementName = "GetMultipleItemsResponse", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class GetMultipleItemsResponse1
		{
			[XmlElement(ElementName = "Timestamp", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Timestamp { get; set; }
			[XmlElement(ElementName = "Ack", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Ack { get; set; }
			[XmlElement(ElementName = "Build", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Build { get; set; }
			[XmlElement(ElementName = "Version", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Version { get; set; }
			[XmlElement(ElementName = "Item", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public List<Item> Item { get; set; }
			[XmlAttribute(AttributeName = "xmlns")]
			public string Xmlns { get; set; }
		}


        // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:ebay:apis:eBLBaseComponents", IsNullable = false)]
        public partial class GetMultipleItemsResponse
        {

            private System.DateTime timestampField;

            private string ackField;

            private string buildField;

            private ushort versionField;

            private GetMultipleItemsResponseItem[] itemField;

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
            [System.Xml.Serialization.XmlElementAttribute("Item")]
            public GetMultipleItemsResponseItem[] Item
            {
                get
                {
                    return this.itemField;
                }
                set
                {
                    this.itemField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMultipleItemsResponseItem
        {

            private object[] itemsField;

            private ItemsChoiceType[] itemsElementNameField;

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute("AutoPay", typeof(bool))]
            [System.Xml.Serialization.XmlElementAttribute("BidCount", typeof(byte))]
            [System.Xml.Serialization.XmlElementAttribute("BuyItNowAvailable", typeof(bool))]
            [System.Xml.Serialization.XmlElementAttribute("ConditionDescription", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("ConditionDisplayName", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("ConditionID", typeof(ushort))]
            [System.Xml.Serialization.XmlElementAttribute("ConvertedBuyItNowPrice", typeof(GetMultipleItemsResponseItemConvertedBuyItNowPrice))]
            [System.Xml.Serialization.XmlElementAttribute("ConvertedCurrentPrice", typeof(GetMultipleItemsResponseItemConvertedCurrentPrice))]
            [System.Xml.Serialization.XmlElementAttribute("Country", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("DiscountPriceInfo", typeof(GetMultipleItemsResponseItemDiscountPriceInfo))]
            [System.Xml.Serialization.XmlElementAttribute("EndTime", typeof(System.DateTime))]
            [System.Xml.Serialization.XmlElementAttribute("GalleryURL", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("GlobalShipping", typeof(bool))]
            [System.Xml.Serialization.XmlElementAttribute("ItemID", typeof(ulong))]
            [System.Xml.Serialization.XmlElementAttribute("ItemSpecifics", typeof(GetMultipleItemsResponseItemItemSpecifics))]
            [System.Xml.Serialization.XmlElementAttribute("ListingStatus", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("ListingType", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("Location", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("PictureURL", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("PrimaryCategoryID", typeof(uint))]
            [System.Xml.Serialization.XmlElementAttribute("PrimaryCategoryName", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("QuantityAvailableHint", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("QuantityThreshold", typeof(byte))]
            [System.Xml.Serialization.XmlElementAttribute("TimeLeft", typeof(string), DataType = "duration")]
            [System.Xml.Serialization.XmlElementAttribute("Title", typeof(string))]
            [System.Xml.Serialization.XmlElementAttribute("ViewItemURLForNaturalSearch", typeof(string))]
            [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemsElementName")]
            public object[] Items
            {
                get
                {
                    return this.itemsField;
                }
                set
                {
                    this.itemsField = value;
                }
            }

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute("ItemsElementName")]
            [System.Xml.Serialization.XmlIgnoreAttribute()]
            public ItemsChoiceType[] ItemsElementName
            {
                get
                {
                    return this.itemsElementNameField;
                }
                set
                {
                    this.itemsElementNameField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMultipleItemsResponseItemConvertedBuyItNowPrice
        {

            private string currencyIDField;

            private decimal valueField;

            /// <remarks/>
            [System.Xml.Serialization.XmlAttributeAttribute()]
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
            [System.Xml.Serialization.XmlTextAttribute()]
            public decimal Value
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
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMultipleItemsResponseItemConvertedCurrentPrice
        {

            private string currencyIDField;

            private decimal valueField;

            /// <remarks/>
            [System.Xml.Serialization.XmlAttributeAttribute()]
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
            [System.Xml.Serialization.XmlTextAttribute()]
            public decimal Value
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
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMultipleItemsResponseItemDiscountPriceInfo
        {

            private GetMultipleItemsResponseItemDiscountPriceInfoOriginalRetailPrice originalRetailPriceField;

            private string pricingTreatmentField;

            private bool soldOneBayField;

            private bool soldOffeBayField;

            /// <remarks/>
            public GetMultipleItemsResponseItemDiscountPriceInfoOriginalRetailPrice OriginalRetailPrice
            {
                get
                {
                    return this.originalRetailPriceField;
                }
                set
                {
                    this.originalRetailPriceField = value;
                }
            }

            /// <remarks/>
            public string PricingTreatment
            {
                get
                {
                    return this.pricingTreatmentField;
                }
                set
                {
                    this.pricingTreatmentField = value;
                }
            }

            /// <remarks/>
            public bool SoldOneBay
            {
                get
                {
                    return this.soldOneBayField;
                }
                set
                {
                    this.soldOneBayField = value;
                }
            }

            /// <remarks/>
            public bool SoldOffeBay
            {
                get
                {
                    return this.soldOffeBayField;
                }
                set
                {
                    this.soldOffeBayField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMultipleItemsResponseItemDiscountPriceInfoOriginalRetailPrice
        {

            private string currencyIDField;

            private decimal valueField;

            /// <remarks/>
            [System.Xml.Serialization.XmlAttributeAttribute()]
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
            [System.Xml.Serialization.XmlTextAttribute()]
            public decimal Value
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
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMultipleItemsResponseItemItemSpecifics
        {

            private GetMultipleItemsResponseItemItemSpecificsNameValueList[] nameValueListField;

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute("NameValueList")]
            public GetMultipleItemsResponseItemItemSpecificsNameValueList[] NameValueList
            {
                get
                {
                    return this.nameValueListField;
                }
                set
                {
                    this.nameValueListField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMultipleItemsResponseItemItemSpecificsNameValueList
        {

            private string nameField;

            private string[] valueField;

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
            [System.Xml.Serialization.XmlElementAttribute("Value")]
            public string[] Value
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
        [System.SerializableAttribute()]
        [System.Xml.Serialization.XmlTypeAttribute(Namespace = "urn:ebay:apis:eBLBaseComponents", IncludeInSchema = false)]
        public enum ItemsChoiceType
        {

            /// <remarks/>
            AutoPay,

            /// <remarks/>
            BidCount,

            /// <remarks/>
            BuyItNowAvailable,

            /// <remarks/>
            ConditionDescription,

            /// <remarks/>
            ConditionDisplayName,

            /// <remarks/>
            ConditionID,

            /// <remarks/>
            ConvertedBuyItNowPrice,

            /// <remarks/>
            ConvertedCurrentPrice,

            /// <remarks/>
            Country,

            /// <remarks/>
            DiscountPriceInfo,

            /// <remarks/>
            EndTime,

            /// <remarks/>
            GalleryURL,

            /// <remarks/>
            GlobalShipping,

            /// <remarks/>
            ItemID,

            /// <remarks/>
            ItemSpecifics,

            /// <remarks/>
            ListingStatus,

            /// <remarks/>
            ListingType,

            /// <remarks/>
            Location,

            /// <remarks/>
            PictureURL,

            /// <remarks/>
            PrimaryCategoryID,

            /// <remarks/>
            PrimaryCategoryName,

            /// <remarks/>
            QuantityAvailableHint,

            /// <remarks/>
            QuantityThreshold,

            /// <remarks/>
            TimeLeft,

            /// <remarks/>
            Title,

            /// <remarks/>
            ViewItemURLForNaturalSearch,
        }


    }
}
