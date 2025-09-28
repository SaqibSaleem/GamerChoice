using Microsoft.AspNetCore.Hosting;
using Sku_scanning_app.Data;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.BL
{
    public class ManifestDB_BL
    {
        public static ApplicationDbContext dbContext;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ManifestDB_BL(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context)
        {
            dbContext = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public static void SendProgress(string progressMessage, int progressCount, int totalItems)
        {
            //IN ORDER TO INVOKE SIGNALR FUNCTIONALITY DIRECTLY FROM SERVER SIDE WE MUST USE THIS
            //var hubContext = GlobalHost.ConnectionManager.GetHubContext<ProgressHub>();

            //CALCULATING PERCENTAGE BASED ON THE PARAMETERS SENT


            //PUSHING DATA TO ALL CLIENTS
            //hubContext.Clients.All.Send("addprogress", progressMessage, "" + progressCount + "" + "%");
        }
    }
}
