using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.DAL
{
    public class ConfigurationDAL
    {
        public object AddOrUpdateOrDeleteConfigurationData(ApplicationDbContext dbContext, ConfigurationData configurationData, bool? IsUpdated, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                if (IsDeleted != true)
                {
                    long Id = 0;
                    if (IsUpdated != true)
                    {
                        var Data = new Models.ConfigurationData
                        {
                            DefaultPackageTypes = configurationData.DefaultPackageTypes,
                            DefaultShippingClass = configurationData.DefaultShippingClass,
                            DefaultWeightUnits = configurationData.DefaultWeightUnits
                        };
                        dbContext.ConfigurationData.Add(Data);
                        dbContext.SaveChanges();
                        Id = Data.Id;

                    }
                    else // update
                    {
                        var Data = dbContext.ConfigurationData.Where(x => x.Id == configurationData.Id).FirstOrDefault();
                        Data.DefaultPackageTypes = configurationData.DefaultPackageTypes ?? Data.DefaultPackageTypes;
                        Data.DefaultShippingClass = configurationData.DefaultShippingClass ?? Data.DefaultShippingClass;
                        Data.DefaultWeightUnits = configurationData.DefaultWeightUnits ?? Data.DefaultWeightUnits;

                        dbContext.SaveChanges();

                        Id = configurationData.Id;
                    }
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                                        return dbContext.ConfigurationData.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var data = dbContext.ConfigurationData.Where(x => x.Id == configurationData.Id).FirstOrDefault();
                    if (data != null)
                    {
                        dbContext.ConfigurationData.Remove(data);
                        dbContext.SaveChanges();
                        ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                        return "Deleted successfully";
                    }
                    else
                    {
                        ConstantHelpers.ApiLogs(APIName, "Invalid Data.", true);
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

        public object AddOrUpdateOrDeleteWeightUnits(ApplicationDbContext dbContext, WeightUnits weightUnits, bool? IsUpdated, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                if (IsDeleted != true)
                {
                    long Id = 0;
                    if (IsUpdated != true)
                    {
                        var Data = new Models.WeightUnits
                        {
                            WeightUnitTitle = weightUnits.WeightUnitTitle
                        };
                        dbContext.WeightUnits.Add(Data);
                        dbContext.SaveChanges();
                        Id = Data.Id;

                    }
                    else // update
                    {
                        var Data = dbContext.WeightUnits.Where(x => x.Id == weightUnits.Id).FirstOrDefault();
                        Data.WeightUnitTitle = weightUnits.WeightUnitTitle ?? Data.WeightUnitTitle;
                        dbContext.SaveChanges();

                        Id = weightUnits.Id;
                    }
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return dbContext.WeightUnits.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var data = dbContext.WeightUnits.Where(x => x.Id == weightUnits.Id).FirstOrDefault();
                    if (data != null)
                    {
                        dbContext.WeightUnits.Remove(data);
                        dbContext.SaveChanges();
                        ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                        return "Deleted successfully";
                    }
                    else
                    {
                        ConstantHelpers.ApiLogs(APIName, "Invalid Id.", true);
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

        public object AddOrUpdateOrDeletePackageTypes(ApplicationDbContext dbContext, PackageTypes packageTypes, bool? IsUpdated, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                if (IsDeleted != true)
                {
                    long Id = 0;
                    if (IsUpdated != true)
                    {
                        var Data = new Models.PackageTypes
                        {
                            PackageTypeTitle = packageTypes.PackageTypeTitle,
                            PackageTypeTitleEnum = GetPackageTypeTitleEnum(packageTypes.PackageTypeTitle)
                        };
                        dbContext.PackageTypes.Add(Data);
                        dbContext.SaveChanges();
                        Id = Data.Id;
                    }
                    else // update
                    {
                        var Data = dbContext.PackageTypes.Where(x => x.Id == packageTypes.Id).FirstOrDefault();
                        Data.PackageTypeTitle = packageTypes.PackageTypeTitle ?? Data.PackageTypeTitle;
                        Data.PackageTypeTitleEnum = GetPackageTypeTitleEnum(packageTypes.PackageTypeTitle ?? Data.PackageTypeTitle);
                        dbContext.SaveChanges();

                        Id = packageTypes.Id;
                    }
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return dbContext.PackageTypes.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var data = dbContext.PackageTypes.Where(x => x.Id == packageTypes.Id).FirstOrDefault();
                    if (data != null)
                    {
                        dbContext.PackageTypes.Remove(data);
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

        public string GetPackageTypeTitleEnum(string PackageTypeTitle)
        {
            string PackageTypeTitleEnum = null;
            if(PackageTypeTitle == "Large Envelope")
            {
                PackageTypeTitleEnum = "LARGE_ENVELOPE";
            }
            if (PackageTypeTitle == "Letter")
            {
                PackageTypeTitleEnum = "LETTER";
            }
            if (PackageTypeTitle == "PackageThickEnvelope")
            {
                PackageTypeTitleEnum = "PACKAGE_THICK_ENVELOPE";
            }
            if (PackageTypeTitle == "USPS Flat Rate Envelope")
            {
                PackageTypeTitleEnum = "USPS_FLAT_RATE_ENVELOPE";
            }
            if (PackageTypeTitle == "Large Package")
            {
                PackageTypeTitleEnum = "EXTRA_LARGE_PACK";
            }
            return PackageTypeTitleEnum;
        }

        public object AddOrUpdateOrDeleteShippingClass(ApplicationDbContext dbContext, ShippingClass shippingClass, bool? IsUpdated, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                if (IsDeleted != true)
                {
                    long Id = 0;
                    if (IsUpdated != true)
                    {
                        var Data = new Models.ShippingClass
                        {
                            ShippingClassTitle = shippingClass.ShippingClassTitle
                        };
                        dbContext.ShippingClass.Add(Data);
                        dbContext.SaveChanges();
                        Id = Data.Id;

                    }
                    else // update
                    {
                        var Data = dbContext.ShippingClass.Where(x => x.Id == shippingClass.Id).FirstOrDefault();
                        Data.ShippingClassTitle = shippingClass.ShippingClassTitle ?? Data.ShippingClassTitle;
                        dbContext.SaveChanges();

                        Id = shippingClass.Id;
                    }
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return dbContext.ShippingClass.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var data = dbContext.ShippingClass.Where(x => x.Id == shippingClass.Id).FirstOrDefault();
                    if (data != null)
                    {
                        dbContext.ShippingClass.Remove(data);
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
