using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class GetMyEbaySellings
    {

        // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:ebay:apis:eBLBaseComponents", IsNullable = false)]
        public partial class GetMyeBaySellingResponse
        {

            private System.DateTime timestampField;

            private string ackField;

            private ushort versionField;

            private string buildField;

            private GetMyeBaySellingResponseActiveList activeListField;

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
            public GetMyeBaySellingResponseActiveList ActiveList
            {
                get
                {
                    return this.activeListField;
                }
                set
                {
                    this.activeListField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveList
        {

            private GetMyeBaySellingResponseActiveListItem[] itemArrayField;

            private GetMyeBaySellingResponseActiveListPaginationResult paginationResultField;

            /// <remarks/>
            [System.Xml.Serialization.XmlArrayItemAttribute("Item", IsNullable = false)]
            public GetMyeBaySellingResponseActiveListItem[] ItemArray
            {
                get
                {
                    return this.itemArrayField;
                }
                set
                {
                    this.itemArrayField = value;
                }
            }

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListPaginationResult PaginationResult
            {
                get
                {
                    return this.paginationResultField;
                }
                set
                {
                    this.paginationResultField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveListItem
        {

            private GetMyeBaySellingResponseActiveListItemBuyItNowPrice buyItNowPriceField;

            private ulong itemIDField;

            private GetMyeBaySellingResponseActiveListItemListingDetails listingDetailsField;

            private string listingDurationField;

            private string listingTypeField;

            private int quantityField;

            private GetMyeBaySellingResponseActiveListItemSellingStatus sellingStatusField;

            private GetMyeBaySellingResponseActiveListItemShippingDetails shippingDetailsField;

            private string timeLeftField;

            private string titleField;

            private int watchCountField;

            private int quantityAvailableField;

            private ushort sKUField;

            private object pictureDetailsField;

            private GetMyeBaySellingResponseActiveListItemClassifiedAdPayPerLeadFee classifiedAdPayPerLeadFeeField;

            private GetMyeBaySellingResponseActiveListItemSellerProfiles sellerProfilesField;

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListItemBuyItNowPrice BuyItNowPrice
            {
                get
                {
                    return this.buyItNowPriceField;
                }
                set
                {
                    this.buyItNowPriceField = value;
                }
            }

            /// <remarks/>
            public ulong ItemID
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
            public GetMyeBaySellingResponseActiveListItemListingDetails ListingDetails
            {
                get
                {
                    return this.listingDetailsField;
                }
                set
                {
                    this.listingDetailsField = value;
                }
            }

            /// <remarks/>
            public string ListingDuration
            {
                get
                {
                    return this.listingDurationField;
                }
                set
                {
                    this.listingDurationField = value;
                }
            }

            /// <remarks/>
            public string ListingType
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
            public int Quantity
            {
                get
                {
                    return this.quantityField;
                }
                set
                {
                    this.quantityField = value;
                }
            }

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListItemSellingStatus SellingStatus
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
            public GetMyeBaySellingResponseActiveListItemShippingDetails ShippingDetails
            {
                get
                {
                    return this.shippingDetailsField;
                }
                set
                {
                    this.shippingDetailsField = value;
                }
            }

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute(DataType = "duration")]
            public string TimeLeft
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
            public int WatchCount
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
            public int QuantityAvailable
            {
                get
                {
                    return this.quantityAvailableField;
                }
                set
                {
                    this.quantityAvailableField = value;
                }
            }

            /// <remarks/>
            public ushort SKU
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
            public object PictureDetails
            {
                get
                {
                    return this.pictureDetailsField;
                }
                set
                {
                    this.pictureDetailsField = value;
                }
            }

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListItemClassifiedAdPayPerLeadFee ClassifiedAdPayPerLeadFee
            {
                get
                {
                    return this.classifiedAdPayPerLeadFeeField;
                }
                set
                {
                    this.classifiedAdPayPerLeadFeeField = value;
                }
            }

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListItemSellerProfiles SellerProfiles
            {
                get
                {
                    return this.sellerProfilesField;
                }
                set
                {
                    this.sellerProfilesField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveListItemBuyItNowPrice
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
        public partial class GetMyeBaySellingResponseActiveListItemListingDetails
        {

            private System.DateTime startTimeField;

            private string viewItemURLField;

            private string viewItemURLForNaturalSearchField;

            /// <remarks/>
            public System.DateTime StartTime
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
            public string ViewItemURL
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
            public string ViewItemURLForNaturalSearch
            {
                get
                {
                    return this.viewItemURLForNaturalSearchField;
                }
                set
                {
                    this.viewItemURLForNaturalSearchField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveListItemSellingStatus
        {

            private GetMyeBaySellingResponseActiveListItemSellingStatusCurrentPrice currentPriceField;

            private int quantitySoldField;

            private bool quantitySoldFieldSpecified;

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListItemSellingStatusCurrentPrice CurrentPrice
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
            public int QuantitySold
            {
                get
                {
                    return this.quantitySoldField;
                }
                set
                {
                    this.quantitySoldField = value;
                }
            }

            /// <remarks/>
            [System.Xml.Serialization.XmlIgnoreAttribute()]
            public bool QuantitySoldSpecified
            {
                get
                {
                    return this.quantitySoldFieldSpecified;
                }
                set
                {
                    this.quantitySoldFieldSpecified = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveListItemSellingStatusCurrentPrice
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
        public partial class GetMyeBaySellingResponseActiveListItemShippingDetails
        {

            private GetMyeBaySellingResponseActiveListItemShippingDetailsShippingServiceOptions shippingServiceOptionsField;

            private string shippingTypeField;

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListItemShippingDetailsShippingServiceOptions ShippingServiceOptions
            {
                get
                {
                    return this.shippingServiceOptionsField;
                }
                set
                {
                    this.shippingServiceOptionsField = value;
                }
            }

            /// <remarks/>
            public string ShippingType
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
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveListItemShippingDetailsShippingServiceOptions
        {

            private GetMyeBaySellingResponseActiveListItemShippingDetailsShippingServiceOptionsShippingServiceCost shippingServiceCostField;

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListItemShippingDetailsShippingServiceOptionsShippingServiceCost ShippingServiceCost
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
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveListItemShippingDetailsShippingServiceOptionsShippingServiceCost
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
        public partial class GetMyeBaySellingResponseActiveListItemClassifiedAdPayPerLeadFee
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
        public partial class GetMyeBaySellingResponseActiveListItemSellerProfiles
        {

            private GetMyeBaySellingResponseActiveListItemSellerProfilesSellerShippingProfile sellerShippingProfileField;

            private GetMyeBaySellingResponseActiveListItemSellerProfilesSellerReturnProfile sellerReturnProfileField;

            private GetMyeBaySellingResponseActiveListItemSellerProfilesSellerPaymentProfile sellerPaymentProfileField;

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListItemSellerProfilesSellerShippingProfile SellerShippingProfile
            {
                get
                {
                    return this.sellerShippingProfileField;
                }
                set
                {
                    this.sellerShippingProfileField = value;
                }
            }

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListItemSellerProfilesSellerReturnProfile SellerReturnProfile
            {
                get
                {
                    return this.sellerReturnProfileField;
                }
                set
                {
                    this.sellerReturnProfileField = value;
                }
            }

            /// <remarks/>
            public GetMyeBaySellingResponseActiveListItemSellerProfilesSellerPaymentProfile SellerPaymentProfile
            {
                get
                {
                    return this.sellerPaymentProfileField;
                }
                set
                {
                    this.sellerPaymentProfileField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveListItemSellerProfilesSellerShippingProfile
        {

            private ulong shippingProfileIDField;

            private string shippingProfileNameField;

            /// <remarks/>
            public ulong ShippingProfileID
            {
                get
                {
                    return this.shippingProfileIDField;
                }
                set
                {
                    this.shippingProfileIDField = value;
                }
            }

            /// <remarks/>
            public string ShippingProfileName
            {
                get
                {
                    return this.shippingProfileNameField;
                }
                set
                {
                    this.shippingProfileNameField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveListItemSellerProfilesSellerReturnProfile
        {

            private ulong returnProfileIDField;

            private string returnProfileNameField;

            /// <remarks/>
            public ulong ReturnProfileID
            {
                get
                {
                    return this.returnProfileIDField;
                }
                set
                {
                    this.returnProfileIDField = value;
                }
            }

            /// <remarks/>
            public string ReturnProfileName
            {
                get
                {
                    return this.returnProfileNameField;
                }
                set
                {
                    this.returnProfileNameField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveListItemSellerProfilesSellerPaymentProfile
        {

            private ulong paymentProfileIDField;

            private string paymentProfileNameField;

            /// <remarks/>
            public ulong PaymentProfileID
            {
                get
                {
                    return this.paymentProfileIDField;
                }
                set
                {
                    this.paymentProfileIDField = value;
                }
            }

            /// <remarks/>
            public string PaymentProfileName
            {
                get
                {
                    return this.paymentProfileNameField;
                }
                set
                {
                    this.paymentProfileNameField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public partial class GetMyeBaySellingResponseActiveListPaginationResult
        {

            private ushort totalNumberOfPagesField;

            private ushort totalNumberOfEntriesField;

            /// <remarks/>
            public ushort TotalNumberOfPages
            {
                get
                {
                    return this.totalNumberOfPagesField;
                }
                set
                {
                    this.totalNumberOfPagesField = value;
                }
            }

            /// <remarks/>
            public ushort TotalNumberOfEntries
            {
                get
                {
                    return this.totalNumberOfEntriesField;
                }
                set
                {
                    this.totalNumberOfEntriesField = value;
                }
            }
        }


    }
}
