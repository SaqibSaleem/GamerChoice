using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Models.Helpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/eBayAPIs")]
    [ApiController]
    public class eBayAPIs : ControllerBase
    {
        eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
        [Route("eByaRefreshToken")]
        [HttpGet]
        public string eByaRefreshToken()
        {
            try
            { 
                var refreshToken = ConstantHelpers.RefreshToken;
                var token = eBayAPIsHelperObj.RefreshEbayToken(refreshToken);
                return token.access_token;
            }
            catch (Exception ex)
            { 
                return null;
            }
        }
        
    }
}
