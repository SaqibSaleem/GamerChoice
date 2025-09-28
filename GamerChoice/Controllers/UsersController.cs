//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Sku_scanning_app.Data;
//using Sku_scanning_app.Models;

//namespace Sku_scanning_app.Controllers
//{
//    [Route("api/users")]
//    [ApiController]
//    public class UsersController : ControllerBase
//    {
//        protected readonly ApplicationDbContext dbContext;

//        public UsersController(ApplicationDbContext DbContext)
//        {
//            dbContext = DbContext;
//        }

//        [Route("CreateUser")]
//        [HttpPost]
//        public object AddUser(Users users)
//        {
//            try
//            {
//                var NewUser = new Users()
//                {
//                    userEmail = users.userEmail,
//                    Username = users.Username
//                };
//                dbContext.Users.Add(NewUser);
//                dbContext.SaveChanges();
//                var Id = NewUser.Id;
//                return dbContext.Users.Where(x => x.Id == Id).FirstOrDefault();
//            }
//            catch(Exception ex)
//            {
//                return false;
//            }
//        }

//        [Route("GetUserByEmail")]
//        [HttpGet]
//        public object GetUserByEmail(string Email)
//        {
//            try
//            { 
//                return dbContext.Users.Where(x => x.userEmail == Email).FirstOrDefault();
//            }
//            catch (Exception ex)
//            {
//                return false;
//            }
//        }
//    }
//}
