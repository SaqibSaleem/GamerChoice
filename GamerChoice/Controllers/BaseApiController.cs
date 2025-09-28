using Sku_scanning_app.Data;
using System;
using System.Linq;
using System.Security.Claims;
using System.Web.Http;

namespace SkuScanningApp.Controllers
{
 
	public class BaseApiController : ApiController
	{
		     [Obsolete]
		protected readonly ApplicationDbContext _context;

        [Obsolete]
        public BaseApiController(ApplicationDbContext context)
		{
			_context = context;
		}

		/// <summary>
		/// Get UserId of authorized user
		/// </summary>
		/// <returns></returns>
		protected string GetClaimUserId()
		{
			var claims = ((ClaimsIdentity)User.Identity).Claims;
			var claim = claims.FirstOrDefault();
			var userId = claim.Value;
			return userId;
		}
	}
}