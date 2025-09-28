using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Quartz;
using Sku_scanning_app.Controllers;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Sku_scanning_app.Models.JobSchedular
{
    public class GetAccess_tokenJob : IJob
    {
        eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
        public async Task Execute(IJobExecutionContext context)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext dbContext = new ApplicationDbContext(Conn);
            var EbayStores = dbContext.EbayStores.Where(x => x.IsActive == true).ToList();
            foreach (var store in EbayStores)
            {
                //if (store.AccessToken_Expiry < DateTime.Now.AddMinutes(20))
                {
                    var RefreshTokenResponse = eBayAPIsHelper.RefreshAccessToken(store);
                    if (RefreshTokenResponse != null)
                    {
                        store.AccessToken = RefreshTokenResponse.access_token;
                        store.AccessToken_Expiry = DateTime.Now.AddSeconds(RefreshTokenResponse.expires_in);
                        dbContext.SaveChanges();
                    }
                }
            }
        }
    }
    public class RefreshScrappingJob : IJob
    {
        eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                ApplicationDbContext dbContext = new ApplicationDbContext(Conn);
                WebScrapping webScrapping = new WebScrapping(dbContext);
                var DataUpcs = dbContext.ScrappedProductDetail.Select(x => x.Upc).Distinct().ToList();
                foreach (var upc in DataUpcs)
                {
                    webScrapping.ScrapeProductsByUpc(upc, "All", false, false, null, true);
                }
            }
            catch (Exception e)
            {

            }

        }
    }

    public class GetClientAlertsAuthToken_Job : IJob
    {
        readonly eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
        public async Task Execute(IJobExecutionContext context)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext dbContext = new ApplicationDbContext(Conn);
            var EbayStores = dbContext.EbayStores.Where(x => x.IsActive == true).ToList();
            foreach (var store in EbayStores)
            {
                if (store.ClientAlertsAuthToken_Expiry < DateTime.Now.AddHours(2))
                {
                    var RefreshTokenResponse = eBayAPIsHelper.GetClientAlertsAuthTokenRequest(store);
                    if (RefreshTokenResponse != null)
                    {
                        store.ClientAlertsAuthToken = HttpUtility.UrlEncode(RefreshTokenResponse.ClientAlertsAuthToken);
                        store.ClientAlertsAuthToken_Expiry = RefreshTokenResponse.HardExpirationTime;
                        dbContext.SaveChanges();
                    }
                }
            }
        }
    }

    public class ClientAlertsLoginRequest_Job : IJob
    {
        readonly eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
        public async Task Execute(IJobExecutionContext context)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext dbContext = new ApplicationDbContext(Conn);
            var EbayStores = dbContext.EbayStores.Where(x => x.IsActive == true).ToList();
            foreach (var store in EbayStores)
            {
                if (store.SessionTimestamp < DateTime.Now.AddHours(2))
                {
                    var Response = eBayAPIsHelper.ClientAlertsLoginRequest(store);
                    if (Response != null && Response.SessionID != null)
                    {
                        store.SessionID = HttpUtility.UrlEncode(Response.SessionID);
                        store.SessionData = HttpUtility.UrlEncode(Response.SessionData);
                        store.SessionTimestamp = DateTime.Now.AddDays(1);
                        dbContext.SaveChanges();
                    }
                }
            }
        }
    }

    public class GetClientAlerts_Job : IJob
    {
        readonly ActiveListingHelper activeListingHelper = new ActiveListingHelper();
        public async Task Execute(IJobExecutionContext context)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext dbContext = new ApplicationDbContext(Conn);
            activeListingHelper.GetClientAlerts(dbContext);
        }
    }

    public class GetActiveListingJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            ActiveListingHelper activeListingHelper = new ActiveListingHelper();
            activeListingHelper.GetAndInsertEbayActiveListingByMyEbaySellingAPI("Scheduler");
        }
    }

    public class GetOrdersJob : IJob
    {
        eBaySalesOrdersDAL eBaySalesOrdersDAL = new eBaySalesOrdersDAL();

        public async Task Execute(IJobExecutionContext context)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext dbContext = new ApplicationDbContext(Conn);

            var env = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("environmentSettings")["environment"];
            if (env == ConstantHelpers.prodEnvironment)
            {
                eBaySalesOrdersDAL.GetOrders(dbContext, 200, 0);
            }
        }
    }

    public class GetOrdersWeeklyJob : IJob
    {
        readonly eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
        eBaySalesOrdersDAL eBaySalesOrdersDAL = new eBaySalesOrdersDAL();

        public async Task Execute(IJobExecutionContext context)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext dbContext = new ApplicationDbContext(Conn);

            var env = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("environmentSettings")["environment"];
            if (env == ConstantHelpers.prodEnvironment)
            {
                ConstantHelpers.ApiLogs("GetOrdersWeeklyJob", "Job Started", true);
                for (int i = 0; i < 3; i++)
                {
                    eBaySalesOrdersDAL.GetOrders(dbContext, 200, i * 200);
                }
                ConstantHelpers.ApiLogs("GetOrdersWeeklyJob", "Job Completed", true);
            }
        }
    }

    public class DeleteWeekOlderAPILogsJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            ConstantHelpers constantHelpers = new ConstantHelpers();
            constantHelpers.DeleteWeekOlderAPILogs();
        }
    }

    public class UpdateExcessQuantityListedOneBayJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext dbContext = new ApplicationDbContext(Conn);

            ConstantHelpers.ApiLogs("UpdateExcessQuantityListedOneBay", "Scheduler", true);
            eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
            _eBayAPIsHelper.UpdateExcessQuantityListedOneBay(dbContext);
        }
    }
}
