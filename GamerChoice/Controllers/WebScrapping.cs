using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using HtmlAgilityPack;
using System.Collections.Generic;
using Sku_scanning_app.Models;
using System.Net;
using System;
using System.Management;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Nancy;
using Sku_scanning_app.Data;
using Microsoft.AspNetCore.Hosting;
using Sku_scanning_app.Models.Helpers;
using System.Linq;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using RestSharp;
using Newtonsoft.Json;
using Sku_scanning_app.Models.DAL;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using Sku_scanning_app.Models.Helpers.WebScrappingHelpers;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using SkiaSharp;

namespace Sku_scanning_app.Controllers
{
    public class WebScrapping : Controller
    {
        protected readonly ApplicationDbContext dbContext;

        protected double priceLowerBound = 0;
        protected double priceUpperBound = 0;

        protected double priceAverage = 0;
        protected double priceLowerBound1 = 0;
        protected double priceUpperBound1 = 0;

        protected double priceAverage1 = 0;
        //New
        protected double priceAverageNew = 0;
        protected double priceLowerBoundNew = double.MinValue;
        protected double priceUpperBoundNew = double.MaxValue;
        // Used
        protected double priceAverageUsed = 0;
        protected double priceLowerBoundUsed = double.MinValue;
        protected double priceUpperBoundUsed = double.MaxValue;
        // New (Other)
        protected double priceAverageNewOther = 0;
        protected double priceLowerBoundNewOther = 0;
        protected double priceUpperBoundNewOther = 0;
        // Brand New
        protected double priceAverageBrandNew = 0;
        protected double priceLowerBoundBrandNew = 0;
        protected double priceUpperBoundBrandNew = 0;
        // Pre-Owned

        protected double priceAveragePreOwned = 0;
        protected double priceLowerBoundPreOwned = 0;
        protected double priceUpperBoundPreOwned = 0;

        // Refurbished
        protected double priceAverageRefurbished = 0;
        protected double priceLowerBoundRefurbished = 0;
        protected double priceUpperBoundRefurbished = 0;

        // OpenBox
        protected double priceAverageOpenBox = 0;
        protected double priceLowerBoundOpenBox = 0;
        protected double priceUpperBoundOpenBox = 0;


        // PartsOnly
        protected double priceAveragePart = 0;
        protected double priceLowerBoundPart = 0;
        protected double priceUpperBoundPart = 0;


        //private readonly IHttpContextAccessor _httpContextAccessor;
        //public WebScrapping(IHttpContextAccessor httpContextAccessor)
        //{
        //    _httpContextAccessor = httpContextAccessor;
        //}
        static Stack<string> upcStack = new Stack<string>();
        public WebScrapping(ApplicationDbContext context/*, IHostingEnvironment environment*/)
        {
            dbContext = context;
            //_environment = environment;
            //ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetScrappedDataOfMultipleUpcsAsync(string Upcs = "")
        {

            List<ProductUpc> list = new List<ProductUpc>();
            HttpClient client = new HttpClient();
            if (!string.IsNullOrEmpty(Upcs))
            {
                int i = 0;
                foreach (var upc in Upcs.Split(','))
                {
                    try
                    {
                        ConstantHelpers constantHelpers = new ConstantHelpers();
                        UPCScrapedData obj = new UPCScrapedData();
                        string inputfield = upc.ToString();
                        if (upc.Length < 10)
                        {
                            if (upc != null)
                            {
                                inputfield = constantHelpers.GetSevenDigitSkuString(inputfield);

                            }
                            //baker

                            var skudata = dbContext.Logs.Where(a => a.SKU == inputfield).FirstOrDefault();
                            if (skudata != null)
                            {
                                obj = dbContext.UPCScrapedData.Where(x => x.UPC == skudata.UPC).FirstOrDefault();
                                //Assume upc always found and  if (obj == null) will never execute
                                if (obj == null)
                                {
                                    ProductUpc ucpProduct = new ProductUpc()
                                    {
                                        Id = i,
                                        Upc = skudata.UPC,
                                        ProductTitle = new UPCScrapedDataDAL().ScrapUPCData(new LogsHelper.GetLogsForScanningProductHelper()
                                        {
                                            UPC = skudata.UPC,
                                            ProductName = null,
                                            Category = null,
                                            isForScrap = null,
                                            ScrapPartialData = null,
                                            Condition = null
                                        },
                                        dbContext,
                                       "api/UPCScrapedData/",
                                        ""
                                        ).ProductName
                                    };
                                    if (!string.IsNullOrEmpty(ucpProduct.ProductTitle))
                                        list.Add(ucpProduct);



                                    ////

                                    SaveNewEggAndWalMart(skudata.UPC);

                                }
                                else
                                {
                                    ProductUpc ucpProduct = new ProductUpc()
                                    {
                                        Id = i,
                                        //Upc = upc,
                                        Upc = obj.UPC,
                                        ProductTitle = obj != null ? obj.ProductName : ""
                                    };
                                    if (!string.IsNullOrEmpty(ucpProduct.ProductTitle))
                                        list.Add(ucpProduct);


                                    SaveNewEggAndWalMart(obj.UPC);
                                }
                            }
                            else
                            {


                            }

                        }
                        else
                        {


                            obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();

                            if (obj == null)
                            {
                                ProductUpc ucpProduct = new ProductUpc()
                                {
                                    Id = i,
                                    Upc = upc,
                                    ProductTitle = new UPCScrapedDataDAL().ScrapUPCData(new LogsHelper.GetLogsForScanningProductHelper()
                                    {
                                        UPC = upc,
                                        ProductName = null,
                                        Category = null,
                                        isForScrap = null,
                                        ScrapPartialData = null,
                                        Condition = null
                                    },
                                    dbContext,
                                   "api/UPCScrapedData/",
                                    ""
                                    ).ProductName
                                };
                                if (!string.IsNullOrEmpty(ucpProduct.ProductTitle))
                                    list.Add(ucpProduct);



                                SaveNewEggAndWalMart(upc);
                            }
                            else
                            {
                                ProductUpc ucpProduct = new ProductUpc()
                                {
                                    Id = i,
                                    Upc = upc,

                                    ProductTitle = obj != null ? obj.ProductName : ""
                                };
                                if (!string.IsNullOrEmpty(ucpProduct.ProductTitle))
                                    list.Add(ucpProduct);

                                ///
                                SaveNewEggAndWalMart(upc);
                            }
                        }
                    }
                    catch (Exception e)
                    {

                        //return partialview("_upcslistmapping",upcs);
                    }
                    i++;
                }
            }
            return PartialView("_UpcsListMapping", list);

        }

        public List<ProductUpc> GetScrappedDataOfMultipleUpcsNextPage(string Upcs = "")
        {

            List<ProductUpc> list = new List<ProductUpc>();
            HttpClient client = new HttpClient();
            if (!string.IsNullOrEmpty(Upcs))
            {
                int i = 0;
                foreach (var upc in Upcs.Split(','))
                {
                    try
                    {
                        ConstantHelpers constantHelpers = new ConstantHelpers();
                        UPCScrapedData obj = new UPCScrapedData();
                        string inputfield = upc.ToString();
                        if (upc.Length < 10)
                        {
                            if (upc != null)
                            {
                                inputfield = constantHelpers.GetSevenDigitSkuString(inputfield);

                            }
                            //baker

                            var skudata = dbContext.Logs.Where(a => a.SKU == inputfield).FirstOrDefault();
                            if (skudata != null)
                            {
                                obj = dbContext.UPCScrapedData.Where(x => x.UPC == skudata.UPC).FirstOrDefault();
                                //Assume upc always found and  if (obj == null) will never execute
                                if (obj == null)
                                {
                                    ProductUpc ucpProduct = new ProductUpc()
                                    {
                                        Id = i,
                                        Upc = skudata.UPC,
                                        ProductTitle = new UPCScrapedDataDAL().ScrapUPCData(new LogsHelper.GetLogsForScanningProductHelper()
                                        {
                                            UPC = skudata.UPC,
                                            ProductName = null,
                                            Category = null,
                                            isForScrap = null,
                                            ScrapPartialData = null,
                                            Condition = null
                                        },
                                        dbContext,
                                       "api/UPCScrapedData/",
                                        ""
                                        ).ProductName
                                    };
                                    if (!string.IsNullOrEmpty(ucpProduct.ProductTitle))
                                        list.Add(ucpProduct);


                                    ////

                                    SaveNewEggAndWalMart(skudata.UPC);
                                }
                                else
                                {
                                    ProductUpc ucpProduct = new ProductUpc()
                                    {
                                        Id = i,
                                        //Upc = upc,
                                        Upc = obj.UPC,
                                        ProductTitle = obj != null ? obj.ProductName : ""
                                    };
                                    if (!string.IsNullOrEmpty(ucpProduct.ProductTitle))
                                        list.Add(ucpProduct);

                                    //
                                    SaveNewEggAndWalMart(obj.UPC);
                                }
                            }
                            else
                            {


                            }

                        }
                        else
                        {


                            obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();

                            if (obj == null)
                            {
                                ProductUpc ucpProduct = new ProductUpc()
                                {
                                    Id = i,
                                    Upc = upc,
                                    ProductTitle = new UPCScrapedDataDAL().ScrapUPCData(new LogsHelper.GetLogsForScanningProductHelper()
                                    {
                                        UPC = upc,
                                        ProductName = null,
                                        Category = null,
                                        isForScrap = null,
                                        ScrapPartialData = null,
                                        Condition = null
                                    },
                                    dbContext,
                                   "api/UPCScrapedData/",
                                    ""
                                    ).ProductName
                                };
                                if (!string.IsNullOrEmpty(ucpProduct.ProductTitle))
                                    list.Add(ucpProduct);



                                ////

                                SaveNewEggAndWalMart(upc);
                            }
                            else
                            {
                                ProductUpc ucpProduct = new ProductUpc()
                                {
                                    Id = i,
                                    Upc = upc,

                                    ProductTitle = obj != null ? obj.ProductName : ""
                                };
                                if (!string.IsNullOrEmpty(ucpProduct.ProductTitle))
                                    list.Add(ucpProduct);


                                ///
                                SaveNewEggAndWalMart(upc);
                            }
                        }
                    }
                    catch (Exception e)
                    {

                        //return partialview("_upcslistmapping",upcs);
                    }
                    i++;
                }
            }
            return list;

        }



        class MyProxy
        {
            public string ip { get; set; }
        }
        public class TimedWebClient : WebClient
        {
            // Timeout in milliseconds, default = 600,000 msec
            public int Timeout { get; set; }

            public TimedWebClient()
            {
                this.Timeout = 600000;
            }

            protected override WebRequest GetWebRequest(Uri address)
            {
                var objWebRequest = base.GetWebRequest(address);
                objWebRequest.Timeout = this.Timeout;
                return objWebRequest;
            }
        }
        List<ScrappedProductDetail> GetScrappedListOfProducts(string upc, int scrapingMod = 1, string orderPrices = "")
        {
            try
            {
                string key = "c2f1512745b1ea789c1048dc927484f9";
                //string key = "57cf05b11e86e7d42096bcd371a2a639";
                //string source = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&rt=nc&LH_BIN=1&LH_Sold=1&_ipg=400&rt=nc&_stpos=61701&_sadis=500&_fspt=1";
                string source = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&rt=nc&LH_BIN=1&LH_Sold=1&_ipg=400&rt=nc&_stpos=61701&_fspt=1";
                string sourceListing = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&LH_PrefLoc=1&_ipg=400&LH_All=1";
                string Url = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={source}";
                string listingUrl = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={sourceListing}";
                string str = new TimedWebClient { Timeout = 90000 }.DownloadString(scrapingMod == 1 ? Url : listingUrl);
                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(str);
                var resultsCount = doc.DocumentNode.SelectNodes("//h1[@class=\"srp-controls__count-heading\"]");
                List<ScrappedProductDetail> list = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();
                List<ScrappedProductDetailListing> list_listing = new List<ScrappedProductDetailListing>();
                List<ScrappedProductDetailListing> listFiltered_listing = new List<ScrappedProductDetailListing>();
                HtmlNode totalCount = null;
                foreach (var node in resultsCount)
                {
                    totalCount = node.SelectSingleNode(".//span[@class='BOLD']"); //That will get the first <h2> node
                    break;
                }

                var resultStringTotal = string.Join("", totalCount.InnerText.ToCharArray().Where(Char.IsDigit));
                int totalProductsCount = int.Parse(resultStringTotal);
                //int totalProductsCount = int.Parse(totalCount.InnerText.Replace(",", ""));
                int i = 1;
                while (totalProductsCount > 0)
                {
                    string _source = $"{source}&_pgn=" + i;
                    Url = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={_source}";
                    string _sourceListing = $"{sourceListing}&_pgn=" + i;
                    listingUrl = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={_sourceListing}";
                    str = new TimedWebClient { Timeout = 90000 }.DownloadString(scrapingMod == 1 ? Url : listingUrl);
                    doc = new HtmlDocument();
                    doc.LoadHtml(str);
                    var productsList = doc.DocumentNode.SelectNodes("//li[contains(@class,'s-item s-item__pl-on-bottom') or contains(@class,'s-item__etrs-text') or contains(@class,'s-item s-item__pl-on-bottom s-item__before-answer')]");
                    if (productsList == null)
                    {
                        return new List<ScrappedProductDetail>();
                    }
                    else
                    {
                        foreach (var item in productsList)
                        {
                            var heading = item.SelectSingleNode(".//a[@class='s-item__link']");
                            var headingLink = item.SelectSingleNode(".//a[@class='s-item__link']");
                            var imageLink = item.SelectSingleNode(".//img[@class='s-item__image-img']");
                            var price = item.SelectSingleNode(".//span[@class='s-item__price']");
                            var shippingPrice = item.SelectSingleNode(".//span[@class='s-item__shipping s-item__logisticsCost']");
                            var condition = item.SelectSingleNode(".//span[@class='SECONDARY_INFO']");
                            var soldDate = item.SelectSingleNode(".//span[@class='POSITIVE']");
                            var sellerStatus = item.SelectSingleNode(".//span[@class='s-item__etrs']");
                            var sponsored_data = item.SelectNodes(".//div[@class='s-item__detail s-item__detail--primary']");
                            var sponsored = item.SelectSingleNode(".//div[@class='s-item__detail s-item__detail--primary']");
                            //foreach (var sp in sponsored_data)
                            //{
                            //    sponsored = sp;
                            //}
                            if (scrapingMod == 1)
                            {
                                ScrappedProductDetail detail = new ScrappedProductDetail()
                                {
                                    Upc = upc,
                                    Title = heading != null ? heading.InnerText.Replace("Opens in a new window or tab", "") : "", // to replace the specific text with blank : "",
                                    TitleLink = headingLink != null ? headingLink.GetAttributeValue("href", null) + "," + source + "," + sourceListing : "",
                                    ImageLink = imageLink != null ? imageLink.GetAttributeValue("src", null) : "",
                                    Price = price != null ? price.InnerText : "",
                                    ShippingPrice = shippingPrice != null ? shippingPrice.InnerText.Split(' ')[0] : "",
                                    Condition = condition != null ? condition.InnerText : "",
                                    SoldDate = soldDate != null ? soldDate.InnerText : "",
                                    SellerStatus = sellerStatus != null ? sellerStatus.InnerText : "",
                                    UpdatedDateTime = DateTime.Now.ToString(),
                                    ScrapppedDateTime = DateTime.Now.ToString(),
                                };
                                if (detail.SellerStatus.Contains("Top"))
                                {
                                    detail.SellerStatus = "Top Rated Seller";
                                }
                                if (detail.ShippingPrice != "Free" && detail.ShippingPrice != "Shipping" && detail.ShippingPrice != "" && !detail.Price.Contains("to"))
                                {
                                    double totalPrice = double.Parse(detail.Price.Substring(1, detail.Price.Length - 2)) + double.Parse(detail.ShippingPrice.Substring(2, detail.ShippingPrice.Length - 2));
                                    detail.TotalPrice = '$' + String.Format("{0:0.00}", totalPrice);
                                }
                                else
                                {
                                    if (!detail.Price.Contains("to"))
                                    {
                                        detail.TotalPrice = detail.Price;
                                    }
                                    else
                                    {
                                        int zeroprice = 0;
                                        detail.TotalPrice = '$' + String.Format("{0:0.00}", zeroprice);
                                    }
                                }
                                //if (!string.IsNullOrEmpty(detail.SoldDate))
                                //{
                                //dbContext.ScrappedProductDetail.Add(detail);
                                //dbContext.SaveChanges();
                                // if (!sponsored.InnerText.Contains("Sponsored"))
                                // {
                                list.Add(detail);
                                //}
                                //}

                            }
                            else
                            {
                                ScrappedProductDetailListing detail = new ScrappedProductDetailListing()
                                {
                                    Upc = upc,
                                    Title = heading != null ? heading.InnerText.Replace("Opens in a new window or tab", "") : "", // to replace the specific text with blank : "",
                                    TitleLink = headingLink != null ? headingLink.GetAttributeValue("href", null) + "," + source + "," + listingUrl : "",
                                    ImageLink = imageLink != null ? imageLink.GetAttributeValue("src", null) : "",
                                    Price = price != null ? price.InnerText : "",
                                    ShippingPrice = shippingPrice != null ? shippingPrice.InnerText.Split(' ')[0] : "",
                                    Condition = condition != null ? condition.InnerText : "",
                                    SoldDate = soldDate != null ? soldDate.InnerText : "",
                                    SellerStatus = sellerStatus != null ? sellerStatus.InnerText : "",
                                    UpdatedDateTime = DateTime.Now.ToString(),
                                    ScrappedDateTime = DateTime.Now.ToString(),

                                };
                                if (detail.SellerStatus.Contains("Top"))
                                {
                                    detail.SellerStatus = "Top Rated Seller";
                                }
                                if (detail.ShippingPrice != "Free" && detail.ShippingPrice != "Shipping" && detail.ShippingPrice != "" && !detail.Price.Contains("to"))
                                {
                                    double totalPrice = double.Parse(detail.Price.Substring(1, detail.Price.Length - 2)) + double.Parse(detail.ShippingPrice.Substring(2, detail.ShippingPrice.Length - 2));
                                    detail.TotalPrice = '$' + String.Format("{0:0.00}", totalPrice);
                                }
                                else
                                {
                                    //if (!detail.Price.Contains("to"))
                                    detail.TotalPrice = detail.Price;
                                }
                                //if (!string.IsNullOrEmpty(detail.SoldDate))
                                //{
                                //dbContext.ScrappedProductDetail.Add(detail);
                                //dbContext.SaveChanges();
                                list_listing.Add(detail);
                                //}

                            }

                        }
                    }

                    totalProductsCount = totalProductsCount - 60;
                    i++;
                }
                if (scrapingMod == 1)
                {
                    List<ScrappedProductDetail> list_DB = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc && !string.IsNullOrEmpty(x.SoldDate)).ToList();
                    list.RemoveAt(0);
                    if (list_DB != null && list_DB.Count > 0)
                    {
                        DateTime maxDate = list_DB.Max(i => DateTime.Parse(i.SoldDate.Split("Sold")[1].Trim()));
                        foreach (var item in list)
                        {
                            if (!string.IsNullOrEmpty(item.SoldDate))
                            {
                                DateTime myDate = DateTime.Parse(item.SoldDate.Split("Sold")[1].Trim());
                                if (myDate > maxDate)
                                {
                                    item.ScrapppedDateTime = DateTime.Now.ToString();
                                    dbContext.ScrappedProductDetail.Add(item);
                                    dbContext.SaveChanges();
                                }
                            }
                            //else
                            //{

                            //    dbContext.ScrappedProductDetail.Add(item);
                            //    dbContext.SaveChanges();
                            //}
                            listFiltered.Add(item);
                        }
                    }
                    else
                    {
                        foreach (var item in list)
                        {
                            item.ScrapppedDateTime = DateTime.Now.ToString();
                            dbContext.ScrappedProductDetail.Add(item);
                            dbContext.SaveChanges();
                            listFiltered.Add(item);
                        }
                    }
                }
                else
                {
                    List<ScrappedProductDetailListing> list_DB = dbContext.ScrappedProductDetailListing.Where(x => x.Upc == upc).ToList();
                    list_listing.RemoveAt(0);
                    if (list_DB != null && list_DB.Count > 0)
                    {
                        foreach (var item in list_listing)
                        {
                            if (!string.IsNullOrEmpty(item.SoldDate))
                            {
                                DateTime myDate = DateTime.Parse(item.SoldDate.Split("Sold")[1].Trim());
                                DateTime maxDate = list_DB.Max(i => DateTime.Parse(i.SoldDate.Split("Sold")[1].Trim()));

                                if (myDate > maxDate)
                                {
                                    item.ScrappedDateTime = DateTime.Now.ToString();
                                    dbContext.ScrappedProductDetailListing.Add(item);
                                    dbContext.SaveChanges();
                                }
                            }
                            //else
                            //{

                            //    dbContext.ScrappedProductDetailListing.Add(item);
                            //    dbContext.SaveChanges();
                            //}
                            listFiltered_listing.Add(item);
                        }
                    }
                    else
                    {
                        foreach (var item in list_listing)
                        {
                            item.UpdatedDateTime = DateTime.Now.ToString();
                            dbContext.ScrappedProductDetailListing.Add(item);
                            dbContext.SaveChanges();
                            listFiltered_listing.Add(item);
                        }
                    }
                }

                ApiLogs("WebScrapping/GetScrappedListOfProducts", "Success GetScrappedListOfProducts", true);
                if (scrapingMod == 1)
                {
                    listFiltered = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();
                    foreach (var item in listFiltered)
                    {
                        item.ScrapppedDateTime = DateTime.Now.ToString();
                        dbContext.SaveChanges();
                        break;
                    }
                    return listFiltered;
                }
                else
                {
                    var listing = dbContext.ScrappedProductDetailListing.Where(x => x.Upc == upc).ToList();
                    foreach (var item in listing)
                    {
                        item.ScrappedDateTime = DateTime.Now.ToString();
                        dbContext.SaveChanges();
                        break;
                    }
                    listFiltered = listing.Select(x => new ScrappedProductDetail
                    {
                        Id = x.Id,
                        Title = x.Title,
                        TitleLink = x.TitleLink,
                        ImageLink = x.ImageLink,
                        Upc = x.Upc,
                        Price = x.Price,
                        ShippingPrice = x.ShippingPrice,
                        TotalPrice = x.TotalPrice,
                        Condition = x.Condition,
                        Location = x.Location,
                        ProductReviewsCount = x.ProductReviewsCount,
                        SoldDate = x.SoldDate,
                        UpdatedDateTime = x.UpdatedDateTime,
                        SellerStatus = x.SellerStatus,
                        ScheduleInterval = x.ScheduleInterval,
                        ScrapppedDateTime = x.ScrappedDateTime
                    }).ToList();

                    return listFiltered;
                }
            }
            catch (Exception e)
            {
                ApiLogs("WebScrapping/GetScrappedListOfProducts", e.Message, false);
                return new List<ScrappedProductDetail>();
            }
        }

        [HttpGet]
        public IActionResult CalculateMarketStaticsMinMaxAver(string upc, bool outliersShouldApply = false, bool showExcluded = false, string condition = "All", int? selectedSelect = null, int scrapingMod = 1, string startDate = null, string endDate = null, double LowerBound = 50, double UpperBound = 50, bool WithShipping = true)
        {
            MarketStatics market = new MarketStatics();
            ViewBag.LowerBound = LowerBound;
            ViewBag.UpperBound = UpperBound;
            var maxMarketLow = 0.00;
            var maxMarketHigh = 0.00;
            var categsires = new CategorySpecifics();
            try
            {
                var productsList = new List<ScrappedProductDetail>();
                var NewproductsList = new List<ScrappedProductDetail>();

                if (scrapingMod == 1)
                {
                    //productsList = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc && !x.TotalPrice.Contains("to")).ToList();
                    productsList = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();
                    var productsList12 = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();

                    ///baker
                    UPCScrapedData obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                    categsires = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == obj.CategoryID).FirstOrDefault();
                    var listofnegativewordsgeneral = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == "general").ToList();
                    var listofnegativewordscategory = new List<NegativeWordScrapData>();
                    if (categsires == null)
                    {
                        listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == obj.Category).ToList();
                    }
                    else
                    {
                        listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == categsires.InternalCategory).ToList();
                    }



                    foreach (var negwordg in listofnegativewordsgeneral)
                    {
                        var negtive = negwordg.NegativeWord.ToLower();

                        foreach (var item in productsList.ToList())
                        {
                            var ok = item.Title.ToLower().Contains(negtive);
                            if (ok)
                            {
                                productsList.Remove(item);

                            }
                        }
                    }

                    foreach (var negwordgi in listofnegativewordscategory)
                    {
                        var negtolower = negwordgi.NegativeWord.ToLower();

                        foreach (var item in productsList.ToList())
                        {
                            var ok = item.Title.ToLower().Contains(negtolower);
                            if (ok)
                            {
                                productsList.Remove(item);

                            }
                        }
                    }
                    if (!(productsList.Count > 0))
                    {
                        productsList = productsList12;
                    }

                    ///baker
                }
                else
                {
                    productsList = dbContext.ScrappedProductDetailListing.Where(x => x.Upc == upc).Select(x => new ScrappedProductDetail
                    {
                        Id = x.Id,
                        Title = x.Title,
                        TitleLink = x.TitleLink,
                        ImageLink = x.ImageLink,
                        Upc = x.Upc,
                        Price = x.Price,
                        ShippingPrice = x.ShippingPrice,
                        TotalPrice = x.TotalPrice,
                        Condition = x.Condition,
                        Location = x.Location,
                        ProductReviewsCount = x.ProductReviewsCount,
                        SoldDate = x.SoldDate,
                        UpdatedDateTime = x.UpdatedDateTime,
                        SellerStatus = x.SellerStatus,
                        ScheduleInterval = x.ScheduleInterval,
                        ScrapppedDateTime = x.ScrappedDateTime
                    }).ToList();
                }
                var productsListAll = new List<ScrappedProductDetail>();

                if (scrapingMod == 1)
                {
                    productsListAll = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();
                    var productsListAll12 = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();


                    ///baker
                    UPCScrapedData obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                    categsires = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == obj.CategoryID).FirstOrDefault();
                    var listofnegativewordsgeneral = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == "general").ToList();
                    var listofnegativewordscategory = new List<NegativeWordScrapData>();
                    if (categsires == null)
                    {
                        listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == obj.Category).ToList();
                    }
                    else
                    {
                        listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == categsires.InternalCategory).ToList();
                    }



                    foreach (var negwordg in listofnegativewordsgeneral)
                    {
                        var negtive = negwordg.NegativeWord.ToLower();

                        foreach (var item in productsListAll.ToList())
                        {
                            var ok = item.Title.ToLower().Contains(negtive);
                            if (ok)
                            {
                                productsListAll.Remove(item);

                            }
                        }
                    }

                    foreach (var negwordgi in listofnegativewordscategory)
                    {
                        var negtolower = negwordgi.NegativeWord.ToLower();

                        foreach (var item in productsListAll.ToList())
                        {
                            var ok = item.Title.ToLower().Contains(negtolower);
                            if (ok)
                            {
                                productsListAll.Remove(item);

                            }
                        }
                    }
                    if (!(productsListAll.Count > 0))
                    {
                        productsListAll = productsListAll12;
                    }

                    ///baker



                    if (startDate != null && endDate != null)
                    {
                        productsList = productsList.Where(x => x.SoldDate.Contains("Sold")).ToList();
                        productsListAll = productsListAll.Where(x => x.SoldDate.Contains("Sold")).ToList();
                        productsList = productsList.Where(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) >= DateTime.Parse(startDate) && DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) <= DateTime.Parse(endDate)).ToList();
                        productsListAll = productsListAll.Where(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) >= DateTime.Parse(startDate) && DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) <= DateTime.Parse(endDate)).ToList();
                    }
                }
                else
                {
                    productsListAll = dbContext.ScrappedProductDetailListing.Where(x => x.Upc == upc).Select(x => new ScrappedProductDetail
                    {
                        Id = x.Id,
                        Title = x.Title,
                        TitleLink = x.TitleLink,
                        ImageLink = x.ImageLink,
                        Upc = x.Upc,
                        Price = x.Price,
                        ShippingPrice = x.ShippingPrice,
                        TotalPrice = x.TotalPrice,
                        Condition = x.Condition,
                        Location = x.Location,
                        ProductReviewsCount = x.ProductReviewsCount,
                        SoldDate = x.SoldDate,
                        UpdatedDateTime = x.UpdatedDateTime,
                        SellerStatus = x.SellerStatus,
                        ScheduleInterval = x.ScheduleInterval,
                        ScrapppedDateTime = x.ScrappedDateTime
                    }).ToList();
                }

                List<ScrappedProductDetail> productsListVaildTotalPrices = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> productsListVaildShippingPrices = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> _new, _used, brandNew, openBox, refurbished, preowned, parts, newOther = new List<ScrappedProductDetail>();
                bool isConditionFilterApplied = false;
                var sku = dbContext.Logs.Where(x => x.UPC == upc).ToList();
                string ebayURL = "";
                if (sku != null && sku.Count > 0)
                {
                    foreach (var item in sku)
                    {
                        var Result = dbContext.EF_Active_Listings.Where(x => x.SKU == item.SKU).Select(x => x.eBayUrl).FirstOrDefault();
                        if (Result != null)
                        {
                            ebayURL = Result;
                            break;
                        }
                    }

                }
                if (!string.IsNullOrEmpty(condition))
                {
                    if (selectedSelect == 2)
                    {
                        //if (condition == "All")
                        //{
                        productsList = productsList.Where(x => x.Upc == upc).ToList();
                        //}
                        //else
                        //{
                        //    isConditionFilterApplied = true;
                        //    productsList = ApplyConditionalFilter(productsList, condition, upc);
                        //}
                    }
                    else
                    {
                        //if (condition == "All" || condition == "All2")
                        //{
                        productsList = productsList.Where(x => x.Upc == upc).ToList();
                        //}
                        //else
                        //{
                        //    isConditionFilterApplied = true;

                        //    if (condition == "New")
                        //    {
                        //        productsList = productsList.Where(x => (x.Condition == "Brand New" || x.Condition == "Open Box" || x.Condition == "New (Other)") && x.Upc == upc).ToList();
                        //    }
                        //    else if (condition == "Used")
                        //    {
                        //        productsList = productsList.Where(x => (x.Condition != "Brand New" && x.Condition != "Open Box" && x.Condition != "New (Other)") && x.Upc == upc).ToList();
                        //    }
                        //    else
                        //    {
                        //        productsList = productsList.Where(x => x.Condition == condition && x.Upc == upc).ToList();
                        //    }
                        //}

                    }
                }

                if (outliersShouldApply)
                {
                    productsList = ApplyOutlier(productsList, LowerBound, UpperBound, showExcluded, WithShipping);
                    //baker
                    if (productsList.Count == 0)
                    {
                        ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                        TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                    }
                    else
                    {
                        ViewBag.ShowExcluded = "";
                        TempData["ShowExcluded"] = "";
                    }
                    //baker
                }
                else
                {
                    var NewList = NotApplyOutliers(productsList, LowerBound, UpperBound, showExcluded, WithShipping);
                }
                if (condition == "New")
                {
                    productsList = productsList.Where(x => (x.Condition == "Brand New" || x.Condition == "New") && x.Upc == upc).ToList();
                }
                else if (condition == "Used")
                {
                    productsList = productsList.Where(x => (x.Condition != "Brand New" && x.Condition != "New") && x.Upc == upc).ToList();
                }
                else if (condition == "All" || condition == "All2")
                {
                    productsList = productsList.Where(x => x.Upc == upc).ToList();
                }
                else
                {
                    productsList = productsList.Where(x => x.Condition == condition && x.Upc == upc).ToList();
                }
                if (productsList.Count > 0)
                {
                    if (WithShipping)
                    {
                        maxMarketLow = Math.Round(productsList.Min(x => Convert.ToDouble(x.TotalPrice.Replace("$", ""))), 2);
                        maxMarketHigh = Math.Round(productsList.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                    }
                    else
                    {
                        maxMarketLow = Math.Round(productsList.Min(x => Convert.ToDouble(x.Price.Replace("$", ""))), 2);
                        maxMarketHigh = Math.Round(productsList.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    }

                    foreach (var item in productsList)
                    {

                        if (scrapingMod == 1)
                        {
                            if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to") && !string.IsNullOrEmpty(item.SoldDate))
                            {
                                productsListVaildTotalPrices.Add(item);
                            }
                        }
                        else
                        {
                            if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            {
                                productsListVaildTotalPrices.Add(item);
                            }
                        }

                    }
                    foreach (var item in productsList)
                    {
                        if (item.ShippingPrice.Contains('$'))
                        {
                            item.ShippingPrice = item.ShippingPrice.Remove(0, 1);
                            productsListVaildShippingPrices.Add(item);
                        }
                    }
                }
                //if (outliersShouldApply)
                //{
                //    NewproductsList = NotApplyOutlier(productsList, LowerBound, UpperBound, showExcluded);

                //}
                //else
                //{
                //    NewproductsList = NotApplyOutlier(productsList, LowerBound, UpperBound, showExcluded);
                //}
                //if (ChangeOutLierFilter == true)
                //{
                //    var lst = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc && !x.TotalPrice.Contains("to")).ToList();
                //    if (outliersShouldApply)
                //    {
                //        var lstResult = ApplyOutlier(lst, LowerBound, UpperBound, showExcluded);
                //        //var Result = NotApplyOutlier(lstResult, LowerBound, UpperBound, showExcluded);
                //    }
                //}
                //below code is for specidic filters
                List<string> errorcheckk = new List<string>();
                if (selectedSelect == 2)
                {

                    brandNew = productsListVaildTotalPrices.Where(x => (x.Condition == "Brand New" && x.Upc == upc)).ToList();
                    openBox = productsListVaildTotalPrices.Where(x => (x.Condition == "Open Box" && x.Upc == upc)).ToList();
                    refurbished = productsListVaildTotalPrices.Where(x => (x.Condition == "Refurbished" && x.Upc == upc)).ToList();
                    preowned = productsListVaildTotalPrices.Where(x => (x.Condition == "Pre-Owned" && x.Upc == upc)).ToList();
                    parts = productsListVaildTotalPrices.Where(x => (x.Condition == "Parts Only" && x.Upc == upc)).ToList();
                    newOther = productsListVaildTotalPrices.Where(x => (x.Condition == "New (Other)" && x.Upc == upc)).ToList();
                    newOther = productsListVaildTotalPrices.Where(x => (x.Condition == "New" && x.Upc == upc)).ToList();
                    newOther = productsListVaildTotalPrices.Where(x => (x.Condition == "Used" && x.Upc == upc)).ToList();
                    market.HigherPrice_New = brandNew.Count > 0 ? brandNew.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_New = brandNew.Count > 0 ? brandNew.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_New = ((double.Parse(market.HigherPrice_New.Split("$")[1]) + double.Parse(market.LowerPrice_New.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_New = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_New));
                    market.HigherPrice_NewOther = newOther.Count > 0 ? newOther.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_NewOther = newOther.Count > 0 ? newOther.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_NewOther = ((double.Parse(market.HigherPrice_NewOther.Split("$")[1]) + double.Parse(market.LowerPrice_NewOther.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_NewOther = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_NewOther));
                    market.HigherPrice_OpenBox = openBox.Count > 0 ? openBox.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_OpenBox = openBox.Count > 0 ? openBox.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_OpenBox = ((double.Parse(market.HigherPrice_OpenBox.Split("$")[1]) + double.Parse(market.HigherPrice_OpenBox.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_OpenBox = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_OpenBox));
                    market.HigherPrice_Refurbished = refurbished.Count > 0 ? refurbished.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_Refurbished = refurbished.Count > 0 ? refurbished.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_Refurbished = ((double.Parse(market.HigherPrice_Refurbished.Split("$")[1]) + double.Parse(market.LowerPrice_Refurbished.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_Refurbished = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Refurbished));
                    market.HigherPrice_Used = preowned.Count > 0 ? preowned.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_Used = preowned.Count > 0 ? preowned.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_Used = ((double.Parse(market.HigherPrice_Used.Split("$")[1]) + double.Parse(market.LowerPrice_Used.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_Used = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Used));
                    market.HigherPrice_Parts = parts.Count > 0 ? parts.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_Parts = parts.Count > 0 ? parts.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_Parts = ((double.Parse(market.HigherPrice_Parts.Split("$")[1]) + double.Parse(market.LowerPrice_Parts.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_Parts = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Parts));


                    if (isConditionFilterApplied)
                    {
                        productsListVaildTotalPrices = new List<ScrappedProductDetail>();
                    }
                    market.HigherPrice_All = productsListVaildTotalPrices.Count > 0 ? productsListVaildTotalPrices.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_All = productsListVaildTotalPrices.Count > 0 ? productsListVaildTotalPrices.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    //market.PriceAverage_All = ((double.Parse(market.HigherPrice_All.Split("$")[1]) + double.Parse(market.LowerPrice_All.Split("$")[1])) / 2).ToString();
                    //market.PriceAverage_All = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_All));
                    market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverage);
                    if (condition != "All" && condition != "All2")
                    {
                        if (condition == "New")
                        {

                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageNew);

                        }
                        if (condition == "Used")
                        {

                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageUsed);

                        }
                        if (condition == "New (Other)")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageNewOther);

                        }
                        if (condition == "Brand New")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageBrandNew);

                        }
                        if (condition == "Pre-Owned")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAveragePreOwned);

                        }

                        if (condition == "Refurbished")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageRefurbished);
                        }

                        if (condition == "Open Box")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageOpenBox);

                        }
                        if (condition == "Parts Only")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAveragePart);

                        }
                    }
                    market.HigherPrice_Shipping_All = productsListVaildShippingPrices.Count > 0 ? productsListVaildShippingPrices.OrderByDescending(x => double.Parse(x.ShippingPrice.Substring(1, x.ShippingPrice.Length - 1))).FirstOrDefault().ShippingPrice : "$0.00";
                    market.LowerPrice_Shipping_All = productsListVaildShippingPrices.Count > 0 ? productsListVaildShippingPrices.OrderBy(x => double.Parse(x.ShippingPrice.Substring(1, x.ShippingPrice.Length - 1))).FirstOrDefault().ShippingPrice : "$0.00";
                    market.PriceAverage_Shipping_All = ((double.Parse(market.HigherPrice_Shipping_All.Split("$")[1]) + double.Parse(market.LowerPrice_Shipping_All.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_Shipping_All = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Shipping_All));
                    market.TotalCount = NewproductsList.Count.ToString();
                    market.Source = NewproductsList[0].TitleLink.Contains(',') ? NewproductsList[0].TitleLink.Split(',')[1] : "";
                    market.ListingUrl = NewproductsList[0].TitleLink.Contains(',') ? NewproductsList[0].TitleLink.Split(',')[2] : "";
                    market.ActiveListing = ebayURL;
                    market.LastScrappedDate = NewproductsList[0].ScrapppedDateTime;
                    if (categsires != null)
                    {
                        market.EbayCategoty = categsires.EbayCategoryPath;
                        market.InternalCategory = categsires.InternalCategory;
                    }
                    else
                    {
                        market.EbayCategoty = "";
                        market.InternalCategory = "";
                    }
                    return Json(new { data = market });

                }
                else
                {
                    market.HigherPrice_NewOther = "$0.00";
                    market.LowerPrice_NewOther = "$0.00";
                    market.PriceAverage_NewOther = "$0.00";
                    market.PriceAverage_NewOther = "$0.00";
                    market.HigherPrice_OpenBox = "$0.00";
                    market.LowerPrice_OpenBox = "$0.00";
                    market.PriceAverage_OpenBox = "$0.00";
                    market.HigherPrice_Refurbished = "$0.00";
                    market.LowerPrice_Refurbished = "$0.00";
                    market.PriceAverage_Refurbished = "$0.00";

                    //market.PriceAverage_Used = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Used));
                    market.HigherPrice_Parts = "$0.00";
                    market.LowerPrice_Parts = "$0.00";
                    market.PriceAverage_Parts = "$0.00";
                    market.PriceAverage_Parts = "$0.00";
                    //_new = productsListVaildTotalPrices.Where(x => (x.Condition == "Brand New" || x.Condition == "Open Box" || x.Condition == "New (Other)") && x.Upc == upc).ToList();
                    //_used = productsListVaildTotalPrices.Where(x => (x.Condition != "Brand New" && x.Condition != "Open Box" && x.Condition != "New (Other)")).ToList();
                    //_new = productsListVaildTotalPrices.Where(x => x.Condition == "New" && x.Upc == upc).ToList();
                    //_used = productsListVaildTotalPrices.Where(x => x.Condition == "Used" ).ToList();
                    if (condition == "All" || condition == "Used" || condition == "New")
                    {
                        //_new = productsListVaildTotalPrices.Where(x => (x.Condition == "Brand New" || x.Condition == "Open Box" || x.Condition == "New (Other)") && x.Upc == upc).ToList();
                        //_used = productsListVaildTotalPrices.Where(x => (x.Condition != "Brand New" && x.Condition != "Open Box" && x.Condition != "New (Other)")).ToList();
                        _new = productsListVaildTotalPrices.Where(x => (x.Condition == "New" || x.Condition == "Brand New") && x.Upc == upc).ToList();
                        _used = productsListVaildTotalPrices.Where(x => (x.Condition != "New" && x.Condition != "Brand New")).ToList();

                        if (outliersShouldApply || _new.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(_new, LowerBound, UpperBound, showExcluded, "New", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "";
                                TempData["ShowExcluded"] = "";
                            }
                            //baker
                        }
                        if (outliersShouldApply || _used.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(_used, LowerBound, UpperBound, showExcluded, "Used", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "";
                                TempData["ShowExcluded"] = "";
                            }
                            //baker
                        }
                        if (_new.Count > 0)
                        {
                            market.PriceAverage_New = '$' + priceAverageNew.ToString();
                            market.HigherPrice_New = '$' + priceUpperBoundNew.ToString();
                            market.LowerPrice_New = '$' + priceLowerBoundNew.ToString();
                        }
                        else
                        {
                            market.PriceAverage_New = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_New = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_New = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (_used.Count > 0)
                        {
                            market.PriceAverage_Used = '$' + priceAverageUsed.ToString();
                            market.HigherPrice_Used = '$' + priceUpperBoundUsed.ToString();
                            market.LowerPrice_Used = '$' + priceLowerBoundUsed.ToString();
                        }
                        else
                        {
                            market.PriceAverage_Used = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_Used = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_Used = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        market.maxMarketLow = maxMarketLow.ToString();
                        market.maxMarketHigh = maxMarketHigh.ToString();
                    }
                    else
                    {


                        preowned = productsListVaildTotalPrices.Where(x => x.Condition == "Pre-Owned").ToList();
                        brandNew = productsListVaildTotalPrices.Where(x => x.Condition == "Brand New").ToList();
                        newOther = productsListVaildTotalPrices.Where(x => x.Condition == "New (Other)").ToList();
                        refurbished = productsListVaildTotalPrices.Where(x => x.Condition == "Refurbished").ToList();
                        openBox = productsListVaildTotalPrices.Where(x => x.Condition == "Open Box").ToList();
                        parts = productsListVaildTotalPrices.Where(x => x.Condition == "Parts Only").ToList();

                        if (outliersShouldApply || parts.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(parts, LowerBound, UpperBound, showExcluded, "Parts Only", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                                errorcheckk.Add("Parts Only");
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "";
                                TempData["ShowExcluded"] = "";
                            }
                            //baker
                        }


                        if (outliersShouldApply || preowned.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(preowned, LowerBound, UpperBound, showExcluded, "Pre-Owned", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                                errorcheckk.Add("Pre-Owned");
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "";
                                TempData["ShowExcluded"] = "";
                            }
                            //baker
                        }
                        if (outliersShouldApply || brandNew.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(brandNew, LowerBound, UpperBound, showExcluded, "Brand New", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                                errorcheckk.Add("Brand New");
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "";
                                TempData["ShowExcluded"] = "";
                            }
                            //baker
                        }
                        if (outliersShouldApply || newOther.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(newOther, LowerBound, UpperBound, showExcluded, "New (Other)", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                                errorcheckk.Add("New (Other)");
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "";
                                TempData["ShowExcluded"] = "";
                            }
                            //baker
                        }
                        if (outliersShouldApply || refurbished.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(refurbished, LowerBound, UpperBound, showExcluded, "Refurbished", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                                errorcheckk.Add("Refurbished");
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "";
                                TempData["ShowExcluded"] = "";
                            }
                            //baker
                        }
                        if (outliersShouldApply || openBox.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(openBox, LowerBound, UpperBound, showExcluded, "Open Box", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                                errorcheckk.Add("Open Box");
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "";
                                TempData["ShowExcluded"] = "";
                            }
                            //baker
                        }

                        //market.PriceAverage_New = ((double.Parse(market.HigherPrice_New.Split("$")[1]) + double.Parse(market.LowerPrice_New.Split("$")[1])) / 2).ToString();

                        if (preowned.Count > 0)
                        {
                            market.PriceAverage_PreOwned = '$' + priceAveragePreOwned.ToString();
                            market.HigherPrice_PreOwned = '$' + priceUpperBoundPreOwned.ToString();
                            market.LowerPrice_PreOwned = '$' + priceLowerBoundPreOwned.ToString();
                        }
                        else
                        {
                            market.PriceAverage_PreOwned = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_PreOwned = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_PreOwned = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (refurbished.Count > 0)
                        {
                            market.PriceAverage_Refurbished = '$' + priceAverageRefurbished.ToString();
                            market.HigherPrice_Refurbished = '$' + priceUpperBoundRefurbished.ToString();
                            market.LowerPrice_Refurbished = '$' + priceLowerBoundRefurbished.ToString();
                        }
                        else
                        {
                            market.PriceAverage_Refurbished = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_Refurbished = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_Refurbished = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (openBox.Count > 0)
                        {
                            market.PriceAverage_OpenBox = '$' + priceAverageOpenBox.ToString();
                            market.HigherPrice_OpenBox = '$' + priceUpperBoundOpenBox.ToString();
                            market.LowerPrice_OpenBox = '$' + priceLowerBoundOpenBox.ToString();
                        }
                        else
                        {
                            market.PriceAverage_OpenBox = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_OpenBox = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_OpenBox = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (brandNew.Count > 0)
                        {
                            market.PriceAverage_BrandNew = '$' + priceAverageBrandNew.ToString();
                            market.HigherPrice_BrandNew = '$' + priceUpperBoundBrandNew.ToString();
                            market.LowerPrice_BrandNew = '$' + priceLowerBoundBrandNew.ToString();
                        }
                        else
                        {
                            market.PriceAverage_BrandNew = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_BrandNew = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_BrandNew = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (newOther.Count > 0)
                        {
                            market.PriceAverage_NewOther = '$' + priceAverageNewOther.ToString();
                            market.HigherPrice_NewOther = '$' + priceUpperBoundNewOther.ToString();
                            market.LowerPrice_NewOther = '$' + priceLowerBoundNewOther.ToString();
                        }
                        else
                        {
                            market.PriceAverage_NewOther = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_NewOther = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_NewOther = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (parts.Count > 0)
                        {
                            market.PriceAverage_Parts = '$' + priceAveragePart.ToString();
                            market.HigherPrice_Parts = '$' + priceUpperBoundPart.ToString();
                            market.LowerPrice_Parts = '$' + priceLowerBoundPart.ToString();
                        }
                        else
                        {
                            market.PriceAverage_Parts = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_Parts = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_Parts = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        market.maxMarketLow = maxMarketLow.ToString();
                        market.maxMarketHigh = maxMarketHigh.ToString();
                        if (showExcluded == true || condition != "All2")
                        {
                            errorcheckk.Clear();
                        }
                        else
                        {
                            if (errorcheckk.Count > 0)
                            {
                                ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                            }
                        }
                    }

                    if (isConditionFilterApplied)
                    {
                        productsListVaildTotalPrices = new List<ScrappedProductDetail>();
                    }
                    market.HigherPrice_All = '$' + priceUpperBound.ToString();
                    market.LowerPrice_All = '$' + priceLowerBound.ToString();
                    //market.PriceAverage_All = ((double.Parse(market.HigherPrice_All.Split("$")[1]) + double.Parse(market.LowerPrice_All.Split("$")[1])) / 2).ToString();
                    //market.PriceAverage_All = '$' + priceAverage.ToString();
                    market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverage);
                    if (condition != "All" && condition != "All2")
                    {
                        if (condition == "New")
                        {

                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageNew);

                        }
                        if (condition == "Used")
                        {

                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageUsed);

                        }
                        if (condition == "New (Other)")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageNewOther);

                        }
                        if (condition == "Brand New")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageBrandNew);

                        }
                        if (condition == "Pre-Owned")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAveragePreOwned);

                        }

                        if (condition == "Refurbished")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageRefurbished);
                        }

                        if (condition == "Open Box")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageOpenBox);

                        }
                        if (condition == "Parts Only")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAveragePart);

                        }
                    }

                    market.HigherPrice_Shipping_All = productsListVaildShippingPrices.Count > 0 ? productsListVaildShippingPrices.OrderByDescending(x => double.Parse(x.ShippingPrice.Substring(1, x.ShippingPrice.Length - 1))).FirstOrDefault().ShippingPrice : "$0.00";
                    market.LowerPrice_Shipping_All = productsListVaildShippingPrices.Count > 0 ? productsListVaildShippingPrices.OrderBy(x => double.Parse(x.ShippingPrice.Substring(1, x.ShippingPrice.Length - 1))).FirstOrDefault().ShippingPrice : "$0.00";
                    market.PriceAverage_Shipping_All = ((double.Parse(market.HigherPrice_Shipping_All.Split("$")[1]) + double.Parse(market.LowerPrice_Shipping_All.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_Shipping_All = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Shipping_All));
                    market.TotalCount = productsList.Count.ToString();
                    if (productsList.Count > 0)
                    {
                        market.Source = productsList[0].TitleLink.Contains(',') ? productsList[0].TitleLink.Split(',')[1] : "";
                        market.ListingUrl = productsList[0].TitleLink.Contains(',') ? productsList[0].TitleLink.Split(',')[2] : "";
                        market.LastScrappedDate = productsList[0].ScrapppedDateTime;
                    }
                    market.ActiveListing = ebayURL;
                    market.ConditionExclude = errorcheckk;

                    if (categsires != null)
                    {
                        market.EbayCategoty = categsires.EbayCategoryPath;
                        market.InternalCategory = categsires.InternalCategory;
                    }
                    else
                    {
                        market.EbayCategoty = "";
                        market.InternalCategory = "";
                    }
                    return Json(new { data = market });
                }
            }

            catch (Exception e)
            {
                return Json(new { data = market });
            }

        }

        List<ScrappedProductDetail> ApplyOutlier(List<ScrappedProductDetail> list, double LowerBound, double UpperBound, bool showExcluded = false, bool WithShipping = true)

        {
            try
            {
                var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = dbContext.Users_Settings.Where(c => c.UserId == UserId).FirstOrDefault();

                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> listExcluded = new List<ScrappedProductDetail>();

                double sum = 0;
                var Count = 0;
                if (WithShipping)
                {
                    foreach (var item in list)
                    {
                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            sum += double.Parse(item.TotalPrice.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    priceAverage = sum / list.Count;
                    priceAverage = Math.Round(priceAverage, 2);
                    Console.WriteLine(priceAverage);
                    //priceLowerBound = Math.Round(priceAverage - (priceAverage * LowerBound / 100), 2);
                    priceLowerBound = Math.Round(priceAverage - (priceAverage * result.OutlierLow / 100), 2);
                    //priceUpperBound = Math.Round(priceAverage + (priceAverage * UpperBound / 100), 2);
                    priceUpperBound = Math.Round(priceAverage + (priceAverage * result.OutlierHign / 100), 2);
                    foreach (var item in list)
                    {
                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                        {
                            if ((double.Parse(item.TotalPrice.Split('$')[1]) >= priceLowerBound && double.Parse(item.TotalPrice.Split('$')[1]) <= priceUpperBound))
                            {

                                listFiltered.Add(item);
                            }
                            else
                            {
                                listExcluded.Add(item);
                            }

                        }
                    }
                    //priceLowerBound = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                    //priceUpperBound = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                }
                else
                {
                    foreach (var item in list)
                    {
                        if (item.Price.Contains("$") && !item.Price.Contains("to"))
                            sum += double.Parse(item.Price.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    priceAverage = sum / list.Count;
                    priceAverage = Math.Round(priceAverage, 2);
                    //priceLowerBound = Math.Round(priceAverage - (priceAverage * LowerBound / 100), 2);
                    //priceUpperBound = Math.Round(priceAverage + (priceAverage * UpperBound / 100), 2);

                    priceLowerBound = Math.Round(priceAverage - (priceAverage * result.OutlierLow / 100), 2);

                    priceUpperBound = Math.Round(priceAverage + (priceAverage * result.OutlierHign / 100), 2);
                    foreach (var item in list)
                    {
                        if (item.Price.Contains("$") && !item.Price.Contains("to"))
                        {
                            if ((double.Parse(item.Price.Split('$')[1]) >= priceLowerBound && double.Parse(item.Price.Split('$')[1]) <= priceUpperBound))
                            {

                                listFiltered.Add(item);
                            }
                            else
                            {
                                listExcluded.Add(item);
                            }

                        }
                    }
                    //priceLowerBound = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    //priceUpperBound = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                }

                if (showExcluded)
                {
                    var afterfilteravg1 = listExcluded.Sum(x => double.Parse(x.TotalPrice.Split('$')[1]));
                    priceAverage = afterfilteravg1 / listExcluded.Count;
                    return listExcluded;
                }
                var afterfilteravg = listFiltered.Sum(x => double.Parse(x.TotalPrice.Split('$')[1]));
                priceAverage = afterfilteravg / listFiltered.Count;
                Console.WriteLine(priceAverage);
                return listFiltered;
            }
            catch (Exception e)
            {
                return new List<ScrappedProductDetail>();

            }
        }
        List<ScrappedProductDetail> NotApplyOutliers(List<ScrappedProductDetail> list, double LowerBound, double UpperBound, bool showExcluded = false, bool WithShipping = true)
        {
            try
            {
                var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = dbContext.Users_Settings.Where(c => c.UserId == UserId).FirstOrDefault();

                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> listExcluded = new List<ScrappedProductDetail>();

                double sum = 0;
                var Count = 0;
                if (WithShipping)
                {
                    foreach (var item in list)
                    {
                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            sum += double.Parse(item.TotalPrice.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    priceAverage = sum / list.Count;
                    priceAverage = Math.Round(priceAverage, 2);
                    priceLowerBound = Math.Round(priceAverage - (priceAverage * result.OutlierLow / 100), 2);
                    priceUpperBound = Math.Round(priceAverage + (priceAverage * result.OutlierHign / 100), 2);


                }
                else
                {
                    foreach (var item in list)
                    {
                        if (item.Price.Contains("$") && !item.Price.Contains("to"))
                            sum += double.Parse(item.Price.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    priceAverage = sum / list.Count;
                    priceAverage = Math.Round(priceAverage, 2);
                    priceLowerBound = Math.Round(priceAverage - (priceAverage * LowerBound / 100), 2);
                    priceUpperBound = Math.Round(priceAverage + (priceAverage * UpperBound / 100), 2);

                }

                if (showExcluded)
                {
                    return listExcluded;
                }
                return listFiltered;
            }
            catch (Exception e)
            {
                return new List<ScrappedProductDetail>();

            }
        }
        List<ScrappedProductDetail> ConditionApplyOutlier(List<ScrappedProductDetail> list, double LowerBound, double UpperBound, bool showExcluded = false, string Condition = "All", bool WithShipping = true)
        {
            try
            {
                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> listExcluded = new List<ScrappedProductDetail>();

                double sum = 0;
                var Count = 0;
                if (WithShipping)
                {
                    foreach (var item in list)
                    {
                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            sum += double.Parse(item.TotalPrice.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    if (Condition == "New")
                    {
                        priceAverageNew = sum / list.Count;
                        priceAverageNew = Math.Round(priceAverageNew, 2);
                        priceLowerBoundNew = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundNew = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }
                    if (Condition == "Used")
                    {
                        priceAverageUsed = sum / list.Count;
                        priceAverageUsed = Math.Round(priceAverageUsed, 2);
                        priceUpperBoundUsed = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceLowerBoundUsed = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }
                    if (Condition == "New (Other)")
                    {
                        priceAverageNewOther = sum / list.Count;
                        priceAverageNewOther = Math.Round(priceAverageNewOther, 2);
                        priceLowerBoundNewOther = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundNewOther = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }
                    if (Condition == "Brand New")
                    {
                        priceAverageBrandNew = sum / list.Count;
                        priceAverageBrandNew = Math.Round(priceAverageBrandNew, 2);
                        priceLowerBoundBrandNew = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundBrandNew = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }
                    if (Condition == "Pre-Owned")
                    {
                        priceAveragePreOwned = sum / list.Count;
                        priceAveragePreOwned = Math.Round(priceAveragePreOwned, 2);
                        priceLowerBoundPreOwned = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundPreOwned = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }

                    if (Condition == "Refurbished")
                    {
                        priceAverageRefurbished = sum / list.Count;
                        priceAverageRefurbished = Math.Round(priceAverageRefurbished, 2);
                        priceLowerBoundRefurbished = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundRefurbished = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }

                    if (Condition == "Open Box")
                    {
                        priceAverageOpenBox = sum / list.Count;
                        priceAverageOpenBox = Math.Round(priceAverageOpenBox, 2);
                        priceLowerBoundOpenBox = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundOpenBox = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }
                    if (Condition == "Parts Only")
                    {
                        priceAveragePart = sum / list.Count;
                        priceAveragePart = Math.Round(priceAveragePart, 2);
                        priceLowerBoundPart = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundPart = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }

                }
                else
                {
                    foreach (var item in list)
                    {
                        if (item.Price.Contains("$") && !item.Price.Contains("to"))
                            sum += double.Parse(item.Price.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    if (Condition == "New")
                    {
                        priceAverageNew = sum / list.Count;
                        priceAverageNew = Math.Round(priceAverageNew, 2);
                        priceLowerBoundNew = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundNew = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);

                    }
                    if (Condition == "Used")
                    {
                        priceAverageUsed = sum / list.Count;
                        priceAverageUsed = Math.Round(priceAverageUsed, 2);
                        priceUpperBoundUsed = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceLowerBoundUsed = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);

                    }
                    if (Condition == "New (Other)")
                    {
                        priceAverageNewOther = sum / list.Count;
                        priceAverageNewOther = Math.Round(priceAverageNewOther, 2);
                        priceLowerBoundNewOther = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundNewOther = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);

                    }
                    if (Condition == "Brand New")
                    {
                        priceAverageBrandNew = sum / list.Count;
                        priceAverageBrandNew = Math.Round(priceAverageBrandNew, 2);
                        priceLowerBoundBrandNew = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundBrandNew = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);

                    }
                    if (Condition == "Pre-Owned")
                    {
                        priceAveragePreOwned = sum / list.Count;
                        priceAveragePreOwned = Math.Round(priceAveragePreOwned, 2);
                        priceLowerBoundPreOwned = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundPreOwned = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);

                    }

                    if (Condition == "Refurbished")
                    {
                        priceAverageRefurbished = sum / list.Count;
                        priceAverageRefurbished = Math.Round(priceAverageRefurbished, 2);
                        priceLowerBoundRefurbished = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundRefurbished = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);

                    }

                    if (Condition == "Open Box")
                    {
                        priceAverageOpenBox = sum / list.Count;
                        priceAverageOpenBox = Math.Round(priceAverageOpenBox, 2);
                        priceLowerBoundOpenBox = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundOpenBox = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);

                    }
                    if (Condition == "Parts Only")
                    {
                        priceAveragePart = sum / list.Count;
                        priceAveragePart = Math.Round(priceAveragePart, 2);
                        priceLowerBoundPart = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundPart = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);

                    }
                }
                foreach (var item in list)
                {
                    listFiltered.Add(item);
                }

                if (showExcluded)
                {


                    return listExcluded;
                }

                return listFiltered;



            }
            catch (Exception e)
            {
                return new List<ScrappedProductDetail>();

            }
        }
        
        public IActionResult view_ScrappeProducts(string upc, string list_upcs)
        {

            var list = new List<ScrappedProductDetail>();
            var obj = new List<ManifestDB>();
            var eggandwalmart = new UPCScrapedData();
            double? LastSoldDate = 0.00;
            if (upc != null)
            {
                list = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();
                obj = dbContext.ManifestDB.Where(x => x.UPC == upc).ToList();
                LastSoldDate = dbContext.SalesOrderDetails.Where(x => x.UPC == upc).OrderByDescending(x => x.SalesRecordNumber).Select(x => x.SalePrice).FirstOrDefault();
                //eggandwalmart = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                //var eggval = JsonConvert.DeserializeObject<EggApi>(eggandwalmart.eggApiResult ?? "");
                //var Walmartval = JsonConvert.DeserializeObject<WalMartResult>(eggandwalmart.walMartApiResult ?? "");
                //if (eggval != null)
                //{

                //    var egggvall = Regex.Replace(eggval.products[0].price.Trim(), @"\s+", "@").Split("@")[0];
                //    ViewBag.NewEagVal = egggvall;

                //}
                //if (Walmartval != null)
                //{
                //    var walmartround = Convert.ToDouble(Walmartval.items[0].price.amount);
                //    walmartround = Math.Round(walmartround, 2);
                //    ViewBag.WalmartVal = "$" + walmartround.ToString();
                //}
                string finalegg = dbContext.NewEggApiResult.Where(x => x.upc == upc).Select(x => x.price).FirstOrDefault();
                string finalwalmart = dbContext.WalMartApiResult.Where(x => x.upc == upc).Select(x => x.price).FirstOrDefault();
                if (finalwalmart != null && finalwalmart != "")
                {
                    finalwalmart = Math.Round(Convert.ToDouble(finalwalmart ?? ""), 2).ToString();
                }
                else
                {
                    finalwalmart = "";
                }
                ViewBag.WalmartVal = "$" + finalwalmart.ToString();
                ViewBag.NewEagVal = finalegg;
            }
            ViewBag.Upc = upc;
            ViewBag.list_upcs = list_upcs;



            var a = ViewBag.upc;
            var timeValue = dbContext.Settings.Where(x => x.Id == 4).FirstOrDefault();
            int interval = timeValue.ScheduleTime;

            if (obj != null && obj.Count > 0)
            {
                //ViewBag.Cost = obj.ProductCost.ToString();
                ViewBag.Cost = Math.Round(obj.Sum(x => x.ExtendedPC) / obj.Sum(x => x.Quantity), 2).ToString();
            }
            else
            {
                ViewBag.Cost = "Not Available";
            }
            if (LastSoldDate != null)
            {
                ViewBag.SoldPrice = LastSoldDate;
            }
            else
            {
                ViewBag.SoldPrice = "0.00";
            }
            ViewBag.interval = interval;
            if (list.Count > 0)
            {
                ViewBag.lastScrappedDate = list[0].ScrapppedDateTime;
            }
            ViewBag.LowerBound = 50;
            ViewBag.UpperBound = 50;
            //ViewBag.ShowExcluded = TempData["ShowExcluded"];
            return View();
        }
        public IActionResult GetUpcsHistory()
        {
            try
            {
                List<SP_GET_UPCS_SEARCH_HISTORY> list_upcs = dbContext.SP_GET_UPCS_SEARCH_HISTORY.FromSqlRaw("SP_GET_UPCS_SEARCH_HISTORY").ToList();
                foreach (var item in list_upcs)
                {
                    if (item.UpdatedDateTime != null)
                    {
                        item.UpdatedDateTime = Convert.ToDateTime(item.UpdatedDateTime).ToString("MM/dd/yyyy");
                    }
                }
                return Json(list_upcs);
            }
            catch (Exception e)
            {
                return Json(new List<SP_GET_UPCS_SEARCH_HISTORY>());
            }
        }
        public IActionResult ScrapeProductsByUpc(string upc, string condition, bool outliersShouldApply = false, bool showExcluded = false, int? selectedSelect = null, bool refreshData = false, int scrapingMod = 1, string orderPrices = "ended_recently", string startDate = null, string endDate = null, double LowerBound = 50, double UpperBound = 50, bool WithShipping = true)
        {
            ViewBag.LowerBound = LowerBound;
            ViewBag.UpperBound = UpperBound;
            try
            {
                var list = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> productsListVaildTotalPrices = new List<ScrappedProductDetail>();

                if (refreshData == false)
                {
                    if (scrapingMod == 1)
                    {
                        ///baker
                        UPCScrapedData obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                        var categsiresname = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == obj.CategoryID).FirstOrDefault();
                        var listofnegativewordsgeneral = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == "general").ToList();
                        var listofnegativewordscategory = new List<NegativeWordScrapData>();
                        if (categsiresname == null)
                        {
                            listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == obj.Category).ToList();
                        }
                        else
                        {
                            listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == categsiresname.InternalCategory).ToList();
                        }
                        var orginallist = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();
                        var orginallist12 = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();

                        List<int> indexofremoval = new List<int>();
                        if (orginallist.Count > 0)
                        {
                            foreach (var negwordg in listofnegativewordsgeneral)
                            {
                                var negtive = negwordg.NegativeWord.ToLower();
                                //for (int i = 0; i < orginallist.ToList().Count; i++)
                                //{
                                //    var tolowerr = orginallist[i].Title.ToLower();

                                //    var isexistword = !tolowerr.Contains(negtive);
                                //    if (isexistword)
                                //    {

                                //    }
                                //    else
                                //    {
                                //        //indexofremoval.Add(i);
                                //        orginallist.RemoveAt(i);
                                //    }
                                //}
                                foreach (var item in orginallist.ToList())
                                {
                                    var ok = item.Title.ToLower().Contains(negtive);
                                    if (ok)
                                    {
                                        orginallist.Remove(item);

                                    }
                                }
                            }

                            foreach (var negwordgi in listofnegativewordscategory)
                            {
                                var negtolower = negwordgi.NegativeWord.ToLower();
                                //for (int i = 0; i < orginallist.ToList().Count; i++)
                                //{
                                //    var tolowerc = orginallist[i].Title;

                                //    var ckeckexistance = !tolowerc.Contains(negtolower);
                                //    if (ckeckexistance)
                                //    {

                                //    }
                                //    else
                                //    {
                                //        orginallist.RemoveAt(i);
                                //    }
                                //}
                                foreach (var item in orginallist.ToList())
                                {
                                    var ok = item.Title.ToLower().Contains(negtolower);
                                    if (ok)
                                    {
                                        orginallist.Remove(item);

                                    }
                                }
                            }
                            if (orginallist.Count > 0)
                            {
                                list = orginallist;
                            }
                            else
                            {
                                list = orginallist12;
                            }
                        }
                        ///baker
                    }
                    else
                    {
                        list = dbContext.ScrappedProductDetailListing.Where(x => x.Upc == upc).Select(x => new ScrappedProductDetail
                        {
                            Id = x.Id,
                            Title = x.Title,
                            TitleLink = x.TitleLink,
                            ImageLink = x.ImageLink,
                            Upc = x.Upc,
                            Price = x.Price,
                            ShippingPrice = x.ShippingPrice,
                            TotalPrice = x.TotalPrice,
                            Condition = x.Condition,
                            Location = x.Location,
                            ProductReviewsCount = x.ProductReviewsCount,
                            SoldDate = x.SoldDate,
                            UpdatedDateTime = x.UpdatedDateTime,
                            SellerStatus = x.SellerStatus,
                            ScheduleInterval = x.ScheduleInterval,
                            ScrapppedDateTime = x.ScrappedDateTime
                        }).ToList();

                    }
                    foreach (var item in list)
                    {
                        item.UpdatedDateTime = DateTime.Now.ToString();
                        dbContext.SaveChanges();
                    }
                    FilterHelper filterHelper = new FilterHelper();
                    if (list.Count > 0)
                    {

                        if (selectedSelect == 2)
                        {
                            if (condition == "All" || condition == "All2")
                            {
                                list = list.Where(x => x.Upc == upc).ToList();
                            }
                            else
                            {
                                list = ApplyConditionalFilter(list, condition, upc);
                            }
                        }
                        else
                        {
                            if (condition == "All" || condition == "All2")
                            {
                                list = list.Where(x => x.Upc == upc).ToList();
                            }
                            else
                            {
                                if (condition == "New")
                                {
                                    //list = list.Where(x => (x.Condition == "Brand New" || x.Condition == "Open Box" || x.Condition == "New (Other)") && x.Upc == upc).ToList();
                                    list = list.Where(x => (x.Condition == "New" || x.Condition == "Brand New") && x.Upc == upc).ToList();
                                }
                                else
                                {
                                    //list = list.Where(x => (x.Condition != "Brand New" && x.Condition != "Open Box" && x.Condition != "New (Other)") && x.Upc == upc).ToList();
                                    list = list.Where(x => (x.Condition != "New" && x.Condition != "Brand New") && x.Upc == upc).ToList();
                                }
                            }
                        }
                        if (outliersShouldApply)
                        {
                            if (list.Count > 0)
                            {
                                list = ApplyOutlier(list, LowerBound, UpperBound, showExcluded, WithShipping);
                                //baker
                                if (list.Count == 0)
                                {
                                    ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                    TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                                }
                                else
                                {
                                    ViewBag.ShowExcluded = "";
                                    TempData["ShowExcluded"] = "";
                                }
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "Data Not Found";
                            }
                            //baker
                        }
                        foreach (var item in list)
                        {
                            if (scrapingMod == 1)
                            {
                                if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to") && !string.IsNullOrEmpty(item.SoldDate))
                                {
                                    productsListVaildTotalPrices.Add(item);
                                }
                            }
                            else
                            {
                                if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                                {
                                    productsListVaildTotalPrices.Add(item);
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(orderPrices))
                        {
                            if (orderPrices == "asc")
                            {
                                //list = productsListVaildTotalPrices.OrderBy(x => double.Parse(x.TotalPrice.Split("$")[1])).ToList();
                            }
                            if (orderPrices == "desc")
                            {
                                //list = productsListVaildTotalPrices.OrderByDescending(x => double.Parse(x.TotalPrice.Split("$")[1])).ToList();
                            }
                            if (orderPrices == "ended_recently")
                            {
                                if (scrapingMod == 1)
                                {
                                    //list = productsListVaildTotalPrices.OrderByDescending(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim())).ToList();
                                }
                            }
                            if (orderPrices == "best_match")
                            {

                            }
                        }
                        if (startDate != null && endDate != null && scrapingMod == 1)
                        {
                            list = list.Where(x => x.SoldDate.Contains("Sold")).ToList();
                            //    productsListAll = productsListAll.Where(x => x.SoldDate.Contains("Sold")).ToList();
                            list = list.Where(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) >= DateTime.Parse(startDate) && DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) <= DateTime.Parse(endDate)).ToList();
                        }
                        return PartialView("_ScrappedProductListMapping", list);

                    }
                    else
                    {

                        list = GetScrappedListOfProducts(upc, scrapingMod, orderPrices);


                        var list12 = GetScrappedListOfProducts(upc, scrapingMod, orderPrices);



                        ///baker
                        UPCScrapedData obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                        var categsiresname = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == obj.CategoryID).FirstOrDefault();
                        var listofnegativewordsgeneral = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == "general").ToList();
                        var listofnegativewordscategory = new List<NegativeWordScrapData>();
                        if (categsiresname == null)
                        {
                            listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == obj.Category).ToList();
                        }
                        else
                        {
                            listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == categsiresname.InternalCategory).ToList();
                        }


                        if (list.Count > 0)
                        {
                            foreach (var negwordg in listofnegativewordsgeneral)
                            {
                                var negtive = negwordg.NegativeWord.ToLower();

                                foreach (var item in list.ToList())
                                {
                                    var ok = item.Title.ToLower().Contains(negtive);
                                    if (ok)
                                    {
                                        list.Remove(item);

                                    }
                                }
                            }

                            foreach (var negwordgi in listofnegativewordscategory)
                            {
                                var negtolower = negwordgi.NegativeWord.ToLower();

                                foreach (var item in list.ToList())
                                {
                                    var ok = item.Title.ToLower().Contains(negtolower);
                                    if (ok)
                                    {
                                        list.Remove(item);

                                    }
                                }
                            }


                        }
                        if (!(list.Count > 0))
                        {
                            list = list12;
                        }
                        ///baker




                        foreach (var item in list)
                        {
                            if (scrapingMod == 1)
                            {
                                if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to") && !string.IsNullOrEmpty(item.SoldDate))
                                {
                                    productsListVaildTotalPrices.Add(item);
                                }
                            }
                            else
                            {
                                if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                                {
                                    productsListVaildTotalPrices.Add(item);
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(orderPrices))
                        {
                            if (orderPrices == "asc")
                            {
                                //list = productsListVaildTotalPrices.OrderBy(x => double.Parse(x.TotalPrice.Split("$")[1])).ToList();
                            }
                            if (orderPrices == "desc")
                            {
                                //list = productsListVaildTotalPrices.OrderByDescending(x => double.Parse(x.TotalPrice.Split("$")[1])).ToList();
                            }
                            if (orderPrices == "ended_recently")
                            {
                                //list = productsListVaildTotalPrices.OrderByDescending(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim())).ToList();
                            }
                            if (orderPrices == "best_match")
                            {

                            }
                        }

                        if (outliersShouldApply)
                        {
                            if (list.Count > 0)
                            {
                                list = ApplyOutlier(list, LowerBound, UpperBound, showExcluded);
                                //baker
                                if (list.Count == 0)
                                {
                                    ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                    TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                                }
                                else
                                {
                                    ViewBag.ShowExcluded = "";
                                    TempData["ShowExcluded"] = "";
                                }
                                //baker
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "Data Not Found";
                            }

                        }
                        if (startDate != null && endDate != null && scrapingMod == 1)
                        {
                            list = list.Where(x => x.SoldDate.Contains("Sold")).ToList();

                            list = list.Where(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) >= DateTime.Parse(startDate) && DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) <= DateTime.Parse(endDate)).ToList();
                        }
                        return PartialView("_ScrappedProductListMapping", list);
                    }
                }
                else
                {
                    list = GetScrappedListOfProducts(upc, scrapingMod, orderPrices);
                    var list12 = GetScrappedListOfProducts(upc, scrapingMod, orderPrices);
                    ///baker
                    UPCScrapedData obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                    var categsiresname = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == obj.CategoryID).FirstOrDefault();
                    var listofnegativewordsgeneral = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == "general").ToList();
                    var listofnegativewordscategory = new List<NegativeWordScrapData>();
                    if (categsiresname == null)
                    {
                        listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == obj.Category).ToList();
                    }
                    else
                    {
                        listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == categsiresname.InternalCategory).ToList();
                    }

                    List<int> indexofremoval = new List<int>();
                    if (list.Count > 0)
                    {
                        foreach (var negwordg in listofnegativewordsgeneral)
                        {
                            var negtive = negwordg.NegativeWord.ToLower();

                            foreach (var item in list.ToList())
                            {
                                var ok = item.Title.ToLower().Contains(negtive);
                                if (ok)
                                {
                                    list.Remove(item);

                                }
                            }
                        }

                        foreach (var negwordgi in listofnegativewordscategory)
                        {
                            var negtolower = negwordgi.NegativeWord.ToLower();

                            foreach (var item in list.ToList())
                            {
                                var ok = item.Title.ToLower().Contains(negtolower);
                                if (ok)
                                {
                                    list.Remove(item);

                                }
                            }
                        }
                        if (!(list.Count > 0))
                        {
                            list = list12;
                        }

                    }
                    ///baker
                    foreach (var item in list)
                    {
                        if (scrapingMod == 1)
                        {
                            if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to") && !string.IsNullOrEmpty(item.SoldDate))
                            {
                                productsListVaildTotalPrices.Add(item);
                            }
                        }
                        else
                        {
                            if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            {
                                productsListVaildTotalPrices.Add(item);
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(orderPrices))
                    {
                        if (orderPrices == "asc")
                        {
                            // list = productsListVaildTotalPrices.OrderBy(x => double.Parse(x.TotalPrice.Split("$")[1])).ToList();
                        }
                        if (orderPrices == "desc")
                        {
                            //list = productsListVaildTotalPrices.OrderByDescending(x => double.Parse(x.TotalPrice.Split("$")[1])).ToList();
                        }
                        if (orderPrices == "ended_recently")
                        {
                            //list = productsListVaildTotalPrices.OrderByDescending(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim())).ToList();
                        }
                        if (orderPrices == "best_match")
                        {

                        }
                    }
                    if (selectedSelect == 2)
                    {
                        if (condition != "All" && condition != "All2")
                        {
                            list = ApplyConditionalFilter(list, condition, upc);
                        }
                    }
                    else
                    {
                        if (condition == "New")
                        {
                            list = list.Where(x => (x.Condition == "Brand New" || x.Condition == "New") && x.Upc == upc).ToList();
                        }
                        else
                        {
                            if (condition != "All")
                            {
                                list = list.Where(x => (x.Condition != "Brand New" && x.Condition != "New") && x.Upc == upc).ToList();

                            }
                        }
                    }
                    if (outliersShouldApply)
                    {
                        if (list.Count > 0)
                        {
                            list = ApplyOutlier(list, LowerBound, UpperBound, showExcluded);
                            //baker
                            if (list.Count == 0)
                            {
                                ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                                TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                            }
                            else
                            {
                                ViewBag.ShowExcluded = "";
                                TempData["ShowExcluded"] = "";
                            }
                            //baker
                        }
                        else
                        {
                            ViewBag.ShowExcluded = "Data Not Found";
                        }
                    }
                    if (startDate != null && endDate != null && scrapingMod == 1)
                    {
                        list = list.Where(x => x.SoldDate.Contains("Sold")).ToList();
                        list = list.Where(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) >= DateTime.Parse(startDate) && DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) <= DateTime.Parse(endDate)).ToList();
                    }
                    return PartialView("_ScrappedProductListMapping", list);

                }

            }
            catch (Exception e)
            {
                List<ScrappedProductDetail> list = new List<ScrappedProductDetail>();
                ConstantHelpers.ApiLogs("WebScrapping/ScrapeProductsByUpc", e.Message, false);
                return PartialView("_ScrappedProductListMapping", list);

            }

        }

        public IActionResult GetExcludedItems(string upc, string condition, int? selectedSelect = null, int scrapingMod = 1, string startDate = null, string endDate = null, double LowerBound = 50, double UpperBound = 50)
        {
            try
            {
                var list = new List<ScrappedProductDetail>();

                if (scrapingMod == 1)
                {
                    list = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();
                }
                else
                {
                    list = dbContext.ScrappedProductDetailListing.Where(x => x.Upc == upc).Select(x => new ScrappedProductDetail
                    {
                        Id = x.Id,
                        Title = x.Title,
                        TitleLink = x.TitleLink,
                        ImageLink = x.ImageLink,
                        Upc = x.Upc,
                        Price = x.Price,
                        ShippingPrice = x.ShippingPrice,
                        TotalPrice = x.TotalPrice,
                        Condition = x.Condition,
                        Location = x.Location,
                        ProductReviewsCount = x.ProductReviewsCount,
                        SoldDate = x.SoldDate,
                        UpdatedDateTime = x.UpdatedDateTime,
                        SellerStatus = x.SellerStatus,
                        ScheduleInterval = x.ScheduleInterval
                    }).ToList();

                }
                if (selectedSelect == 2)
                {
                    if (condition != "All")
                    {
                        list = ApplyConditionalFilter(list, condition, upc);
                    }
                }
                else
                {
                    if (condition != "All")
                    {
                        if (condition == "New")
                        {
                            list = list.Where(x => (x.Condition == "Brand New" || x.Condition == "New") && x.Upc == upc).ToList();
                        }
                        else
                        {
                            list = list.Where(x => (x.Condition != "Brand New" && x.Condition != "New") && x.Upc == upc).ToList();
                        }
                    }
                }
                if (startDate != null && endDate != null && scrapingMod == 1)
                {
                    list = list.Where(x => x.SoldDate.Contains("Sold")).ToList();
                    list = list.Where(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) >= DateTime.Parse(startDate) && DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) <= DateTime.Parse(endDate)).ToList();
                }
                list = ApplyOutlier(list, LowerBound, UpperBound, true);
                //baker
                if (list.Count == 0)
                {
                    ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                    TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                }
                else
                {
                    ViewBag.ShowExcluded = "";
                    TempData["ShowExcluded"] = "";
                }
                //baker
                return PartialView("_ScrappedProductListMapping", list);
            }
            catch (Exception e)
            {
                List<ScrappedProductDetail> list = new List<ScrappedProductDetail>();
                return PartialView("_ScrappedProductListMapping", list);
            }
        }
        List<ScrappedProductDetail> ApplyConditionalFilter(List<ScrappedProductDetail> list, string condition, string upc)
        {
            list = list.Where(x => x.Upc == upc && x.Condition == condition).ToList();
            return list;
        }
        public IActionResult GetFilteredScrappedProducts(string condition, string upc, bool outliersShouldApply = false, bool showExcluded = false, int? selectedSelect = null, int scrapingMod = 1, string startDate = null, string endDate = null, double LowerBound = 50, double UpperBound = 50, string orderPrices = "ended_recently", bool WithShipping = true)
        {
            ViewBag.LowerBound = LowerBound;
            ViewBag.UpperBound = UpperBound;
            try
            {
                var list = new List<ScrappedProductDetail>();

                if (scrapingMod == 1)
                {

                    ///baker
                    UPCScrapedData obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                    var categsiresname = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == obj.CategoryID).FirstOrDefault();
                    var listofnegativewordsgeneral = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == "general").ToList();
                    var listofnegativewordscategory = new List<NegativeWordScrapData>();
                    if (categsiresname == null)
                    {
                        listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == obj.Category).ToList();
                    }
                    else
                    {
                        listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == categsiresname.InternalCategory).ToList();
                    }
                    var orginallist = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();
                    var orginallist12 = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();

                    List<int> indexofremoval = new List<int>();

                    foreach (var negwordg in listofnegativewordsgeneral)
                    {
                        var negtive = negwordg.NegativeWord.ToLower();

                        foreach (var item in orginallist.ToList())
                        {
                            var ok = item.Title.ToLower().Contains(negtive);
                            if (ok)
                            {
                                orginallist.Remove(item);

                            }
                        }
                    }

                    foreach (var negwordgi in listofnegativewordscategory)
                    {
                        var negtolower = negwordgi.NegativeWord.ToLower();

                        foreach (var item in orginallist.ToList())
                        {
                            var ok = item.Title.ToLower().Contains(negtolower);
                            if (ok)
                            {
                                orginallist.Remove(item);

                            }
                        }
                    }

                    if (orginallist.Count > 0)
                    {
                        list = orginallist;
                    }
                    else
                    {
                        list = orginallist12;
                    }
                    ///baker
                }
                else
                {
                    list = dbContext.ScrappedProductDetailListing.Where(x => x.Upc == upc).Select(x => new ScrappedProductDetail
                    {
                        Id = x.Id,
                        Title = x.Title,
                        TitleLink = x.TitleLink,
                        ImageLink = x.ImageLink,
                        Upc = x.Upc,
                        Price = x.Price,
                        ShippingPrice = x.ShippingPrice,
                        TotalPrice = x.TotalPrice,
                        Condition = x.Condition,
                        Location = x.Location,
                        ProductReviewsCount = x.ProductReviewsCount,
                        SoldDate = x.SoldDate,
                        UpdatedDateTime = x.UpdatedDateTime,
                        SellerStatus = x.SellerStatus,
                        ScheduleInterval = x.ScheduleInterval
                    }).ToList();

                }
                if (selectedSelect == 2)
                {
                    list = list.Where(x => x.Upc == upc).ToList();
                    //if (condition != "All" && condition != "All2")
                    //{

                    //    //list = ApplyConditionalFilter(list, condition, upc);
                    //    //var list1111 = ApplyConditionalFilter(list, condition, upc);

                    //}
                }
                else
                {
                    list = list.Where(x => x.Upc == upc).ToList();
                }

                if (outliersShouldApply)
                {
                    if (list.Count > 0)
                    {

                        list = ApplyOutlier(list, LowerBound, UpperBound, showExcluded, WithShipping);
                        //baker
                        if (list.Count == 0)
                        {
                            ViewBag.ShowExcluded = "Some Item Excluded click here to View";
                            TempData["ShowExcluded"] = "Some Item Excluded click here to View";
                        }
                        else
                        {
                            ViewBag.ShowExcluded = "";
                            TempData["ShowExcluded"] = "";
                        }
                    }
                    else
                    {
                        ViewBag.ShowExcluded = "No Data Found";
                    }
                    //baker
                }
                if (list.Count > 0)
                {
                    if (condition == "New")
                    {
                        list = list.Where(x => (x.Condition == "Brand New" || x.Condition == "New") && x.Upc == upc).ToList();
                        if (list.Count == 0)
                        {
                            ViewBag.ShowExcluded = "Some Item Excluded click here to View";

                        }
                    }
                    else if (condition == "Used")
                    {
                        list = list.Where(x => (x.Condition != "Brand New" && x.Condition != "New") && x.Upc == upc).ToList();
                        if (list.Count == 0)
                        {
                            ViewBag.ShowExcluded = "Some Item Excluded click here to View";

                        }
                    }
                    else if (condition == "All" || condition == "All2")
                    {
                        list = list.Where(x => x.Upc == upc).ToList();
                        if (list.Count == 0)
                        {
                            ViewBag.ShowExcluded = "Some Item Excluded click here to View";

                        }
                    }
                    else
                    {
                        list = list.Where(x => x.Condition == condition && x.Upc == upc).ToList();
                        if (list.Count == 0)
                        {
                            ViewBag.ShowExcluded = "Some Item Excluded click here to View";

                        }
                    }
                }
                //if (condition != "All" && condition != "All2")
                //{
                //    list = list.Where(x => x.Upc == upc).ToList();
                //    //list = ApplyConditionalFilter(list, condition, upc);
                //    //var list1111 = ApplyConditionalFilter(list, condition, upc);

                //}
                //if (condition == "New")
                //{
                //    list = list.Where(x => (x.Condition == "Brand New" || x.Condition == "Open Box" || x.Condition == "New (Other)") && x.Upc == upc).ToList();
                //}
                //else
                //{
                //    if (condition != "All")
                //    {
                //        list = list.Where(x => (x.Condition != "Brand New" && x.Condition != "Open Box" && x.Condition != "New (Other)") && x.Upc == upc).ToList();

                //    }
                //}




                if (startDate != null && endDate != null && scrapingMod == 1)
                {
                    list = list.Where(x => x.SoldDate.Contains("Sold")).ToList();
                    list = list.Where(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) >= DateTime.Parse(startDate) && DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim()) <= DateTime.Parse(endDate)).ToList();
                    if (orderPrices == "asc")
                    {
                        //list = list.OrderBy(x => double.Parse(x.TotalPrice.Split("$")[1])).ToList();
                    }
                    else if (orderPrices == "desc")
                    {
                        //list = list.OrderByDescending(x => double.Parse(x.TotalPrice.Split("$")[1])).ToList();
                    }
                    else if (orderPrices == "ended_recently")
                    {
                        //list = list.OrderByDescending(x => DateTime.Parse(x.SoldDate.Split("Sold")[1].Trim())).ToList();
                    }
                }
                //if(list.Count == 0)
                //{
                //    ViewBag.ShowExcluded = "No Data Found";
                //}
                return PartialView("_ScrappedProductListMapping", list);

            }
            catch (Exception e)
            {
                List<ScrappedProductDetail> list = new List<ScrappedProductDetail>();
                return PartialView("_ScrappedProductListMapping", list);

            }

        }

        [HttpGet]
        public IActionResult GetCondiontionsBYUpc(string upc, int scrapingMod = 1)
        {
            var list = new List<ScrappedProductDetail>();

            if (scrapingMod == 1)
            {
                list = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();

            }
            else
            {
                list = dbContext.ScrappedProductDetailListing.Where(x => x.Upc == upc).Select(x => new ScrappedProductDetail
                {
                    Id = x.Id,
                    Title = x.Title,
                    TitleLink = x.TitleLink,
                    ImageLink = x.ImageLink,
                    Upc = x.Upc,
                    Price = x.Price,
                    ShippingPrice = x.ShippingPrice,
                    TotalPrice = x.TotalPrice,
                    Condition = x.Condition,
                    Location = x.Location,
                    ProductReviewsCount = x.ProductReviewsCount,
                    SoldDate = x.SoldDate,
                    UpdatedDateTime = x.UpdatedDateTime,
                    SellerStatus = x.SellerStatus,
                    ScheduleInterval = x.ScheduleInterval
                }).ToList();

            }
            List<string> conditionsList = new List<string>();
            foreach (var item in list)
            {
                if (!conditionsList.Contains(item.Condition))
                {
                    conditionsList.Add(item.Condition);
                }
            }
            return Json(conditionsList);
        }
        public IActionResult ScheduleJobInterval(string interval)
        {
            try
            {
                var count = dbContext.Settings.ToList().Count;
                if (count > 1)
                {
                    var record = dbContext.Settings.Where(x => x.Id == 4).First();
                    record.ScheduleTime = int.Parse(interval);
                    dbContext.SaveChanges();
                }
                else
                {
                    var record = dbContext.Settings.Add(new Settings()
                    {
                        ApplyDefaultFilter = null,
                        Input = null,
                        Liberary = null,
                        QuantityRelax = "",
                        ScheduleTime = int.Parse(interval),
                        Notify = 0,
                        MenifestDbSwitch = false

                    });
                    dbContext.SaveChanges();
                }

                return Json("success");
            }
            catch (Exception e)
            {
                return Json("failure");

            }
        }

        public class urlsss
        {
            public string SoldHistory { get; set; }
            public string EbayListing { get; set; }
        }


        [HttpGet]
        public IActionResult GetUrl(string upc, int scrapingMod = 1, string orderPrices = "asc")
        {
            urlsss urlsss = new urlsss();
            string baseUrlSoldHistory = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&rt=nc&LH_BIN=1&LH_Sold=1&_ipg=400&rt=nc&_stpos=61701&_sadis=1000&_fspt=1";
            string baseUrlEbayListing = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&LH_PrefLoc=3&_ipg=400&LH_BIN=1";
            string url;
            if (scrapingMod == 1)
            {
                if (orderPrices == "asch")
                {
                    baseUrlSoldHistory = $"{baseUrlSoldHistory}&_sop=15";
                }
                if (orderPrices == "desch")
                {
                    baseUrlSoldHistory = $"{baseUrlSoldHistory}&_sop=16";
                }
                if (orderPrices == "ended_recently")
                {
                    baseUrlSoldHistory = $"{baseUrlSoldHistory}&_sop=13";
                }
                urlsss.SoldHistory = baseUrlSoldHistory;
                if (orderPrices == "ascl")
                {
                    baseUrlEbayListing = $"{baseUrlEbayListing}&_sop=15";
                }
                if (orderPrices == "descl")
                {
                    baseUrlEbayListing = $"{baseUrlEbayListing}&_sop=16";
                }
                if (orderPrices == "best_match")
                {
                    baseUrlEbayListing = $"{baseUrlEbayListing}&_sop=12";
                }
                urlsss.EbayListing = baseUrlEbayListing;
                return Json(urlsss);
            }
            else
            {
                if (orderPrices == "asc")
                {
                    baseUrlEbayListing = $"{baseUrlEbayListing}&_sop=15";
                }
                if (orderPrices == "desc")
                {
                    baseUrlEbayListing = $"{baseUrlEbayListing}&_sop=16";
                }
                if (orderPrices == "best_match")
                {
                    baseUrlEbayListing = $"{baseUrlEbayListing}&_sop=12";
                }
                url = baseUrlEbayListing;
                return Json(url);
            }

        }

        [HttpGet]
        public ActionResult AddUpcs()
        {
            return View();
        }
        [HttpGet]
        public ActionResult View_ScrappedProducts(string ScrappedData)
        {
            return PartialView();
        }
        [HttpGet]
        public IActionResult GetSoldHistoryCondtionsByUPC(string upc)
        {
            var Result = dbContext.SalesOrderDetails.Where(x => x.UPC == upc).Select(x => x.Condition).Distinct().ToList();
            return Json(Result);
        }

        [HttpPost]
        public IActionResult GetSoldHistoryData(string upc, string Condition)
        {
            if (string.IsNullOrEmpty(Condition) || Condition == "All")
            {
                Condition = null;
            }
            var Result = dbContext.SalesOrderDetails.Where(x => x.UPC == upc && x.Condition == (Condition ?? x.Condition)).OrderByDescending(x => x.SaleDate).ToList();
            //var Result = dbContext.SalesOrderDetails
            //                    .FromSqlRaw("SELECT * FROM dbo.SalesOrderDetails").Where(b => b.UPC == upc && b.Condition == (Condition ?? b.Condition)).OrderByDescending(b => b.SaleDate).ToList();

            //
            List<QuantityBySku> quantityBySkus = new List<QuantityBySku>();
            var GetDataSorted = Result.GroupBy(x => new { x.Condition }).ToList();
            foreach (var item in GetDataSorted)
            {
                QuantityBySku quantityBySku = new QuantityBySku();
                var Result111 = Result.Where(x => x.Condition == item.Key.Condition.ToString()).FirstOrDefault();
                quantityBySku.WareHouseQty = dbContext.Logs.Where(x => x.SKU == Result111.SKU).Select(x => x.Quantity).Sum();
                quantityBySku.EbayQty = dbContext.EF_Active_Listings.Where(x => x.SKU == Result111.SKU).Select(x => x.Quantity).Sum();
                quantityBySku.SKU = Result111.SKU + " - " + Result111.Condition;

                quantityBySkus.Add(quantityBySku);
            }
            //
            ViewBag.QtyBySku = quantityBySkus;
            //return Json(Result);
            return PartialView("_GetSoldHistoryDataPartial", Result);
        }
        public object GetCondition(string UPC)
        {
            try
            {


                if (UPC != null)
                {
                    List<GetItemsConditions> lst = new List<GetItemsConditions>();
                    var ebayData = dbContext.GetItemsConditions.FromSqlRaw("SP_GET_LAST_SOLD_DATA_ON_CONDITION @p0", parameters: new object[] { UPC }).ToList();


                    if (ebayData != null && ebayData.Count > 0)
                    {
                        var GetDataSorted = ebayData.GroupBy(x => new { x.Condition }).ToList();
                        foreach (var item in GetDataSorted)
                        {

                            var Result = ebayData.Where(x => x.Condition == item.Key.Condition.ToString()).FirstOrDefault();

                            GetItemsConditions Obj = new GetItemsConditions();
                            Obj.SalePrice = Result.SalePrice;
                            Obj.Condition = Result.Condition;
                            Obj.SaleDate = Result.SaleDate;

                            lst.Add(Obj);
                        }
                        return lst;
                    }
                    return lst;

                }
                return true;
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }

        }
        [HttpPost]
        public object SaveSettings(string OutlierLow, string OutlierHign)
        {
            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var GetSettings = dbContext.Users_Settings.Where(x => x.UserId == UserId).FirstOrDefault();
            if (GetSettings == null)
            {
                var NewSettings = new Users_Settings
                {
                    UserId = UserId,
                    OutlierLow = Convert.ToDouble(OutlierLow),
                    OutlierHign = Convert.ToDouble(OutlierHign),
                    AddedUpdatedDateTime = System.DateTime.Now
                };
                dbContext.Users_Settings.Add(NewSettings);
                dbContext.SaveChanges();
            }
            else
            {
                GetSettings.OutlierLow = Convert.ToDouble(OutlierLow);
                GetSettings.OutlierHign = Convert.ToDouble(OutlierHign);
                GetSettings.AddedUpdatedDateTime = System.DateTime.Now;
                dbContext.SaveChanges();
            }
            var Result = dbContext.Users_Settings.Where(x => x.UserId == UserId).FirstOrDefault();
            if (Result != null)
            {
                return Result;
            }
            else
            {
                return false;
            }
        }
        [HttpGet]
        public IActionResult GetUrlOnConditions(string ViewBagUpc)
        {
            var lst = new List<UrlAndPriceOnCondition>();

            var GetData = dbContext.UrlAndPriceOnCondition.FromSqlRaw("SP_GET_URL_ON_CONDITION_LISTING @p0", parameters: new object[] { ViewBagUpc }).ToList();
            if (GetData != null && GetData.Count > 0)
            {
                foreach (var item in GetData)
                {
                    UrlAndPriceOnCondition ObjUrlOnCondition = new UrlAndPriceOnCondition();
                    ObjUrlOnCondition.SKU = item.SKU;
                    ObjUrlOnCondition.Condition = item.Condition;
                    ObjUrlOnCondition.eBayUrl = item.eBayUrl;

                    ObjUrlOnCondition.Price = item.Price;
                    ObjUrlOnCondition.ListedDate = item.ListedDate;
                    lst.Add(ObjUrlOnCondition);
                }
            }
            return PartialView("_ItemsConditionsUrlPartial ", lst);
        }
        [HttpGet]
        public object GetUserSetting(string id)
        {
            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = dbContext.Users_Settings.Where(c => c.UserId == UserId).FirstOrDefault();
            if (result != null)
            {
                Users_Settings Obj = new Users_Settings();
                Obj.OutlierLow = result.OutlierLow;
                Obj.OutlierHign = result.OutlierHign;
                return Obj;
            }
            else
            {
                return false;
            }
        }

        public IActionResult AddNegativeWordsScrap(Models.NegativeWordsScrapHelper Obj)
        {
            NegativeWordsDAL negativeWordsDAL = new NegativeWordsDAL();

            var str = negativeWordsDAL.AddOrUpdateNegativeWordsScrapData(Obj, dbContext);
            return Json(str);
        }

        [HttpGet]
        public IActionResult GetNegativeWords(string Upc)
        {
            try
            {
                var upc = Regex.Match(Upc, @"\d+").Value;
                UPCScrapedData obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                var categsiresname = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == obj.CategoryID).FirstOrDefault();
                var negativeWords = new List<NegativeWordScrapData>();
                if (categsiresname != null)
                {
                    negativeWords = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == "general" || x.TypeOfWord == categsiresname.InternalCategory).ToList();
                }
                else
                {
                    negativeWords = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == "general" || x.TypeOfWord == obj.Category).ToList();

                }
                if (negativeWords != null)
                {
                    return Json(negativeWords);
                }
                else
                {
                    return Json(false);
                }
            }
            catch (Exception e)
            {

                throw;
            }

        }


        [HttpGet]
        public IActionResult GetAllNegativeWords()
        {
            try
            {

                var allnegativeWords = dbContext.NegativeWordScrapData.ToList();


                if (allnegativeWords != null)
                {
                    return Json(allnegativeWords);
                }
                else
                {
                    return Json(false);
                }
            }
            catch (Exception e)
            {

                throw;
            }

        }

        [HttpGet]
        public IActionResult GetFilterdNegativeWords(string wordoffilter)
        {
            var filtereddata = new List<NegativeWordScrapData>();
            if (wordoffilter == "All")
            {
                filtereddata = dbContext.NegativeWordScrapData.ToList();
            }
            else
            {
                filtereddata = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == wordoffilter).ToList();
            }
            return Json(filtereddata);
        }

        [HttpGet]
        public IActionResult DeleteNagativeWordById(int Id)
        {
            var data = dbContext.NegativeWordScrapData.Where(x => x.Id == Id).FirstOrDefault();
            dbContext.Remove(data);
            dbContext.SaveChanges();
            return Json(true);
        }

        public class errorupcsku
        {
            public string SkuCheck { get; set; }
            public string UpcCheck { get; set; }

            public string Upc { get; set; }
        }

        public IActionResult GetUpcBySku(string upcorsku)
        {
            errorupcsku errorupcsku = new errorupcsku();
            ConstantHelpers constantHelpers = new ConstantHelpers();
            UPCScrapedData obj = new UPCScrapedData();
            string inputfield = upcorsku.ToString();
            if (upcorsku.Length < 10)
            {
                if (upcorsku != null)
                {
                    inputfield = constantHelpers.GetSevenDigitSkuString(inputfield);

                }
                //baker
                var skudata = dbContext.Logs.Where(a => a.SKU == inputfield).FirstOrDefault();
                var upc = "";
                if (skudata != null)
                {
                    obj = dbContext.UPCScrapedData.Where(x => x.UPC == skudata.UPC).FirstOrDefault();
                    if (obj == null)
                    {
                        var listretrunn = GetScrappedDataOfMultipleUpcsNextPage(upcorsku).FirstOrDefault(); ;
                        if (listretrunn == null)
                        {
                            errorupcsku.UpcCheck = "UpcCheck";
                            errorupcsku.Upc = upcorsku;
                        }
                        else
                        {
                            errorupcsku.Upc = listretrunn.Upc;
                        }
                    }
                    else
                    {
                        errorupcsku.Upc = obj.UPC;
                    }
                }
                else
                {
                    errorupcsku.SkuCheck = "SkuCheck";
                }
            }
            else
            {
                obj = dbContext.UPCScrapedData.Where(x => x.UPC == upcorsku).FirstOrDefault();
                if (obj == null)
                {
                    var listretrunn = GetScrappedDataOfMultipleUpcsNextPage(upcorsku).FirstOrDefault(); ;
                    if (listretrunn == null)
                    {
                        errorupcsku.UpcCheck = "UpcCheck";
                        errorupcsku.Upc = upcorsku;
                    }
                    else
                    {
                        errorupcsku.Upc = listretrunn.Upc;
                    }
                }
                else
                {
                    errorupcsku.Upc = obj.UPC;
                }

            }

            return Json(errorupcsku);
        }

        public void SaveNewEggAndWalMart(string upc)
        {
            ////
            ///
            try
            {
                string walmartobj = "";
                string eggobj = "";

                //var updatescrape = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                var eggvalchk = dbContext.NewEggApiResult.Where(x => x.upc == upc).FirstOrDefault();
                var walmartchk = dbContext.WalMartApiResult.Where(x => x.upc == upc).FirstOrDefault();
                if (eggvalchk == null)
                {
                    walmartobj = eBayAPIsHelper.getScrappedDataWalMart(upc);
                }
                if (walmartchk == null)
                {
                    eggobj = eBayAPIsHelper.getScarppedByNewEgg(upc);
                }
                //if (updatescrape != null)
                //{
                //    if (updatescrape.eggApiResult == null || updatescrape.walMartApiResult == null)
                //    {
                //        updatescrape.eggApiResult = eggobj;
                //        updatescrape.walMartApiResult = walmartobj;
                //        dbContext.SaveChanges();
                //    }
                //}


                //////


                if (eggvalchk == null)
                {
                    var eggval = JsonConvert.DeserializeObject<EggApi>(eggobj);
                    if (eggval != null)
                    {
                        for (int i = 0; i < eggval.products.Length; i++)
                        {
                            NewEggApiResult newEgg = new NewEggApiResult();
                            var egggvall = Regex.Replace(eggval.products[i].price.Trim(), @"\s+", "@").Split("@")[0];
                            newEgg.price = egggvall;
                            newEgg.Eggid = eggval.products[i].id;
                            newEgg.title = eggval.products[i].title;
                            newEgg.link = eggval.products[i].link;
                            newEgg.image = eggval.products[i].image;
                            newEgg.shipping = eggval.products[i].shipping;
                            newEgg.InsertedDate = DateTime.Now;
                            newEgg.upc = upc;
                            dbContext.NewEggApiResult.Add(newEgg);
                            dbContext.SaveChanges();
                        }
                    }
                }

                if (walmartchk == null)
                {

                    var Walmartval = JsonConvert.DeserializeObject<WalMartResult>(walmartobj);
                    if (Walmartval != null && Walmartval.items != null)
                    {
                        for (int i = 0; i < Walmartval.items.Length; i++)
                        {
                            var imglists = new List<string>();
                            var catlists = new List<string>();
                            if (Walmartval.items[i].price != null)
                            {
                                for (int f = 0; f < Walmartval.items[i].images.Length; f++)
                                {
                                    var img = Walmartval.items[i].images[f].url.ToString();

                                    imglists.Add(img);

                                }
                            }
                            string jsonforimg = JsonConvert.SerializeObject(imglists);
                             
                            if (Walmartval.items[i].properties != null)
                            {
                                if (Walmartval.items[i].properties.categories != null)
                                {
                                    for (int f = 0; f < Walmartval.items[i].properties.categories.Length; f++)
                                    {
                                        var cat = Walmartval.items[i].properties.categories[f].ToString();

                                        catlists.Add(cat);

                                    }
                                }
                            }
                            string jsonforcat = JsonConvert.SerializeObject(catlists);

                            var walMartApiResult = new WalMartApiResult();
                            walMartApiResult.brand = Walmartval.items[i].brand;
                            walMartApiResult.images = jsonforimg;
                            if (Walmartval.items[i].properties != null)
                            {
                                if (Walmartval.items[i].properties.num_reviews != null)
                                {
                                    walMartApiResult.numReviews = Convert.ToInt32(Walmartval.items[i].properties.num_reviews);
                                }
                                else
                                {
                                    walMartApiResult.numReviews = 0;
                                }
                            }
                            walMartApiResult.title = Walmartval.items[i].title;
                            walMartApiResult.isMarketPlaceItem = Walmartval.items[i].isMarketPlaceItem;
                            walMartApiResult.customerRating = Walmartval.items[i].customerRating;
                            walMartApiResult.freeShipping = Walmartval.items[i].freeShipping;
                            walMartApiResult.offerCount = Walmartval.items[i].offerCount;
                            walMartApiResult.productType = Walmartval.items[i].productType;
                            walMartApiResult.itemId = Walmartval.items[i].itemId;

                            if (Walmartval.items[i].price != null)
                            {
                                walMartApiResult.price = Walmartval.items[i].price.amount.ToString();
                            }
                            else { walMartApiResult.price = ""; }
                            walMartApiResult.categories = jsonforcat;
                            walMartApiResult.InsertedDate = DateTime.Now;
                            walMartApiResult.upc = upc;
                            dbContext.WalMartApiResult.Add(walMartApiResult);
                            dbContext.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception e)
            {

                throw;
            }
        }

    }
}



//var client1 = new RestClient("https://api.webscrapingapi.com/v1?api_key=c4rSqBZ9oPKrS8gUObNmDYG6YvUEQ7QD&url=https%3A%2F%2Fapi.ipify.org%2F%3Fformat%3Djson&device=desktop&proxy_type=datacenter");
//var request1 = new RestRequest(Method.GET);
//IRestResponse response = client1.Execute(request1);
//var proxyObj = JsonConvert.DeserializeObject<MyProxy>(response.Content);
//string str = new TimedWebClient { Timeout = 90000 }.DownloadString("https://app.zenscrape.com/api/v1/get?LH_TitleDesc=0&LH_BIN=1&LH_Sold=1&LH_PrefLoc=1&LH_ItemCondition=3&_sop=13&premium=true&url=https://www.ebay.com/sch/i.html?_nkw="+upc);
////WebProxy wp4 = new WebProxy("206.189.205.251");
////client4.Proxy = wp4;
//var client = new RestClient("https://app.zenscrape.com/api/v1/get?premium=true&location=us&url="+ebayURL);
//client.Timeout = -1;
//var request = new RestRequest(Method.POST);
////request.AddHeader("apikey", "76098970-9ace-11ec-b096-b1012f5d7627");
//request.AddHeader("apikey", "9d168a00-9ae2-11ec-a74b-e9c4b771fdc0");
//request.AlwaysMultipartFormData = true;
////request.AddParameter("location", "us");
////request.AddParameter("premium", "true");
//IRestResponse response = client.Execute(request);
//Console.WriteLine(response.Content);