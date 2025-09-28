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

namespace Sku_scanning_app.Controllers
{
    [Route("api/PackageCategories")]
    [ApiController]
    [Obsolete]
    public class PackageCategoriesController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public PackageCategoriesController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        string APIName = "api/Presets/";
        string LogMessage = "";

        PackageCategoriesDAL packageCategoriesDAL = new PackageCategoriesDAL();

        #region Package Categories

        [HttpPost]
        [Route("AddPackageCategories")]
        public object AddPackageCategories(PackageCategories packageCategories)
        {
            APIName = APIName + "AddPackageCategories";
            LogMessage = ConstantHelpers.AddData;
            return packageCategoriesDAL.AddOrUpdateOrDeletePackageCategories(dbContext, packageCategories, false, false,APIName,LogMessage);
        }

        [HttpPost]
        [Route("UpdatePackageCategories")]
        public object UpdatePackageCategories(PackageCategories packageCategories)
        {
            APIName = APIName + "UpdatePackageCategories";
            LogMessage = ConstantHelpers.UpdateData;
            return packageCategoriesDAL.AddOrUpdateOrDeletePackageCategories(dbContext, packageCategories, true, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("DeletePackageCategories")]
        public object DeletePackageCategories(PackageCategories packageCategories)
        {
            APIName = APIName + "DeletePackageCategories";
            LogMessage = ConstantHelpers.DeleteData;
            return packageCategoriesDAL.AddOrUpdateOrDeletePackageCategories(dbContext, packageCategories, false, true, APIName, LogMessage);
        }

        [HttpGet]
        [Route("GetPackageCategories")]
        public object GetPackageCategories()
        {
            try
            {
                APIName = APIName + "GetPackageCategories";
                LogMessage = ConstantHelpers.GetData;
                var data = dbContext.PackageCategories.ToList();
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

        #endregion

        #region Packages 

        [HttpPost]
        [Route("AddPackages")]
        public object AddPackages(Packages packages)
        {
            APIName = APIName + "AddPackages";
            LogMessage = ConstantHelpers.AddData;
            return packageCategoriesDAL.AddOrUpdateOrDeletePackages(dbContext, packages, false, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("UpdatePackages")]
        public object UpdatePackages(Packages packages)
        {
            APIName = APIName + "UpdatePackages";
            LogMessage = ConstantHelpers.UpdateData;
            return packageCategoriesDAL.AddOrUpdateOrDeletePackages(dbContext, packages, true, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("DeletePackages")]
        public object DeletePackages(Packages packages)
        {
            APIName = APIName + "DeletePackages";
            LogMessage = ConstantHelpers.DeleteData;
            return packageCategoriesDAL.AddOrUpdateOrDeletePackages(dbContext, packages, false, true, APIName, LogMessage);
        }

        [HttpGet]
        [Route("GetPackagesByCategoryId")]
        public object GetPackagesByCategoryId(int categoryId)
        {
            try
            {
                APIName = APIName + "GetPackagesByCategoryId";
                LogMessage = ConstantHelpers.GetData;
                var data = dbContext.Packages.Where(x => x.PackageCategoryId == categoryId).ToList();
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

        #endregion
    }
}
