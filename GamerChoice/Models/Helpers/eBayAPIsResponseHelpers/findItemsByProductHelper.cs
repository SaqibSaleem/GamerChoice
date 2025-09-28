using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://www.ebay.com/marketplace/search/v1/services", IsNullable = false)]
    public partial class findItemsByProductResponse
    {

        private string ackField;

        private string versionField;

        private System.DateTime timestampField;

        private findItemsByProductResponseSearchResult searchResultField;

        private findItemsByProductResponsePaginationOutput paginationOutputField;

        private string itemSearchURLField;

        /// <remarks/>
        public string ack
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
        public string version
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
        public System.DateTime timestamp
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
        public findItemsByProductResponseSearchResult searchResult
        {
            get
            {
                return this.searchResultField;
            }
            set
            {
                this.searchResultField = value;
            }
        }

        /// <remarks/>
        public findItemsByProductResponsePaginationOutput paginationOutput
        {
            get
            {
                return this.paginationOutputField;
            }
            set
            {
                this.paginationOutputField = value;
            }
        }

        /// <remarks/>
        public string itemSearchURL
        {
            get
            {
                return this.itemSearchURLField;
            }
            set
            {
                this.itemSearchURLField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResult
    {

        private findItemsByProductResponseSearchResultItem[] itemField;

        private long countField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("item")]
        public findItemsByProductResponseSearchResultItem[] item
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

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public long count
        {
            get
            {
                return this.countField;
            }
            set
            {
                this.countField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResultItem
    {

        private ulong itemIdField;

        private string titleField;

        private string globalIdField;

        private findItemsByProductResponseSearchResultItemPrimaryCategory primaryCategoryField;

        private string galleryURLField;

        private string viewItemURLField;

        private findItemsByProductResponseSearchResultItemProductId productIdField;

        private bool autoPayField;

        private string postalCodeField;

        private string locationField;

        private string countryField;

        private findItemsByProductResponseSearchResultItemShippingInfo shippingInfoField;

        private findItemsByProductResponseSearchResultItemSellingStatus sellingStatusField;

        private findItemsByProductResponseSearchResultItemListingInfo listingInfoField;

        private bool returnsAcceptedField;

        private findItemsByProductResponseSearchResultItemCondition conditionField;

        private bool isMultiVariationListingField;

        private bool topRatedListingField;

        /// <remarks/>
        public ulong itemId
        {
            get
            {
                return this.itemIdField;
            }
            set
            {
                this.itemIdField = value;
            }
        }

        /// <remarks/>
        public string title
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
        public string globalId
        {
            get
            {
                return this.globalIdField;
            }
            set
            {
                this.globalIdField = value;
            }
        }

        /// <remarks/>
        public findItemsByProductResponseSearchResultItemPrimaryCategory primaryCategory
        {
            get
            {
                return this.primaryCategoryField;
            }
            set
            {
                this.primaryCategoryField = value;
            }
        }

        /// <remarks/>
        public string galleryURL
        {
            get
            {
                return this.galleryURLField;
            }
            set
            {
                this.galleryURLField = value;
            }
        }

        /// <remarks/>
        public string viewItemURL
        {
            get
            {
                return this.viewItemURLField;
            }
            set
            {
                this.viewItemURLField = value;
            }
        }

        /// <remarks/>
        public findItemsByProductResponseSearchResultItemProductId productId
        {
            get
            {
                return this.productIdField;
            }
            set
            {
                this.productIdField = value;
            }
        }

        /// <remarks/>
        public bool autoPay
        {
            get
            {
                return this.autoPayField;
            }
            set
            {
                this.autoPayField = value;
            }
        }

        /// <remarks/>
        public string postalCode
        {
            get
            {
                return this.postalCodeField;
            }
            set
            {
                this.postalCodeField = value;
            }
        }

        /// <remarks/>
        public string location
        {
            get
            {
                return this.locationField;
            }
            set
            {
                this.locationField = value;
            }
        }

        /// <remarks/>
        public string country
        {
            get
            {
                return this.countryField;
            }
            set
            {
                this.countryField = value;
            }
        }

        /// <remarks/>
        public findItemsByProductResponseSearchResultItemShippingInfo shippingInfo
        {
            get
            {
                return this.shippingInfoField;
            }
            set
            {
                this.shippingInfoField = value;
            }
        }

        /// <remarks/>
        public findItemsByProductResponseSearchResultItemSellingStatus sellingStatus
        {
            get
            {
                return this.sellingStatusField;
            }
            set
            {
                this.sellingStatusField = value;
            }
        }

        /// <remarks/>
        public findItemsByProductResponseSearchResultItemListingInfo listingInfo
        {
            get
            {
                return this.listingInfoField;
            }
            set
            {
                this.listingInfoField = value;
            }
        }

        /// <remarks/>
        public bool returnsAccepted
        {
            get
            {
                return this.returnsAcceptedField;
            }
            set
            {
                this.returnsAcceptedField = value;
            }
        }

        /// <remarks/>
        public findItemsByProductResponseSearchResultItemCondition condition
        {
            get
            {
                return this.conditionField;
            }
            set
            {
                this.conditionField = value;
            }
        }

        /// <remarks/>
        public bool isMultiVariationListing
        {
            get
            {
                return this.isMultiVariationListingField;
            }
            set
            {
                this.isMultiVariationListingField = value;
            }
        }

        /// <remarks/>
        public bool topRatedListing
        {
            get
            {
                return this.topRatedListingField;
            }
            set
            {
                this.topRatedListingField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResultItemPrimaryCategory
    {

        private long categoryIdField;

        private string categoryNameField;

        /// <remarks/>
        public long categoryId
        {
            get
            {
                return this.categoryIdField;
            }
            set
            {
                this.categoryIdField = value;
            }
        }

        /// <remarks/>
        public string categoryName
        {
            get
            {
                return this.categoryNameField;
            }
            set
            {
                this.categoryNameField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResultItemProductId
    {

        private string typeField;

        private long valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public long Value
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
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResultItemShippingInfo
    {

        private findItemsByProductResponseSearchResultItemShippingInfoShippingServiceCost shippingServiceCostField;

        private string shippingTypeField;

        private string shipToLocationsField;

        private bool expeditedShippingField;

        private bool oneDayShippingAvailableField;

        private long handlingTimeField;

        /// <remarks/>
        public findItemsByProductResponseSearchResultItemShippingInfoShippingServiceCost shippingServiceCost
        {
            get
            {
                return this.shippingServiceCostField;
            }
            set
            {
                this.shippingServiceCostField = value;
            }
        }

        /// <remarks/>
        public string shippingType
        {
            get
            {
                return this.shippingTypeField;
            }
            set
            {
                this.shippingTypeField = value;
            }
        }

        /// <remarks/>
        public string shipToLocations
        {
            get
            {
                return this.shipToLocationsField;
            }
            set
            {
                this.shipToLocationsField = value;
            }
        }

        /// <remarks/>
        public bool expeditedShipping
        {
            get
            {
                return this.expeditedShippingField;
            }
            set
            {
                this.expeditedShippingField = value;
            }
        }

        /// <remarks/>
        public bool oneDayShippingAvailable
        {
            get
            {
                return this.oneDayShippingAvailableField;
            }
            set
            {
                this.oneDayShippingAvailableField = value;
            }
        }

        /// <remarks/>
        public long handlingTime
        {
            get
            {
                return this.handlingTimeField;
            }
            set
            {
                this.handlingTimeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResultItemShippingInfoShippingServiceCost
    {

        private string currencyIdField;

        private decimal valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string currencyId
        {
            get
            {
                return this.currencyIdField;
            }
            set
            {
                this.currencyIdField = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResultItemSellingStatus
    {

        private findItemsByProductResponseSearchResultItemSellingStatusCurrentPrice currentPriceField;

        private findItemsByProductResponseSearchResultItemSellingStatusConvertedCurrentPrice convertedCurrentPriceField;

        private long bidCountField;

        private bool bidCountFieldSpecified;

        private string sellingStateField;

        private string timeLeftField;

        /// <remarks/>
        public findItemsByProductResponseSearchResultItemSellingStatusCurrentPrice currentPrice
        {
            get
            {
                return this.currentPriceField;
            }
            set
            {
                this.currentPriceField = value;
            }
        }

        /// <remarks/>
        public findItemsByProductResponseSearchResultItemSellingStatusConvertedCurrentPrice convertedCurrentPrice
        {
            get
            {
                return this.convertedCurrentPriceField;
            }
            set
            {
                this.convertedCurrentPriceField = value;
            }
        }

        /// <remarks/>
        public long bidCount
        {
            get
            {
                return this.bidCountField;
            }
            set
            {
                this.bidCountField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool bidCountSpecified
        {
            get
            {
                return this.bidCountFieldSpecified;
            }
            set
            {
                this.bidCountFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string sellingState
        {
            get
            {
                return this.sellingStateField;
            }
            set
            {
                this.sellingStateField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(DataType = "duration")]
        public string timeLeft
        {
            get
            {
                return this.timeLeftField;
            }
            set
            {
                this.timeLeftField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResultItemSellingStatusCurrentPrice
    {

        private string currencyIdField;

        private decimal valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string currencyId
        {
            get
            {
                return this.currencyIdField;
            }
            set
            {
                this.currencyIdField = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResultItemSellingStatusConvertedCurrentPrice
    {

        private string currencyIdField;

        private decimal valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string currencyId
        {
            get
            {
                return this.currencyIdField;
            }
            set
            {
                this.currencyIdField = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResultItemListingInfo
    {

        private bool bestOfferEnabledField;

        private bool buyItNowAvailableField;

        private System.DateTime startTimeField;

        private System.DateTime endTimeField;

        private string listingTypeField;

        private bool giftField;

        private ushort watchCountField;

        private bool watchCountFieldSpecified;

        /// <remarks/>
        public bool bestOfferEnabled
        {
            get
            {
                return this.bestOfferEnabledField;
            }
            set
            {
                this.bestOfferEnabledField = value;
            }
        }

        /// <remarks/>
        public bool buyItNowAvailable
        {
            get
            {
                return this.buyItNowAvailableField;
            }
            set
            {
                this.buyItNowAvailableField = value;
            }
        }

        /// <remarks/>
        public System.DateTime startTime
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
        public System.DateTime endTime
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
        public string listingType
        {
            get
            {
                return this.listingTypeField;
            }
            set
            {
                this.listingTypeField = value;
            }
        }

        /// <remarks/>
        public bool gift
        {
            get
            {
                return this.giftField;
            }
            set
            {
                this.giftField = value;
            }
        }

        /// <remarks/>
        public ushort watchCount
        {
            get
            {
                return this.watchCountField;
            }
            set
            {
                this.watchCountField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool watchCountSpecified
        {
            get
            {
                return this.watchCountFieldSpecified;
            }
            set
            {
                this.watchCountFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponseSearchResultItemCondition
    {

        private ushort conditionIdField;

        private string conditionDisplayNameField;

        /// <remarks/>
        public ushort conditionId
        {
            get
            {
                return this.conditionIdField;
            }
            set
            {
                this.conditionIdField = value;
            }
        }

        /// <remarks/>
        public string conditionDisplayName
        {
            get
            {
                return this.conditionDisplayNameField;
            }
            set
            {
                this.conditionDisplayNameField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
    public partial class findItemsByProductResponsePaginationOutput
    {

        private long pageNumberField;

        private long entriesPerPageField;

        private long totalPagesField;

        private long totalEntriesField;

        /// <remarks/>
        public long pageNumber
        {
            get
            {
                return this.pageNumberField;
            }
            set
            {
                this.pageNumberField = value;
            }
        }

        /// <remarks/>
        public long entriesPerPage
        {
            get
            {
                return this.entriesPerPageField;
            }
            set
            {
                this.entriesPerPageField = value;
            }
        }

        /// <remarks/>
        public long totalPages
        {
            get
            {
                return this.totalPagesField;
            }
            set
            {
                this.totalPagesField = value;
            }
        }

        /// <remarks/>
        public long totalEntries
        {
            get
            {
                return this.totalEntriesField;
            }
            set
            {
                this.totalEntriesField = value;
            }
        }
    }
}





//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Xml.Serialization;

//namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
//{
//    public class findItemsByProductHelper
//    {
//		// using System.Xml.Serialization;
//		// XmlSerializer serializer = new XmlSerializer(typeof(FindItemsByProductResponse));
//		// using (StringReader reader = new StringReader(xml))
//		// {
//		//    var test = (FindItemsByProductResponse)serializer.Deserialize(reader);
//		// }

//		[XmlRoot(ElementName = "primaryCategory")]
//		public class PrimaryCategory
//		{

//			[XmlElement(ElementName = "categoryId")]
//			public long CategoryId { get; set; }

//			[XmlElement(ElementName = "categoryName")]
//			public string CategoryName { get; set; }
//		}

//		[XmlRoot(ElementName = "shippingServiceCost")]
//		public class ShippingServiceCost
//		{

//			[XmlAttribute(AttributeName = "currencyId")]
//			public string CurrencyId { get; set; }

//			[XmlText]
//			public double Text { get; set; }
//		}

//		[XmlRoot(ElementName = "shippingInfo")]
//		public class ShippingInfo
//		{

//			[XmlElement(ElementName = "shippingServiceCost")]
//			public ShippingServiceCost ShippingServiceCost { get; set; }

//			[XmlElement(ElementName = "shippingType")]
//			public string ShippingType { get; set; }

//			[XmlElement(ElementName = "shipToLocations")]
//			public string ShipToLocations { get; set; }

//			[XmlElement(ElementName = "expeditedShipping")]
//			public bool ExpeditedShipping { get; set; }

//			[XmlElement(ElementName = "oneDayShippingAvailable")]
//			public bool OneDayShippingAvailable { get; set; }

//			[XmlElement(ElementName = "handlingTime")]
//			public long HandlingTime { get; set; }
//		}

//		[XmlRoot(ElementName = "currentPrice")]
//		public class CurrentPrice
//		{

//			[XmlAttribute(AttributeName = "currencyId")]
//			public string CurrencyId { get; set; }

//			[XmlText]
//			public double Text { get; set; }
//		}

//		[XmlRoot(ElementName = "convertedCurrentPrice")]
//		public class ConvertedCurrentPrice
//		{

//			[XmlAttribute(AttributeName = "currencyId")]
//			public string CurrencyId { get; set; }

//			[XmlText]
//			public double Text { get; set; }
//		}

//		[XmlRoot(ElementName = "sellingStatus")]
//		public class SellingStatus
//		{

//			[XmlElement(ElementName = "currentPrice")]
//			public CurrentPrice CurrentPrice { get; set; }

//			[XmlElement(ElementName = "convertedCurrentPrice")]
//			public ConvertedCurrentPrice ConvertedCurrentPrice { get; set; }

//			[XmlElement(ElementName = "sellingState")]
//			public string SellingState { get; set; }

//			[XmlElement(ElementName = "timeLeft")]
//			public string TimeLeft { get; set; }

//			[XmlElement(ElementName = "bidCount")]
//			public long BidCount { get; set; }
//		}

//		[XmlRoot(ElementName = "listingInfo")]
//		public class ListingInfo
//		{

//			[XmlElement(ElementName = "bestOfferEnabled")]
//			public bool BestOfferEnabled { get; set; }

//			[XmlElement(ElementName = "buyItNowAvailable")]
//			public bool BuyItNowAvailable { get; set; }

//			[XmlElement(ElementName = "startTime")]
//			public DateTime StartTime { get; set; }

//			[XmlElement(ElementName = "endTime")]
//			public DateTime EndTime { get; set; }

//			[XmlElement(ElementName = "listingType")]
//			public string ListingType { get; set; }

//			[XmlElement(ElementName = "gift")]
//			public bool Gift { get; set; }

//			[XmlElement(ElementName = "watchCount")]
//			public long WatchCount { get; set; }
//		}

//		[XmlRoot(ElementName = "condition")]
//		public class Condition
//		{

//			[XmlElement(ElementName = "conditionId")]
//			public long ConditionId { get; set; }

//			[XmlElement(ElementName = "conditionDisplayName")]
//			public string ConditionDisplayName { get; set; }
//		}

//		[XmlRoot(ElementName = "item")]
//		public class Item
//		{

//			[XmlElement(ElementName = "itemId")]
//			public double ItemId { get; set; }

//			[XmlElement(ElementName = "title")]
//			public string Title { get; set; }

//			[XmlElement(ElementName = "globalId")]
//			public string GlobalId { get; set; }

//			[XmlElement(ElementName = "primaryCategory")]
//			public PrimaryCategory PrimaryCategory { get; set; }

//			[XmlElement(ElementName = "galleryURL")]
//			public string GalleryURL { get; set; }

//			[XmlElement(ElementName = "viewItemURL")]
//			public string ViewItemURL { get; set; }

//			[XmlElement(ElementName = "autoPay")]
//			public bool AutoPay { get; set; }

//			[XmlElement(ElementName = "postalCode")]
//			public string PostalCode { get; set; }

//			[XmlElement(ElementName = "location")]
//			public string Location { get; set; }

//			[XmlElement(ElementName = "country")]
//			public string Country { get; set; }

//			[XmlElement(ElementName = "shippingInfo")]
//			public ShippingInfo ShippingInfo { get; set; }

//			[XmlElement(ElementName = "sellingStatus")]
//			public SellingStatus SellingStatus { get; set; }

//			[XmlElement(ElementName = "listingInfo")]
//			public ListingInfo ListingInfo { get; set; }

//			[XmlElement(ElementName = "returnsAccepted")]
//			public bool ReturnsAccepted { get; set; }

//			[XmlElement(ElementName = "condition")]
//			public Condition Condition { get; set; }

//			[XmlElement(ElementName = "isMultiVariationListing")]
//			public bool IsMultiVariationListing { get; set; }

//			[XmlElement(ElementName = "topRatedListing")]
//			public bool TopRatedListing { get; set; }

//			[XmlElement(ElementName = "productId")]
//			public ProductId ProductId { get; set; }

//			[XmlElement(ElementName = "subtitle")]
//			public string Subtitle { get; set; }

//			[XmlElement(ElementName = "discountPriceInfo")]
//			public DiscountPriceInfo DiscountPriceInfo { get; set; }
//		}

//		[XmlRoot(ElementName = "productId")]
//		public class ProductId
//		{

//			[XmlAttribute(AttributeName = "type")]
//			public string Type { get; set; }

//			[XmlText]
//			public long Text { get; set; }
//		}

//		[XmlRoot(ElementName = "originalRetailPrice")]
//		public class OriginalRetailPrice
//		{

//			[XmlAttribute(AttributeName = "currencyId")]
//			public string CurrencyId { get; set; }

//			[XmlText]
//			public double Text { get; set; }
//		}

//		[XmlRoot(ElementName = "discountPriceInfo")]
//		public class DiscountPriceInfo
//		{

//			[XmlElement(ElementName = "originalRetailPrice")]
//			public OriginalRetailPrice OriginalRetailPrice { get; set; }

//			[XmlElement(ElementName = "minimumAdvertisedPriceExposure")]
//			public string MinimumAdvertisedPriceExposure { get; set; }

//			[XmlElement(ElementName = "pricingTreatment")]
//			public string PricingTreatment { get; set; }
//		}

//		[XmlRoot(ElementName = "searchResult")]
//		public class SearchResult
//		{

//			[XmlElement(ElementName = "item")]
//			public List<Item> Item { get; set; }

//			[XmlAttribute(AttributeName = "count")]
//			public long Count { get; set; }

//			[XmlText]
//			public string Text { get; set; }
//		}

//		[XmlRoot(ElementName = "paginationOutput")]
//		public class PaginationOutput
//		{

//			[XmlElement(ElementName = "pageNumber")]
//			public long PageNumber { get; set; }

//			[XmlElement(ElementName = "entriesPerPage")]
//			public long EntriesPerPage { get; set; }

//			[XmlElement(ElementName = "totalPages")]
//			public long TotalPages { get; set; }

//			[XmlElement(ElementName = "totalEntries")]
//			public long TotalEntries { get; set; }
//		}

//		[XmlRoot(ElementName = "findItemsByProductResponse")]
//		public class FindItemsByProductResponse
//		{

//			[XmlElement(ElementName = "ack")]
//			public string Ack { get; set; }

//			[XmlElement(ElementName = "version")]
//			public DateTime Version { get; set; }

//			[XmlElement(ElementName = "timestamp")]
//			public DateTime Timestamp { get; set; }

//			[XmlElement(ElementName = "searchResult")]
//			public SearchResult SearchResult { get; set; }

//			[XmlElement(ElementName = "paginationOutput")]
//			public PaginationOutput PaginationOutput { get; set; }

//			[XmlElement(ElementName = "itemSearchURL")]
//			public string ItemSearchURL { get; set; }

//			[XmlAttribute(AttributeName = "xmlns")]
//			public string Xmlns { get; set; }

//			[XmlText]
//			public string Text { get; set; }
//		}


//	}
//}
