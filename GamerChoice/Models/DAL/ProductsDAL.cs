using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.DAL
{
    public class ProductsDAL
    {
        public object AddOrUpdateOrDeleteProduct(Products productObj, ApplicationDbContext dbContext, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                var Product = dbContext.Products.Where(x => x.Id == productObj.Id).FirstOrDefault();
                if (Product == null)
                {
                    Product = new Products()
                    {
                        ProductName = productObj.ProductName,
                        UPC = productObj.UPC,
                        ASIN = productObj.ASIN,
                        ePID = productObj.ePID,
                        PriceChartingID = productObj.PriceChartingID,
                        Platform = productObj.Platform,
                        Genre = productObj.Genre,
                        UniqueID = productObj.UniqueID,
                        PlatformShort = productObj.PlatformShort,
                        DiscCount = productObj.DiscCount,
                        ProductNameShort = productObj.ProductNameShort,
                        CoverPicture = productObj.CoverPicture,
                        ReleaseYear = productObj.ReleaseYear,
                        ESRBRating = productObj.ESRBRating,
                        Publisher = productObj.Publisher,
                        GameName = productObj.GameName,
                        Category = productObj.Category,
                        Scraped = productObj.Scraped,
                        Link = productObj.Link,
                        Verified = productObj.Verified,
                    };
                    dbContext.Products.Add(Product);
                    dbContext.SaveChanges();
                    productObj.Id = Product.Id;
                    Product = dbContext.Products.Where(x => x.Id == productObj.Id).FirstOrDefault();
                }
                else // product already exist
                {
                    if (IsDeleted == true)
                    {
                        dbContext.Products.Remove(Product);
                        dbContext.SaveChanges();
                    }
                    else // update
                    {
                        Product.ProductName = productObj.ProductName ?? Product.ProductName;
                        Product.UPC = productObj.UPC ?? Product.UPC;
                        Product.ASIN = productObj.ASIN ?? Product.ASIN;
                        Product.ePID = productObj.ePID ?? Product.ePID;
                        Product.PriceChartingID = productObj.PriceChartingID ?? Product.PriceChartingID;
                        Product.Platform = productObj.Platform ?? Product.Platform;
                        Product.Genre = productObj.Genre ?? Product.Genre;
                        Product.UniqueID = productObj.UniqueID ?? Product.UniqueID;
                        Product.PlatformShort = productObj.PlatformShort ?? Product.PlatformShort;
                        Product.DiscCount = productObj.DiscCount ?? Product.DiscCount;
                        Product.ProductNameShort = productObj.ProductNameShort ?? Product.ProductNameShort;
                        Product.CoverPicture = productObj.CoverPicture ?? Product.CoverPicture;
                        Product.ReleaseYear = productObj.ReleaseYear ?? Product.ReleaseYear;
                        Product.ESRBRating = productObj.ESRBRating ?? Product.ESRBRating;
                        Product.Publisher = productObj.Publisher ?? Product.Publisher;
                        Product.GameName = productObj.GameName ?? Product.GameName;
                        Product.Category = productObj.Category ?? Product.Category;
                        Product.Scraped = productObj.Scraped ?? Product.Scraped;
                        Product.Link = productObj.Link ?? Product.Link;
                        Product.Verified = productObj.Verified ?? Product.Verified;
                        dbContext.SaveChanges();
                    }

                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return Product;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }
    }
}
