using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;

namespace Sku_scanning_app.Controllers
{
    [Route("api/WieghtUnits")]
    [ApiController]
    public class WieghtUnitsController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;

        public WieghtUnitsController(ApplicationDbContext context)
        {
            dbContext = context;
        }

            WieghtUnitsDAL wieghtUnitsDAL = new WieghtUnitsDAL();

            [HttpPost]
            [Route("AddWeightUnit")]
            public object AddWeightUnit(WeightUnits weightUnits)
            {
                return wieghtUnitsDAL.AddOrUpdateOrDeleteWeightUnits(dbContext, weightUnits, false, false);
            }

            [HttpPost]
            [Route("UpdateWeightUnit")]
            public object UpdateWeightUnit(WeightUnits weightUnits)
            {
                return wieghtUnitsDAL.AddOrUpdateOrDeleteWeightUnits(dbContext, weightUnits, true, false);
            }

            [HttpPost]
            [Route("DeleteWeightUnit")]
            public object DeleteWeightUnit(WeightUnits weightUnits)
            {
                return wieghtUnitsDAL.AddOrUpdateOrDeleteWeightUnits(dbContext, weightUnits, false, true);
            }

            [HttpGet]
            [Route("GetWeightUnit")]
            public object GetConfigurationData()
            {
                return dbContext.WeightUnits.ToList();
            }
    }
}
