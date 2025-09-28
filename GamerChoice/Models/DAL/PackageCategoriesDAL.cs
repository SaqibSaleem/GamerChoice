using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.DAL
{
    public class PackageCategoriesDAL
    {
        public object AddOrUpdateOrDeletePackageCategories(ApplicationDbContext dbContext, PackageCategories packageCategories, bool? IsUpdated, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                if (IsDeleted != true)
                {
                    long Id = 0;
                    if (IsUpdated != true)
                    {
                        var data = new Models.PackageCategories
                        {
                            CategoryName = packageCategories.CategoryName,
                            CategoryPosition = packageCategories.CategoryPosition
                        };
                        dbContext.PackageCategories.Add(data);
                        dbContext.SaveChanges();
                        Id = data.Id;

                    }
                    else // update
                    {
                        var data = dbContext.PackageCategories.Where(x => x.Id == packageCategories.Id).FirstOrDefault();
                        data.CategoryPosition = packageCategories.CategoryPosition ?? data.CategoryPosition;
                        data.CategoryName = packageCategories.CategoryName ?? data.CategoryName;

                        dbContext.SaveChanges();
                        Id = data.Id;
                    }
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return dbContext.PackageCategories.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var data = dbContext.PackageCategories.Where(x => x.Id == packageCategories.Id).FirstOrDefault();
                    if (data != null)
                    {
                        dbContext.PackageCategories.Remove(data);
                        dbContext.SaveChanges();
                        ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                        return "Deleted successfully";
                    }
                    else
                    {
                        ConstantHelpers.ApiLogs(APIName, "Invalid ID.", true);
                        return "Invalid Id.";
                    }
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        public object AddOrUpdateOrDeletePackages(ApplicationDbContext dbContext, Packages packages, bool? IsUpdated, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                if (IsDeleted != true)
                {
                    long Id = 0;
                    if (IsUpdated != true)
                    {
                        var data = new Models.Packages
                        {
                            PackageCategoryId = packages.PackageCategoryId,
                            PackageDepth = packages.PackageDepth,
                            PackageLength = packages.PackageLength,
                            PackageName = packages.PackageName,
                            PackagePosition = packages.PackagePosition,
                            PackageWidth = packages.PackageWidth,
                        };
                        dbContext.Packages.Add(data);
                        dbContext.SaveChanges();
                        Id = data.Id;

                    }
                    else // update
                    {
                        var data = dbContext.Packages.Where(x => x.Id == packages.Id).FirstOrDefault();
                        data.PackageCategoryId = packages.PackageCategoryId ?? data.PackageCategoryId;
                        data.PackageDepth = packages.PackageDepth ?? data.PackageDepth;
                        data.PackageLength = packages.PackageLength ?? data.PackageLength;
                        data.PackageName = packages.PackageName ?? data.PackageName;
                        data.PackagePosition = packages.PackagePosition ?? data.PackagePosition;
                        data.PackageWidth = packages.PackageWidth ?? data.PackageWidth;

                        dbContext.SaveChanges();
                        Id = data.Id;
                    }
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return dbContext.Packages.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var data = dbContext.Packages.Where(x => x.Id == packages.Id).FirstOrDefault();
                    if (data != null)
                    {
                        dbContext.Packages.Remove(data);
                        dbContext.SaveChanges();
                        ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                        return "Deleted successfully";
                    }
                    else
                    {
                        ConstantHelpers.ApiLogs(APIName, "Invalid ID.", true);
                        return "Invalid Id.";
                    }
                }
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
