//using Quartz;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Sku_scanning_app.Controllers;
//using Sku_scanning_app.Data;
//using Microsoft.Extensions.Configuration;
//using System.Configuration;
//namespace Sku_scanning_app.Models.JobSchedular
//{
//    public class JobExpiredScheduler : IJob
//    {
        

//        //public void Execute1(IJobExecutionContext context)
//        //{
//        //    ScheduleAddJob obj = new ScheduleAddJob();
//        //    obj.AddJob();
//        //}

//        public async Task Execute(IJobExecutionContext context)
//        {

//            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
//            ApplicationDbContext dbContext = new ApplicationDbContext(Conn); 
//            ScheduleAddJob objScheduleAddJob = new ScheduleAddJob();
//            objScheduleAddJob.AddJob(dbContext);
//            objScheduleAddJob.CancelOrders(dbContext);

//            //UnshippedController.StartScheduler();
//            //ScheduleAddJob obj = new ScheduleAddJob();
//            //obj.AddJob();
//        }
//        //Task IJob.Execute2(IJobExecutionContext context)
//        //{
//        //    ScheduleAddJob obj = new ScheduleAddJob();
//        //    await obj.AddJob();
            
//        //}
//    }
    
//}
