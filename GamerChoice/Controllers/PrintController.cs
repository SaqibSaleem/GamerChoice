using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Sku_scanning_app.Models;

namespace Sku_scanning_app.Controllers
{
    [Route("api/PrintImages")]
    [ApiController]
    public class PrintController : ControllerBase
    {
        private IHubContext<chathub> HubContext { get; set; }

        public PrintController(IHubContext<chathub> hubcontext)
        {
            HubContext = hubcontext;
        }

        [Route("Print1")]
        [HttpPost]
        public async void Print1(SKUs SKUsList)
        {
            await this.HubContext.Clients.All.SendAsync("Print1", SKUsList.SKUsList, SKUsList.dpi, "Test");
        }

        [Route("Print2")]
        [HttpPost]
        public async void Print2(SKUs SKUsList)
        {
            await this.HubContext.Clients.All.SendAsync("Print2", SKUsList.SKUsList, SKUsList.dpi, "Test");
        }

        [Route("Print3")]
        [HttpPost]
        public async void Print3(SKUs SKUsList)
        {
            await this.HubContext.Clients.All.SendAsync("Print3", SKUsList.SKUsList, SKUsList.dpi, "Test");
        }

        public class SKUs
        {
            public List<string> SKUsList { get; set; }
            public int dpi { get; set; }
        }
    }
}
