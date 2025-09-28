using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class UpdateEbayActiveListingHelper
    {
		// using System.Xml.Serialization;
		// XmlSerializer serializer = new XmlSerializer(typeof(ReviseItemResponse));
		// using (StringReader reader = new StringReader(xml))
		// {
		//    var test = (ReviseItemResponse)serializer.Deserialize(reader);
		// }

		[XmlRoot(ElementName = "Fee")]
		public class Fee
		{

			[XmlAttribute(AttributeName = "currencyID")]
			public string CurrencyID { get; set; }

			[XmlText]
			public double Text { get; set; }

			[XmlElement(ElementName = "Name")]
			public string Name { get; set; }

			[XmlElement(ElementName = "Fee")]
			public Fee Fees { get; set; }
		}

		[XmlRoot(ElementName = "Fees")]
		public class Fees
		{

			[XmlElement(ElementName = "Fee")]
			public List<Fee> Fee { get; set; }
		}

		[XmlRoot(ElementName = "ReviseItemResponse")]
		public class ReviseItemResponse
		{

			[XmlElement(ElementName = "Timestamp")]
			public DateTime Timestamp { get; set; }

			[XmlElement(ElementName = "Ack")]
			public string Ack { get; set; }

			[XmlElement(ElementName = "Version")]
			public int Version { get; set; }

			[XmlElement(ElementName = "Build")]
			public string Build { get; set; }

			[XmlElement(ElementName = "ItemID")]
			public double ItemID { get; set; }

			[XmlElement(ElementName = "StartTime")]
			public DateTime StartTime { get; set; }

			[XmlElement(ElementName = "EndTime")]
			public DateTime EndTime { get; set; }

			[XmlElement(ElementName = "Fees")]
			public Fees Fees { get; set; }

			[XmlElement(ElementName = "DiscountReason")]
			public string DiscountReason { get; set; }

			[XmlAttribute(AttributeName = "xmlns")]
			public string Xmlns { get; set; }

			[XmlText]
			public string Text { get; set; }
		} 
	}
}
