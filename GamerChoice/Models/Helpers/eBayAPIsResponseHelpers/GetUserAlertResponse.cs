using System;
using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class GetUserAlertResponse
    {
        public DateTime Timestamp { get; set; }
        public string Ack { get; set; }
        public string Build { get; set; }
        public string Version { get; set; }
        public Clientalerts ClientAlerts { get; set; }
        public string SessionData { get; set; }
        public List<UserAlertError> Errors { get; set; }
    }

    public class Clientalerts
    {
        public List<Clientalertevent> ClientAlertEvent { get; set; }
    }

    public class Clientalertevent
    {
        public string EventType { get; set; }
        public Fixedpricetransaction FixedPriceTransaction { get; set; }
    }

    public class Fixedpricetransaction
    {
        public string EventType { get; set; }
        public DateTime Timestamp { get; set; }
        public string ItemID { get; set; }
        public int BidCount { get; set; }
        public string SellerUserID { get; set; }
        public DateTime EndTime { get; set; }
        public Currentprice CurrentPrice { get; set; }
        public string Title { get; set; }
        public string GalleryURL { get; set; }
        public int Quantity { get; set; }
        public List<Transaction> Transaction { get; set; }
    }

    public class Currentprice
    {
        public float Value { get; set; }
        public string CurrencyID { get; set; }
    }

    public class Transaction
    {
        public Amountpaid AmountPaid { get; set; }
        public int QuantitySold { get; set; }
        public string BuyerUserID { get; set; }
        public string TransactionID { get; set; }
        public DateTime CreatedDate { get; set; }
        public string OrderLineItemID { get; set; }
    }

    public class Amountpaid
    {
        public float Value { get; set; }
        public string CurrencyID { get; set; }
    }

    public class UserAlertError
    {
        public string ShortMessage { get; set; }
        public string LongMessage { get; set; }
        public string ErrorCode { get; set; }
        public string SeverityCode { get; set; }
        public List<Errorparameter> ErrorParameters { get; set; }
        public string ErrorClassification { get; set; }
    }

    public class Errorparameter
    {
        public string ParamID { get; set; }
    }
}
