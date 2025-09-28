using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Models.DAL
{
    public class PackingPresetsDAL
    {
        public object AddOrUpdateOrDeletePackingPresets(ApplicationDbContext dbContext, PackingPresets packingPresetsObj, bool? IsUpdated, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                if (IsDeleted != true)
                {
                    long Id = 0;
                    if (IsUpdated != true)
                    {
                        var PackingPresets = new Models.PackingPresets
                        {
                            Name = packingPresetsObj.Name,
                            SkuPackageDepth = packingPresetsObj.SkuPackageDepth,
                            SkuPackageLength = packingPresetsObj.SkuPackageLength,
                            SkuPackagewidth = packingPresetsObj.SkuPackagewidth,
                            SkuPackingType = packingPresetsObj.SkuPackingType,
                            SkuShippingProfile = packingPresetsObj.SkuShippingProfile,
                            SkuWeightMajor = packingPresetsObj.SkuWeightMajor,
                            SkuWeightMinor = packingPresetsObj.SkuWeightMinor,
                            SkuWeightunit = packingPresetsObj.SkuWeightunit,
                            CategoryId = packingPresetsObj.CategoryId
                        };
                        dbContext.PackingPresets.Add(PackingPresets);
                        dbContext.SaveChanges();
                        Id = PackingPresets.Id;

                        if (packingPresetsObj.CategoryId != null)
                        {
                            var category = new Models.PackingPresetCategories
                            {
                                CategoryId = (int)packingPresetsObj.CategoryId,
                                PackingPresetId = (int)Id,
                            };
                            dbContext.PackingPresetCategories.Add(category);
                            dbContext.SaveChanges();
                        }
                    }
                    else // update
                    {
                        var packingPreset = dbContext.PackingPresets.Where(x => x.Id == packingPresetsObj.Id).FirstOrDefault();
                        packingPreset.Name = packingPresetsObj.Name ?? packingPreset.Name;
                        packingPreset.SkuPackageDepth = packingPresetsObj.SkuPackageDepth ?? packingPreset.SkuPackageDepth;
                        packingPreset.SkuPackageLength = packingPresetsObj.SkuPackageLength ?? packingPreset.SkuPackageLength;
                        packingPreset.SkuPackagewidth = packingPresetsObj.SkuPackagewidth ?? packingPreset.SkuPackagewidth;
                        packingPreset.SkuPackingType = packingPresetsObj.SkuPackingType ?? packingPreset.SkuPackingType;
                        packingPreset.SkuShippingProfile = packingPresetsObj.SkuShippingProfile ?? packingPreset.SkuShippingProfile;
                        packingPreset.SkuWeightMajor = packingPresetsObj.SkuWeightMajor ?? packingPreset.SkuWeightMajor;
                        packingPreset.SkuWeightMinor = packingPresetsObj.SkuWeightMinor ?? packingPreset.SkuWeightMinor;
                        packingPreset.SkuWeightunit = packingPresetsObj.SkuWeightunit ?? packingPreset.SkuWeightunit;
                        packingPreset.CategoryId = packingPresetsObj.CategoryId ?? packingPreset.CategoryId;

                        dbContext.SaveChanges();

                        Id = packingPresetsObj.Id;
                    }
                    ApiLogs(APIName, LogMessage, true);
                    return dbContext.PackingPresets.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var data = dbContext.PackingPresets.Where(x => x.Id == packingPresetsObj.Id).FirstOrDefault();
                    if (data != null)
                    {
                        dbContext.PackingPresets.Remove(data);
                        dbContext.SaveChanges();
                        ApiLogs(APIName, LogMessage, true);
                        return "Deleted successfully";
                    }
                    else
                    {
                        ApiLogs(APIName, "Invalid Id.", true);
                        return "Invalid Id.";
                    }
                }
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        public object AddOrUpdateOrDeleteSettings(ApplicationDbContext dbContext, Settings setting, bool? IsUpdated, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                if (IsDeleted != true)
                {
                    long Id = 0;
                    if (IsUpdated != true)
                    {
                        var data = new Models.Settings
                        {
                            Input = setting.Input,
                            ApplyDefaultFilter = setting.ApplyDefaultFilter,
                            Liberary = setting.Liberary
                        };
                        dbContext.Settings.Add(data);
                        dbContext.SaveChanges();
                        Id = data.Id;

                    }
                    else // update
                    {
                        var data = dbContext.Settings.Where(x => x.Id == setting.Id).FirstOrDefault();
                        data.Input = setting.Input ?? data.Input;
                        data.ApplyDefaultFilter = setting.ApplyDefaultFilter ?? data.ApplyDefaultFilter;
                        data.Liberary = setting.Liberary ?? data.Liberary;

                        dbContext.SaveChanges();

                        Id = data.Id;
                    }
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return dbContext.Settings.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var data = dbContext.Settings.Where(x => x.Id == setting.Id).FirstOrDefault();
                    if (data != null)
                    {
                        dbContext.Settings.Remove(data);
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

        public object AddOrUpdateOrDeleteGridPreset(ApplicationDbContext dbContext, GridPreset gridPreset, bool? IsUpdated, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                if (IsDeleted != true)
                {
                    long Id = 0;
                    if (IsUpdated != true)
                    {
                        var data = new Models.GridPreset
                        {
                            Value = gridPreset.Value
                        };
                        dbContext.GridPreset.Add(data);
                        dbContext.SaveChanges();
                        Id = data.Id;

                    }
                    else // update
                    {
                        var data = dbContext.GridPreset.Where(x => x.Id == gridPreset.Id).FirstOrDefault();
                        data.Value = gridPreset.Value ?? data.Value;

                        dbContext.SaveChanges();
                        Id = data.Id;
                    }
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return dbContext.GridPreset.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var data = dbContext.GridPreset.Where(x => x.Id == gridPreset.Id).FirstOrDefault();
                    if (data != null)
                    {
                        dbContext.GridPreset.Remove(data);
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

        public object AddOrUpdateOrDeletePreset(ApplicationDbContext dbContext, Filters activePreset, bool? IsUpdated, bool? IsDeleted, string APIName, string LogMessage)
        {
            try
            {
                var data = new Filters();
                if (activePreset.PresetType == "Active")
                {
                    data = dbContext.Filters.Where(x => x.PresetType == activePreset.PresetType).FirstOrDefault();
                }
                if (activePreset.PresetType == "Filter")
                {
                    data = dbContext.Filters.Where(x => x.FilterTitle == activePreset.FilterTitle).FirstOrDefault();
                }
                if (activePreset.PresetType == "Image")
                {
                    data = dbContext.Filters.Where(x => x.Sku == activePreset.Sku && x.Image == activePreset.Image).FirstOrDefault();
                }
                //data = dbContext.ActivePresets.Where(x => x.FilterTitle == activePreset.FilterTitle).FirstOrDefault();
                var Id = 0;
                if (data == null)
                {
                    var Preset = new Models.Filters
                    {
                        Brightness = activePreset.Brightness,
                        Contrast = activePreset.Contrast,
                        Filter = activePreset.Filter,
                        FilterTitle = activePreset.FilterTitle,
                        WaterMark = activePreset.WaterMark,
                        WaterMarkAlpha = activePreset.WaterMarkAlpha,
                        WaterMarkType = activePreset.WaterMarkType,
                        PresetType = activePreset.PresetType,
                        Image = activePreset.Image,
                        Sku = activePreset.Sku,
                    };
                    dbContext.Filters.Add(Preset);
                    dbContext.SaveChanges();
                    Id = Preset.Id;

                }
                else // update
                {
                    data.Brightness = activePreset.Brightness ?? data.Brightness;
                    data.Contrast = activePreset.Contrast ?? data.Contrast;
                    data.Filter = activePreset.Filter ?? data.Filter;
                    data.FilterTitle = activePreset.FilterTitle ?? data.FilterTitle;
                    data.WaterMark = activePreset.WaterMark ?? data.WaterMark;
                    data.WaterMarkAlpha = activePreset.WaterMarkAlpha ?? data.WaterMarkAlpha;
                    data.WaterMarkType = activePreset.WaterMarkType ?? data.WaterMarkType;
                    data.PresetType = activePreset.PresetType ?? data.PresetType;
                    data.Sku = activePreset.Sku ?? data.Sku;
                    data.Image = activePreset.Image ?? data.Image;
                    dbContext.SaveChanges();
                    Id = data.Id;
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return dbContext.Filters.Where(x => x.Id == Id).FirstOrDefault();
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
