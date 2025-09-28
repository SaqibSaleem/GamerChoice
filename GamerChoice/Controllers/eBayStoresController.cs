using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sku_scanning_app.Controllers
{
    [Route("api/eBayStores")]
    [ApiController]
    public class eBayStoresController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        private IHubContext<chathub> _HubContext;
        ConstantHelpers constantHelpers = new ConstantHelpers();
        eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
        ActiveListingHelper activeListingHelper = new ActiveListingHelper();

        public eBayStoresController(ApplicationDbContext context, IHubContext<chathub> HubContext)
        {
            dbContext = context;
            _HubContext = HubContext;
        }
        //EBayStoresDAL eBayStoresDAL = new EBayStoresDAL();

        [Route("GetEbayStores")]
        [HttpGet]
        public List<EbayStoreDD> GetEbayStores()
        {
            var list = constantHelpers.GetAllEbayStores().Select(x => new EbayStoreDD { StoreName = x.StoreName }).ToList();
            return list;
        }

        [Route("GetClientAlertsAuthTokenRequest")]
        [HttpGet]
        public void GetClientAlertsAuthTokenRequest()
        {
            var eBayStores = dbContext.EbayStores.Where(x=> x.IsActive == true).ToList();
            foreach (var store in eBayStores)
            {
                var Response = _eBayAPIsHelper.GetClientAlertsAuthTokenRequest(store);
                store.ClientAlertsAuthToken = HttpUtility.UrlEncode(Response.ClientAlertsAuthToken);
                store.ClientAlertsAuthToken_Expiry = Response.HardExpirationTime;
            }
            dbContext.SaveChanges();
        }
        [Route("ClientAlertsLoginRequest")]
        [HttpGet]
        public void ClientAlertsLoginRequest()
        {
            var eBayStores = dbContext.EbayStores.Where(x => x.IsActive == true).ToList();
            foreach (var store in eBayStores)
            {
                var Response = _eBayAPIsHelper.ClientAlertsLoginRequest(store);
                store.SessionID = HttpUtility.UrlEncode(Response.SessionID);
                store.SessionData = HttpUtility.UrlEncode(Response.SessionData);
                store.SessionTimestamp = DateTime.Now.AddDays(1);
                dbContext.SaveChanges();
            }
        }
        
        [Route("GetClientAlerts")]
        [HttpGet]
        public void GetClientAlerts()
        {
            activeListingHelper.GetClientAlerts(dbContext);
        }
    }
}
