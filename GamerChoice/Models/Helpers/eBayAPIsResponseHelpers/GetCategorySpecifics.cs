/* 
 Licensed under the Apache License, Version 2.0

 http://www.apache.org/licenses/LICENSE-2.0
 */
using System;
using System.Xml.Serialization;
using System.Collections.Generic;
namespace Xml2CSharp
{
	[XmlRoot(ElementName = "ValidationRules", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ValidationRules
	{
		[XmlElement(ElementName = "ValueType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ValueType { get; set; }
		[XmlElement(ElementName = "MinValues", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string MinValues { get; set; }
		[XmlElement(ElementName = "MaxValues", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string MaxValues { get; set; }
		[XmlElement(ElementName = "SelectionMode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string SelectionMode { get; set; }
		[XmlElement(ElementName = "UsageConstraint", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string UsageConstraint { get; set; }
		[XmlElement(ElementName = "VariationSpecifics", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string VariationSpecifics { get; set; }
		[XmlElement(ElementName = "Relationship", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public Relationship Relationship { get; set; }
		[XmlElement(ElementName = "AspectUsage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string AspectUsage { get; set; }
		[XmlElement(ElementName = "MaxValueLength", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string MaxValueLength { get; set; }
	}

	[XmlRoot(ElementName = "ValueRecommendation", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ValueRecommendation
	{
		[XmlElement(ElementName = "Value", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Value { get; set; }
		[XmlElement(ElementName = "ValidationRules", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ValidationRules ValidationRules { get; set; }
	}

	[XmlRoot(ElementName = "NameRecommendation", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class NameRecommendation
	{
		[XmlElement(ElementName = "Name", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Name { get; set; }
		[XmlElement(ElementName = "ValidationRules", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ValidationRules ValidationRules { get; set; }
		[XmlElement(ElementName = "ValueRecommendation", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public List<ValueRecommendation> ValueRecommendation { get; set; }
		[XmlElement(ElementName = "HelpText", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string HelpText { get; set; }
	}

	[XmlRoot(ElementName = "Relationship", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class Relationship
	{
		[XmlElement(ElementName = "ParentName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ParentName { get; set; }
		[XmlElement(ElementName = "ParentValue", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ParentValue { get; set; }
	}

	[XmlRoot(ElementName = "Recommendations", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class Recommendations
	{
		[XmlElement(ElementName = "CategoryID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string CategoryID { get; set; }
		[XmlElement(ElementName = "NameRecommendation", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public List<NameRecommendation> NameRecommendation { get; set; }
	}

	[XmlRoot(ElementName = "GetCategorySpecificsResponse", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class GetCategorySpecificsResponse
	{
		[XmlElement(ElementName = "Timestamp", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Timestamp { get; set; }
		[XmlElement(ElementName = "Ack", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Ack { get; set; }
		[XmlElement(ElementName = "Version", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Version { get; set; }
		[XmlElement(ElementName = "Build", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Build { get; set; }
		[XmlElement(ElementName = "Recommendations", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public Recommendations Recommendations { get; set; }
		[XmlAttribute(AttributeName = "xmlns")]
		public string Xmlns { get; set; }
	}

}




///* 
// Licensed under the Apache License, Version 2.0

// http://www.apache.org/licenses/LICENSE-2.0
// */
//using System;
//using System.Xml.Serialization;
//using System.Collections.Generic;
//namespace GetCategorySpecifics
//{
//	[XmlRoot(ElementName = "ValidationRules", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//	public class ValidationRules
//	{
//		[XmlElement(ElementName = "ValueType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string ValueType { get; set; }
//		[XmlElement(ElementName = "MinValues", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string MinValues { get; set; }
//		[XmlElement(ElementName = "MaxValues", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string MaxValues { get; set; }
//		[XmlElement(ElementName = "SelectionMode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string SelectionMode { get; set; }
//		[XmlElement(ElementName = "UsageConstraint", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string UsageConstraint { get; set; }
//		[XmlElement(ElementName = "VariationSpecifics", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string VariationSpecifics { get; set; }
//		[XmlElement(ElementName = "MaxValueLength", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string MaxValueLength { get; set; }
//		[XmlElement(ElementName = "Relationship", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public Relationship Relationship { get; set; }
//	}

//	[XmlRoot(ElementName = "ValueRecommendation", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//	public class ValueRecommendation
//	{
//		[XmlElement(ElementName = "Value", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string Value { get; set; }
//		[XmlElement(ElementName = "ValidationRules", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string ValidationRules { get; set; }
//	}

//	[XmlRoot(ElementName = "NameRecommendation", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//	public class NameRecommendation
//	{
//		[XmlElement(ElementName = "Name", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string Name { get; set; }
//		[XmlElement(ElementName = "ValidationRules", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public ValidationRules ValidationRules { get; set; }
//		[XmlElement(ElementName = "ValueRecommendation", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public List<ValueRecommendation> ValueRecommendation { get; set; }
//		[XmlElement(ElementName = "HelpText", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string HelpText { get; set; }
//	}

//	[XmlRoot(ElementName = "Relationship", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//	public class Relationship
//	{
//		[XmlElement(ElementName = "ParentName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string ParentName { get; set; }
//	}

//	[XmlRoot(ElementName = "Recommendations", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//	public class Recommendations
//	{
//		[XmlElement(ElementName = "CategoryID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string CategoryID { get; set; }
//		[XmlElement(ElementName = "NameRecommendation", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public List<NameRecommendation> NameRecommendation { get; set; }
//	}

//	[XmlRoot(ElementName = "GetCategorySpecificsResponse", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//	public class GetCategorySpecificsResponse
//	{
//		[XmlElement(ElementName = "Timestamp", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string Timestamp { get; set; }
//		[XmlElement(ElementName = "Ack", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string Ack { get; set; }
//		[XmlElement(ElementName = "Version", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string Version { get; set; }
//		[XmlElement(ElementName = "Build", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public string Build { get; set; }
//		[XmlElement(ElementName = "Recommendations", Namespace = "urn:ebay:apis:eBLBaseComponents")]
//		public Recommendations Recommendations { get; set; }
//		[XmlAttribute(AttributeName = "xmlns")]
//		public string Xmlns { get; set; }
//	}

//}