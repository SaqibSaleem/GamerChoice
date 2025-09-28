using Microsoft.Extensions.Configuration;
using Quartz;
using Quartz.Impl;
using Sku_scanning_app.Data;
using System;
using System.Linq;

namespace Sku_scanning_app.Models.JobSchedular
{
    public class StartScheduling
    {
        public static void StartGetActiveListingJob()
        {
            Settings settings = new Settings();
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext dbContext = new ApplicationDbContext(Conn);
            IScheduler scheduler = (IScheduler)StdSchedulerFactory.GetDefaultScheduler().Result;
            scheduler.Start();
            #region Get Tokens Jobs
            IJobDetail jobGetAccess_token = JobBuilder.Create<GetAccess_tokenJob>().WithIdentity("jobGetAccess_token", "GetAccess_token").Build();
            ITrigger triggerGetAccess_token = TriggerBuilder.Create()
                .WithDailyTimeIntervalSchedule
                  (s =>
                     s.WithIntervalInMinutes(55).OnEveryDay()
                    .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
                  )
                .Build();
            scheduler.ScheduleJob(jobGetAccess_token, triggerGetAccess_token);

            //IJobDetail ClientAlertsAuthToken_Job = JobBuilder.Create<GetClientAlertsAuthToken_Job>().WithIdentity("jobClientAlertsAuthToken", "GetClientAlertsAuthToken_Job").Build();
            //ITrigger triggerClientAlertsAuthToken_Job = TriggerBuilder.Create()
            //    .WithDailyTimeIntervalSchedule
            //      (s =>
            //         s.WithIntervalInMinutes(10).OnEveryDay()
            //        .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
            //      )
            //    .Build();
            //scheduler.ScheduleJob(ClientAlertsAuthToken_Job, triggerClientAlertsAuthToken_Job);

            //IJobDetail ClientAlertsLoginRequest_Job = JobBuilder.Create<ClientAlertsLoginRequest_Job>().WithIdentity("jobClientAlertsLoginRequest", "ClientAlertsLoginRequest_Job").Build();
            //ITrigger triggerClientAlertsLoginRequest_Job = TriggerBuilder.Create()
            //    .WithDailyTimeIntervalSchedule
            //      (s =>
            //         s.WithIntervalInMinutes(10).OnEveryDay()
            //        .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
            //      )
            //    .Build();
            //scheduler.ScheduleJob(ClientAlertsLoginRequest_Job, triggerClientAlertsLoginRequest_Job);
            #endregion

            #region RefreshScrappedData
            IJobDetail jobRefreshScrappedData = JobBuilder.Create<RefreshScrappingJob>().WithIdentity("jobRefreshScrappedData", "RefreshScrappingJob").Build();
            var interval = dbContext.Settings.Where(x => x.Id == 4).FirstOrDefault();

            ITrigger triggerJobRefreshScrappedData = TriggerBuilder.Create()
                .WithDailyTimeIntervalSchedule
                  (s =>
                     s.WithIntervalInHours(interval!=null?interval.ScheduleTime:24).OnEveryDay()
                    .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
                  )
                .Build();
            scheduler.ScheduleJob(jobRefreshScrappedData, triggerJobRefreshScrappedData);

            #endregion
            
            #region Get Client Alerts Job
            //IJobDetail jobGetClientAlerts = JobBuilder.Create<GetClientAlerts_Job>().WithIdentity("jobGetClientAlerts", "GetClientAlerts").Build();
            //ITrigger triggerGetClientAlerts = TriggerBuilder.Create()
            //    .WithDailyTimeIntervalSchedule
            //      (s =>
            //         s.WithIntervalInMinutes(5).OnEveryDay()
            //        .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
            //      )
            //    .Build();
            //scheduler.ScheduleJob(jobGetClientAlerts, triggerGetClientAlerts);
            #endregion

            #region Get Orders Job
            IJobDetail getOrdersJob = JobBuilder.Create<GetOrdersJob>().WithIdentity("getOrdersJob", "OrdersJob").Build();
            ITrigger triggerOrders = TriggerBuilder.Create()
                .WithDailyTimeIntervalSchedule
                  (s =>
                     s.WithIntervalInMinutes(5)
                    .OnEveryDay()
                    .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
                  )
                .Build();
            scheduler.ScheduleJob(getOrdersJob, triggerOrders);
            
            IJobDetail getOrdersWeeklyJob = JobBuilder.Create<GetOrdersWeeklyJob>().WithIdentity("getOrdersWeeklyJob", "triggerOrdersWeekly").Build();
            ITrigger triggerOrdersWeekly = TriggerBuilder.Create()
                .WithIdentity("getOrdersWeeklyJob", "triggerOrdersWeekly")
                .WithCronSchedule("0 0 6 ? * MON")
                .ForJob("getOrdersWeeklyJob", "triggerOrdersWeekly")
                .Build();
            scheduler.ScheduleJob(getOrdersWeeklyJob, triggerOrdersWeekly);
            #endregion

            #region Refresh Active Listing Job
            IJobDetail jobActiveListing = JobBuilder.Create<GetActiveListingJob>().WithIdentity("jobActiveListing", "ActiveListing").Build();
            ITrigger triggerActiveListing = TriggerBuilder.Create()
                .WithDailyTimeIntervalSchedule
                  (s =>
                     s.OnEveryDay().WithIntervalInHours(2)
                    .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
                  )
                .Build();
            scheduler.ScheduleJob(jobActiveListing, triggerActiveListing);
            #endregion

            #region Delete Week Older APILogs
            IJobDetail jobDeleteWeekOlderAPILogs = JobBuilder.Create<DeleteWeekOlderAPILogsJob>().WithIdentity("jobDeleteWeekOlderAPILogs", "DeleteWeekOlderAPILogs").Build();
            ITrigger triggerDeleteWeekOlderAPILogs = TriggerBuilder.Create()
                .WithDailyTimeIntervalSchedule
                  (s => s.OnEveryDay()
                    .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
                  )
                .Build();
            scheduler.ScheduleJob(jobDeleteWeekOlderAPILogs, triggerDeleteWeekOlderAPILogs);
            #endregion

            #region Update Excess Quantity Listed On eBay
            IJobDetail jobUpdateExcessQuantityListedOnEbay = JobBuilder.Create<UpdateExcessQuantityListedOneBayJob>().WithIdentity("jobUpdateExcessQuantityListedOnEbay", "UpdateExcessQuantityListedOnEbay").Build();
            ITrigger triggerUpdateExcessQuantityListedOnEbay = TriggerBuilder.Create()
                .WithDailyTimeIntervalSchedule
                  (s => s.OnEveryDay()
                  .WithIntervalInHours(3)
                    .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
                  )
                .Build();
            scheduler.ScheduleJob(jobUpdateExcessQuantityListedOnEbay, triggerUpdateExcessQuantityListedOnEbay);
            #endregion
        }
    }
}
