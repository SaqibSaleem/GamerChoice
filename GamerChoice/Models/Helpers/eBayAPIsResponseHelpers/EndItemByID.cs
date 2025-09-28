using System.Xml.Serialization;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class EndItemByID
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
			[XmlElement(ElementName = "ErrorClassification", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ErrorClassification { get; set; }
			[XmlElement(ElementName = "ErrorCode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ErrorCode { get; set; }
			[XmlElement(ElementName = "ErrorParameters", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public ErrorParameters ErrorParameters { get; set; }
			[XmlElement(ElementName = "LongMessage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string LongMessage { get; set; }
			[XmlElement(ElementName = "SeverityCode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string SeverityCode { get; set; }
			[XmlElement(ElementName = "ShortMessage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ShortMessage { get; set; }
		}

		[XmlRoot(ElementName = "EndItemResponse", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class EndItemResponse
		{
			[XmlElement(ElementName = "EndTime", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string EndTime { get; set; }
			[XmlElement(ElementName = "Ack", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Ack { get; set; }
			[XmlElement(ElementName = "Build", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Build { get; set; }
			[XmlElement(ElementName = "CorrelationID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string CorrelationID { get; set; }
			[XmlElement(ElementName = "Errors", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public Errors Errors { get; set; }
			[XmlElement(ElementName = "HardExpirationWarning", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string HardExpirationWarning { get; set; }
			[XmlElement(ElementName = "Message", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Message { get; set; }
			[XmlElement(ElementName = "Timestamp", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Timestamp { get; set; }
			[XmlElement(ElementName = "Version", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Version { get; set; }
			[XmlAttribute(AttributeName = "xmlns")]
			public string Xmlns { get; set; }
		}
	}
}
