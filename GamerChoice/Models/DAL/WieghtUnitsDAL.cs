using Sku_scanning_app.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.DAL
{
    public class WieghtUnitsDAL
    {
        public object AddOrUpdateOrDeleteWeightUnits(ApplicationDbContext dbContext, WeightUnits weightUnits, bool? IsUpdated, bool? IsDeleted)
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
                    return dbContext.WeightUnits.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var data = dbContext.WeightUnits.Where(x => x.Id == weightUnits.Id).FirstOrDefault();
                    if (data != null)
                    {
                        dbContext.WeightUnits.Remove(data);
                        dbContext.SaveChanges();
                        return "Deleted successfully";
                    }
                    else
                    {
                        return "Invalid Id.";
                    }
                }
            }
            catch (Exception ex)
            {
                var err = ex;
                return ex.ToString();
            }
        }
    }
}
