using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;

namespace Sku_scanning_app.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    public class JobsController : Controller
    {
        protected readonly ApplicationDbContext dbContext;
        //private IHubContext<chathub> _HubContext;
        string APIName = "DecreasePrice";
        string LogMessage = "";

        public static IHostingEnvironment _environment;
        public JobsController(ApplicationDbContext context, IHostingEnvironment environment/*, IHubContext<chathub> HubContext*/)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
            //_HubContext = HubContext;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ReportsPartialView()
        {
            return View();
        }
    }
}
