/* 
 Licensed under the Apache License, Version 2.0

 http://www.apache.org/licenses/LICENSE-2.0
 */
using System;
using System.Xml.Serialization;
using System.Collections.Generic;
namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class UnshipedItemHelper
    {
        [XmlRoot(ElementName = "ErrorParameters", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ErrorParameters
        {
            [XmlElement(ElementName = "Value", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Value { get; set; }
            [XmlAttribute(AttributeName = "ParamID")]
            public string ParamID { get; set; }
        }

        [XmlRoot(ElementName = "Errors", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class Errors
        {
            [XmlElement(ElementName = "ShortMessage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShortMessage { get; set; }
            [XmlElement(ElementName = "LongMessage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string LongMessage { get; set; }
            [XmlElement(ElementName = "ErrorCode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ErrorCode { get; set; }
            [XmlElement(ElementName = "SeverityCode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string SeverityCode { get; set; }
            [XmlElement(ElementName = "ErrorParameters", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ErrorParameters ErrorParameters { get; set; }
            [XmlElement(ElementName = "ErrorClassification", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ErrorClassification { get; set; }
        }

        [XmlRoot(ElementName = "SellingManagerSoldTransaction", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class SellingManagerSoldTransaction
        {
            [XmlElement(ElementName = "TransactionID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string TransactionID { get; set; }
            [XmlElement(ElementName = "SaleRecordID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string SaleRecordID { get; set; }
            [XmlElement(ElementName = "ItemID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ItemID { get; set; }
            [XmlElement(ElementName = "QuantitySold", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string QuantitySold { get; set; }
            [XmlElement(ElementName = "ItemTitle", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ItemTitle { get; set; }
            [XmlElement(ElementName = "ListingType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ListingType { get; set; }
            [XmlElement(ElementName = "Relisted", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Relisted { get; set; }
            [XmlElement(ElementName = "SecondChanceOfferSent", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string SecondChanceOfferSent { get; set; }
            [XmlElement(ElementName = "CustomLabel", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string CustomLabel { get; set; }
            [XmlElement(ElementName = "SoldOn", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string SoldOn { get; set; }
            [XmlElement(ElementName = "ListedOn", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ListedOn { get; set; }
            [XmlElement(ElementName = "CharityListing", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string CharityListing { get; set; }
            [XmlElement(ElementName = "OrderLineItemID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string OrderLineItemID { get; set; }
        }

        [XmlRoot(ElementName = "ShippingAddress", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ShippingAddress
        {
            [XmlElement(ElementName = "Name", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Name { get; set; }
            [XmlElement(ElementName = "PostalCode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PostalCode { get; set; }
        }

        [XmlRoot(ElementName = "ShippingDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ShippingDetails
        {
            [XmlElement(ElementName = "ShippingType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippingType { get; set; }
        }

        [XmlRoot(ElementName = "TotalAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class TotalAmount
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "ActualShippingCost", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ActualShippingCost
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "OrderStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class OrderStatus
        {
            [XmlElement(ElementName = "CheckoutStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string CheckoutStatus { get; set; }
            [XmlElement(ElementName = "PaidStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PaidStatus { get; set; }
            [XmlElement(ElementName = "ShippedStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippedStatus { get; set; }
            [XmlElement(ElementName = "PaymentMethodUsed", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PaymentMethodUsed { get; set; }
            [XmlElement(ElementName = "FeedbackSent", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string FeedbackSent { get; set; }
            [XmlElement(ElementName = "TotalEmailsSent", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string TotalEmailsSent { get; set; }
            [XmlElement(ElementName = "PaidTime", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PaidTime { get; set; }
        }

        [XmlRoot(ElementName = "SalePrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class SalePrice
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "SaleRecord", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class SaleRecord
        {
            [XmlElement(ElementName = "SellingManagerSoldTransaction", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public List<SellingManagerSoldTransaction> SellingManagerSoldTransaction { get; set; }
            [XmlElement(ElementName = "ShippingAddress", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ShippingAddress ShippingAddress { get; set; }
            [XmlElement(ElementName = "ShippingDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ShippingDetails ShippingDetails { get; set; }
            [XmlElement(ElementName = "TotalAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public TotalAmount TotalAmount { get; set; }
            [XmlElement(ElementName = "TotalQuantity", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string TotalQuantity { get; set; }
            [XmlElement(ElementName = "ActualShippingCost", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ActualShippingCost ActualShippingCost { get; set; }
            [XmlElement(ElementName = "OrderStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public OrderStatus OrderStatus { get; set; }
            [XmlElement(ElementName = "SalePrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public SalePrice SalePrice { get; set; }
            [XmlElement(ElementName = "DaysSinceSale", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string DaysSinceSale { get; set; }
            [XmlElement(ElementName = "BuyerID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string BuyerID { get; set; }
            [XmlElement(ElementName = "BuyerEmail", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string BuyerEmail { get; set; }
            [XmlElement(ElementName = "SaleRecordID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string SaleRecordID { get; set; }
            [XmlElement(ElementName = "CreationTime", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string CreationTime { get; set; }
        }

        [XmlRoot(ElementName = "PaginationResult", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class PaginationResult
        {
            [XmlElement(ElementName = "TotalNumberOfPages", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string TotalNumberOfPages { get; set; }
            [XmlElement(ElementName = "TotalNumberOfEntries", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string TotalNumberOfEntries { get; set; }
        }

        [XmlRoot(ElementName = "GetSellingManagerSoldListingsResponse", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class GetSellingManagerSoldListingsResponse
        {
            [XmlElement(ElementName = "Timestamp", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Timestamp { get; set; }
            [XmlElement(ElementName = "Ack", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Ack { get; set; }
            [XmlElement(ElementName = "Errors", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public Errors Errors { get; set; }
            [XmlElement(ElementName = "Version", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Version { get; set; }
            [XmlElement(ElementName = "Build", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Build { get; set; }
            [XmlElement(ElementName = "SaleRecord", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public List<SaleRecord> SaleRecord { get; set; }
            [XmlElement(ElementName = "PaginationResult", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public PaginationResult PaginationResult { get; set; }
            [XmlAttribute(AttributeName = "xmlns")]
            public string Xmlns { get; set; }
        }
    }

}
