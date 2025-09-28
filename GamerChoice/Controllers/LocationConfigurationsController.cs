using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/LocationConfigurations")]
    [ApiController]
    public class LocationConfigurationsController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public LocationConfigurationsController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }

        string APIName = "api/LocationConfigurations/";
        string LogMessage = "";
        ReturnMessage returnMessage = new ReturnMessage();
        [Obsolete]
        ConstantHelpers constantHelpers = new ConstantHelpers();

        [Route("AddLocationConfigurations")]
        [HttpPost]
        public object AddLocationConfigurations(LocationConfigurationsHelper LocationConfigurationsObj)
        {
            try
            {
                APIName = APIName + "AddLocationConfigurations";
                LogMessage = AddData;
                if (LocationConfigurationsObj.ManualLocation != null)
                {
                    LogsDAL logsDAL = new LogsDAL();
                    var logs = dbContext.Logs.Where(x => x.Location == LocationConfigurationsObj.ManualLocation && x.IsDeleted != true).FirstOrDefault();
                    if (logs == null)
                    {
                        logsDAL.AddNewLocation(dbContext, LocationConfigurationsObj.ManualLocation);
                        returnMessage.Message = "Location added successfully.";
                    }
                    else
                    {
                        returnMessage.Message = "Location already exist.";
                    }
                    returnMessage.code = 200;
                    return returnMessage;
                }
                else
                {
                    var LocationConfigurations = dbContext.LocationConfigurations.Where(x => x.Id == LocationConfigurationsObj.Id).FirstOrDefault();
                    if (LocationConfigurations == null)
                    {
                        LocationConfigurations locationConfigurations = new LocationConfigurations
                        {
                            Title = LocationConfigurationsObj.Title,
                            RowCount = LocationConfigurationsObj.RowCount,
                            RowStartPosition = LocationConfigurationsObj.RowStartPosition,
                            RowEndPosition = LocationConfigurationsObj.RowEndPosition,
                            FixtureCount = LocationConfigurationsObj.FixtureCount,
                            FixtureStartPosition = LocationConfigurationsObj.FixtureStartPosition,
                            FixtureEndPosition = LocationConfigurationsObj.FixtureEndPosition,
                            ShelfCount = LocationConfigurationsObj.ShelfCount,
                            ShelfStartPosition = LocationConfigurationsObj.ShelfStartPosition,
                            ShelfEndPosition = LocationConfigurationsObj.ShelfEndPosition,
                            BinCount = LocationConfigurationsObj.BinCount,
                            BinStartPosition = LocationConfigurationsObj.BinStartPosition,
                            BinEndPosition = LocationConfigurationsObj.BinEndPosition
                        };
                        dbContext.LocationConfigurations.Add(locationConfigurations);
                        dbContext.SaveChanges();
                    }
                    else
                    {
                        LocationConfigurations.Title = LocationConfigurationsObj.Title;
                        LocationConfigurations.RowCount = LocationConfigurationsObj.RowCount;
                        LocationConfigurations.RowStartPosition = LocationConfigurationsObj.RowStartPosition;
                        LocationConfigurations.RowEndPosition = LocationConfigurationsObj.RowEndPosition;
                        LocationConfigurations.FixtureCount = LocationConfigurationsObj.FixtureCount;
                        LocationConfigurations.FixtureStartPosition = LocationConfigurationsObj.FixtureStartPosition;
                        LocationConfigurations.FixtureEndPosition = LocationConfigurationsObj.FixtureEndPosition;
                        LocationConfigurations.ShelfCount = LocationConfigurationsObj.ShelfCount;
                        LocationConfigurations.ShelfStartPosition = LocationConfigurationsObj.ShelfStartPosition;
                        LocationConfigurations.ShelfEndPosition = LocationConfigurationsObj.ShelfEndPosition;
                        LocationConfigurations.BinCount = LocationConfigurationsObj.BinCount;
                        LocationConfigurations.BinStartPosition = LocationConfigurationsObj.BinStartPosition;
                        LocationConfigurations.BinEndPosition = LocationConfigurationsObj.BinEndPosition;

                        dbContext.SaveChanges();

                    }
                }

                //char[] RowStartPosition_char = LocationConfigurationsObj.RowStartPosition.ToCharArray();
                //char[] ShelfStartPosition_char = LocationConfigurationsObj.ShelfStartPosition.ToCharArray();

                //int RowStartPosition_ascii = Convert.ToInt32(RowStartPosition_char[0]);
                //int ShelfStartPosition_ascii = Convert.ToInt32(ShelfStartPosition_char[0]);
                //for (int i = 0; i < LocationConfigurationsObj.RowCount; i++)
                //{
                //    var location = "";
                //    RowStartPosition_ascii += i;
                //    char ch = (char)RowStartPosition_ascii;
                //    location += ch;
                //    for (int j = 1; j <= LocationConfigurationsObj.FixtureCount; j++)
                //    {
                //        var tempFixtureLocation = location;
                //        tempFixtureLocation += j;
                //        for (int k = 0; k < LocationConfigurationsObj.ShelfCount; k++)
                //        {
                //            var tempShelfLocation = tempFixtureLocation;
                //            ShelfStartPosition_ascii += k;
                //            char temp = (char)ShelfStartPosition_ascii;
                //            tempShelfLocation += temp;
                //            for (int l = 1; l <= LocationConfigurationsObj.BinCount; l++)
                //            {
                //                var tempBinLocation = tempShelfLocation;
                //                tempBinLocation += l;
                //                var logsLocation = dbContext.Logs.Where(x => x.Location == tempBinLocation).FirstOrDefault();
                //                if (logsLocation == null)
                //                {
                //                    return tempBinLocation;
                //                }
                //            }
                //        }
                //    }
                //}

                ApiLogs(APIName, LogMessage, true);
                returnMessage.code = 200;
                returnMessage.Message = "Configuration saved successfully";
                return returnMessage;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("DeleteLocationConfigurations")]
        [HttpPost]
        public object DeleteLocationConfigurations(LocationConfigurations LocationConfigurationsObj)
        {
            try
            {
                APIName = APIName + "DeleteLocationConfigurations";
                LogMessage = AddData;

                var LocationConfigurations = dbContext.LocationConfigurations.Where(x => x.Id == LocationConfigurationsObj.Id).FirstOrDefault();
                if (LocationConfigurations != null)
                {
                    dbContext.LocationConfigurations.Remove(LocationConfigurations);
                    dbContext.SaveChanges();
                }
                ApiLogs(APIName, LogMessage, true);
                returnMessage.code = 200;
                returnMessage.Message = "Configuration deleted successfully";
                return returnMessage;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLocationConfigurations")]
        [HttpGet]
        public object GetLocationConfigurations(string Title)
        {
            try
            {
                APIName = APIName + "GetLocationConfigurations";
                LogMessage = GetData;

                var LocationConfigurations = dbContext.LocationConfigurations.Where(x => x.Title == (Title ?? x.Title)).ToList();
                if (Title != null && LocationConfigurations != null && LocationConfigurations.Count > 0)
                {
                    char[] RowStartPosition_char = LocationConfigurations[0].RowStartPosition.ToCharArray();
                    char[] ShelfStartPosition_char = LocationConfigurations[0].ShelfStartPosition.ToCharArray();

                    int RowStartPosition_ascii = Convert.ToInt32(RowStartPosition_char[0]);
                    int ShelfStartPosition_ascii = Convert.ToInt32(ShelfStartPosition_char[0]);
                    for (int i = 0; i < LocationConfigurations[0].RowCount; i++)
                    {
                        var location = "";
                        var temp_RowStartPosition_ascii = RowStartPosition_ascii + i;
                        char ch = (char)temp_RowStartPosition_ascii;
                        location += ch;
                        for (int j = 1; j <= LocationConfigurations[0].FixtureCount; j++)
                        {
                            var tempFixtureLocation = location;
                            tempFixtureLocation += j;
                            for (int k = 0; k < LocationConfigurations[0].ShelfCount; k++)
                            {
                                var tempShelfLocation = tempFixtureLocation;
                                var temp_ShelfStartPositionAscii = ShelfStartPosition_ascii + k;
                                char temp = (char)temp_ShelfStartPositionAscii;
                                tempShelfLocation += temp;
                                for (int l = 1; l <= LocationConfigurations[0].BinCount; l++)
                                {
                                    var tempBinLocation = tempShelfLocation;
                                    tempBinLocation += l;
                                    var logsLocation = dbContext.Logs.Where(x => x.Location == tempBinLocation).FirstOrDefault();
                                    if (logsLocation == null)
                                    {
                                        return tempBinLocation;
                                    }
                                }
                            }
                        }
                    }
                }
                ApiLogs(APIName, LogMessage, true);
                return LocationConfigurations;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }
    }
}
