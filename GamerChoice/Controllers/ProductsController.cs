using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/products")]
    [ApiController]
    [Obsolete]
    public class ProductsController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public ProductsController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        string APIName = "api/products/";
        string LogMessage = "";
      
        ReturnMessage returnMessage = new ReturnMessage();
        ProductsDAL productsDAL = new ProductsDAL();

        [Route("AddProduct")]
        [HttpPost]
        public object AddProduct(Products productObj)
        {
            APIName = APIName + "AddProduct";
            LogMessage = ConstantHelpers.AddData;
            var Product = productsDAL.AddOrUpdateOrDeleteProduct(productObj, dbContext, null,APIName,LogMessage);
            return Product;
        }

        [Route("UpdateProduct")]
        [HttpPost]
        public object UpdateProduct(Products productObj)
        {
            APIName = APIName + "UpdateProduct";
            LogMessage = ConstantHelpers.UpdateData;
            var Product = productsDAL.AddOrUpdateOrDeleteProduct(productObj, dbContext, null, APIName, LogMessage);
            return Product;
        }

        [Route("DeleteProductById")]
        [HttpPost]
        public object DeleteProductById(Products productObj)
        {
            APIName = APIName + "DeleteProductById";
            LogMessage = ConstantHelpers.DeleteData;
            var Product = productsDAL.AddOrUpdateOrDeleteProduct(productObj, dbContext, true, APIName, LogMessage);
            returnMessage.Message = "Product deleted successfully.";
            return returnMessage;
        }

        [Route("GetProducts")]
        [HttpGet]
        public object GetProducts(int? Id, int? pageNumber, int? pageSize)
        {
            try
            {
                APIName = APIName + "GetProducts";
                LogMessage = ConstantHelpers.GetData;
                var Products = new object();
                if (Id == null)
                {
                    Products=  dbContext.Products.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                     Products = dbContext.Products.Skip((int)pageSize * ((int)pageNumber - 1)).Take((int)pageSize).ToList();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return Products;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLatestProduct")]
        [HttpGet]
        public object GetLatestProduct()
        {
            try
            {
                APIName = APIName + "GetLatestProduct";
                LogMessage = ConstantHelpers.GetData;
                var data = dbContext.Products.OrderByDescending(x => x.Id).FirstOrDefault();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return data;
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
