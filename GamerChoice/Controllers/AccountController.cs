//using JWTAuthentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Sku_scanning_app.Authentication;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace JWTAuthentication.Controllers
{
    [Route("api/account")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> userManager;
        private readonly Microsoft.AspNetCore.Identity.RoleManager<IdentityRole> roleManager;
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext dbContext;

        public AuthenticateController(Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> userManager, Microsoft.AspNetCore.Identity.RoleManager<IdentityRole> roleManager, IConfiguration configuration, ApplicationDbContext _dbContext)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            _configuration = configuration;
            dbContext = _dbContext;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(AccountHelper model)
        {
            if (model.Email.Contains("@email.com") == false)
            {
                model.Email += "@email.com";
            }
            var user = await userManager.FindByNameAsync(model.Email);
            if (user != null && await userManager.CheckPasswordAsync(user, model.Password))
            {
                var userRoles = await userManager.GetRolesAsync(user);

                var authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };

                foreach (var userRole in userRoles)
                {
                    authClaims.Add(new Claim(ClaimTypes.Role, userRole));
                }
                // code to generate jwt token 
                //var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));

                //var token = new JwtSecurityToken(
                //    issuer: _configuration["JWT:ValidIssuer"],
                //    audience: _configuration["JWT:ValidAudience"],
                //    expires: DateTime.Now.AddHours(3),
                //    claims: authClaims,
                //    signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                //    );

                //return Ok();
                if (user.Email.Contains("@email.com") == true)
                {
                    int index = user.Email.IndexOf("@");
                    if (index >= 0)
                        user.Email = user.Email.Substring(0, index);
                }
                return Ok(new
                {
                    Status = "Success",
                    Message = "Login successfull.",
                    data = user
                });
            }
            //return Unauthorized();
            return Ok(new
            {
                Status = "Error",
                Message = "Unauthorized."
            });
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register(AccountHelper model)
        {
            if (model.Email.Contains("@email.com") == false)
            {
                model.Email += "@email.com";
            }
            var userExists = await userManager.FindByNameAsync(model.Email);
            if (userExists != null)
                return StatusCode(StatusCodes.Status200OK, new Response { Status = "Error", Message = "User already exists!" });

            var MaxUserUniqueId = userManager.Users.Max(x => x.UserUniqueId);

            int maxId = Convert.ToInt32(MaxUserUniqueId);
            if (maxId == null)
            {
                maxId = 1;
            }
            else
            {
                maxId += 1;
            }
            ApplicationUser user = new ApplicationUser()
            {
                Email = model.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
                UserName = model.Email
            };
            var result = await userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return StatusCode(StatusCodes.Status200OK, new Response { Status = "Error", Message = "User creation failed! Please check user details and try again." });

            var User = userManager.Users.Where(x => x.Id == user.Id).FirstOrDefault();
            User.User_name = model.UserName;
            User.UserType = model.UserType;
            User.UserUniqueId = GetThreeDigitIdString(maxId.ToString());
            await userManager.UpdateAsync(User);
            await dbContext.SaveChangesAsync();
            if (user.Email.Contains("@email.com") == true)
            {
                int index = user.Email.IndexOf("@");
                if (index >= 0)
                    user.Email = user.Email.Substring(0, index);
            }
            return Ok(new Response { Status = "Success", Message = "User created successfully!", data = User });
        }


        [HttpGet]
        [Route("GetAllUsers")]
        public async Task<object> GetAllUsers(int pageNumber, int pageSize)
        {
            var users = userManager.Users.Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToList();
            if (users != null && users.Count > 0)
            {
                foreach (var user in users)
                {
                    if (user.Email.Contains("@email.com") == true)
                    {
                        int index = user.Email.IndexOf("@");
                        if (index >= 0)
                            user.Email = user.Email.Substring(0, index);
                    }
                }
            }
            return users;
        }

        [HttpGet]
        [Route("GetUserByUserName")]
        public object GetUserByUserName(string username)
        {
            var users = userManager.Users.Where(x => x.Email.Contains(username) == true).Select(x => x.Email).ToList();
            if (users != null && users.Count > 0)
            {
                for (int i = 0; i < users.Count; i++)
                {
                    if (users[i].Contains("@email.com") == true)
                    {
                        int index = users[i].IndexOf("@");
                        if (index >= 0)
                            users[i] = users[i].Substring(0, index);
                    }
                }
            }
            return users;
        }

        [HttpPost]
        [Route("UpdateUserInfo")]
        public async Task<object> UpdateUserInfo(AccountHelper model)
        {
            try
            {
                if (model.Email.Contains("@email.com") == false)
                {
                    model.Email += "@email.com";
                }
                var User = userManager.Users.Where(x => x.Email == model.Email).FirstOrDefault();
                if (User != null)
                {
                    if (model.NewEmail != null && model.NewEmail.Contains("@email.com") == false)
                    {
                        model.NewEmail += "@email.com";
                        var tempUser = userManager.Users.Where(x => x.Email == model.NewEmail).FirstOrDefault();
                        if (tempUser == null)
                        {
                            User.Email = model.NewEmail;
                            User.UserName = model.NewEmail;
                            User.NormalizedUserName = model.NewEmail.ToUpper();
                            User.NormalizedEmail = model.NewEmail.ToUpper();
                            if (User.Email.Contains("@email.com") == true)
                            {
                                int index = User.Email.IndexOf("@");
                                if (index >= 0)
                                    User.Email = User.Email.Substring(0, index);
                            }
                        }
                        else
                        {
                            return Ok(new
                            {
                                Status = "Error",
                                Message = "Can not update username as it already exists.",
                                data = User
                            });
                        }
                    }
                    if (model.UserName != null)
                    {
                        User.User_name = model.UserName;
                    }
                    if (model.UserType != null)
                    {
                        User.UserType = model.UserType;
                    }
                    if (model.Password != null)
                    {
                        var hasher = new PasswordHasher<IdentityUser>();
                        IdentityUser identityUser = new IdentityUser(model.Email);
                        var HashedPassword = hasher.HashPassword(identityUser, model.Password);
                        User.PasswordHash = HashedPassword;
                    }
                    if (model.IsBlocked != null)
                    {
                        User.IsBlocked = (bool)model.IsBlocked;
                    }
                    await userManager.UpdateAsync(User);
                    await dbContext.SaveChangesAsync();

                    return Ok(new
                    {
                        Status = "Success",
                        Message = "Updated successfully",
                        data = User
                    });
                }
                else
                {
                    return Ok(new
                    {
                        Status = "Error",
                        Message = "Invalid User Name.",
                        data = User
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    Status = "Error",
                    Message = "There is some problem in updating the data",
                    data = User
                });
            }
        }

        [HttpPost]
        [Route("DeleteUserInfo")]
        public async Task<object> DeleteUserInfo(AccountHelper model)
        {
            try
            {
                if (model.Email.Contains("@email.com") == false)
                {
                    model.Email += "@email.com";
                }
                var User = userManager.Users.Where(x => x.Email == model.Email).FirstOrDefault();

                await userManager.DeleteAsync(User);
                await dbContext.SaveChangesAsync();
                return Ok(new
                {
                    Status = "Success",
                    Message = "Deleted successfully.",
                    data = User
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    Status = "Error",
                    Message = "Invalid User Name.",
                    data = ""
                });
            }
        }

        [HttpPost]
        [Route("AddOrUpdatePrinterSettings")]
        public Object AddOrUpdatePrinterSettings(UserPrinterSettings userPrinterSettingsObj)
        {

            var settings = dbContext.UserPrinterSettings.Where(x => x.UserId == userPrinterSettingsObj.UserId && x.PrinterType == userPrinterSettingsObj.PrinterType).FirstOrDefault();
            if (settings == null)
            {
                var NewSettings = new UserPrinterSettings
                {
                    UserId = userPrinterSettingsObj.UserId,
                    Port = userPrinterSettingsObj.Port,
                    IP = userPrinterSettingsObj.IP,
                    DPI = userPrinterSettingsObj.DPI,
                    PrintWith = userPrinterSettingsObj.PrintWith,
                    Printer = userPrinterSettingsObj.Printer,
                    PrinterType = userPrinterSettingsObj.PrinterType
                };
                dbContext.UserPrinterSettings.Add(NewSettings);
                dbContext.SaveChanges();
            }
            else
            {
                settings.Port = userPrinterSettingsObj.Port ?? settings.Port;
                settings.IP = userPrinterSettingsObj.IP ?? settings.IP;
                settings.DPI = userPrinterSettingsObj.DPI ?? settings.DPI;
                settings.PrintWith = userPrinterSettingsObj.PrintWith ?? settings.PrintWith;
                settings.Printer = userPrinterSettingsObj.Printer ?? settings.Printer;
                settings.PrinterType = userPrinterSettingsObj.PrinterType ?? settings.PrinterType;

                dbContext.SaveChanges();
            }
            var settings_list = dbContext.UserPrinterSettings.Where(x => x.UserId == userPrinterSettingsObj.UserId).ToList();
            return Ok(new Response { Status = "Success", Message = "Printer settings Added/Updated successfully!", data = settings_list });
        }

        [HttpPost]
        [Route("UpdateUserPickupOrder")]
        public Object UpdateUserPickupOrder(UserSettingsForPickingHelper UserSettingsObj)
        {

            var settings = dbContext.UserSettingsForPicking.Where(x => x.UserId == UserSettingsObj.UserId).FirstOrDefault();
            if (settings != null)
            {
                settings.PickingOrder = UserSettingsObj.PickingOrder ?? settings.PickingOrder;
                if (UserSettingsObj.PickingType.ToString() == null)
                {
                    UserSettingsObj.PickingType = 0;
                }
                settings.PickingType = UserSettingsObj.PickingType;
                
                settings.UpdatedDateTime =(DateTime)UserSettingsObj.UpdatedDateTime;

                dbContext.SaveChanges();
            }
            else
            {
                UserSettingsForPicking ObjUserSettingsForPicking = new UserSettingsForPicking();
                ObjUserSettingsForPicking.PickingOrder = UserSettingsObj.PickingOrder;
                ObjUserSettingsForPicking.UserId = UserSettingsObj.UserId;
                if (UserSettingsObj.PickingType.ToString() == null)
                {
                    UserSettingsObj.PickingType = 0;
                }
                ObjUserSettingsForPicking.PickingType = UserSettingsObj.PickingType;

                ObjUserSettingsForPicking.AddedDateTime = (DateTime)UserSettingsObj.AddedDateTime;
                dbContext.UserSettingsForPicking.Add(ObjUserSettingsForPicking);   
                dbContext.SaveChanges();
            }

            var settings_list = dbContext.UserSettingsForPicking.Where(x => x.UserId == UserSettingsObj.UserId).ToList();
            List<UserPrinterSettingsPickingHelper> lst = new List<UserPrinterSettingsPickingHelper>();
            var Result = dbContext.UserPrinterSettings.Where(x => x.UserId == UserSettingsObj.UserId).ToList();
            if (Result != null && Result.Count > 0)
            {
                foreach (var item in Result)
                {
                    UserPrinterSettingsPickingHelper ObjUserPrinterSettingsPickingHelper = new UserPrinterSettingsPickingHelper();
                    ObjUserPrinterSettingsPickingHelper.UserId = item.UserId;
                    ObjUserPrinterSettingsPickingHelper.Id = item.Id;
                    ObjUserPrinterSettingsPickingHelper.Port = item.Port;
                    ObjUserPrinterSettingsPickingHelper.IP = item.IP;
                    ObjUserPrinterSettingsPickingHelper.PrintWith = item.PrintWith;
                    ObjUserPrinterSettingsPickingHelper.DPI = item.DPI;
                    ObjUserPrinterSettingsPickingHelper.Printer = item.Printer;
                    ObjUserPrinterSettingsPickingHelper.PrinterType = item.PrinterType;
                    ObjUserPrinterSettingsPickingHelper.PickingOrder = item.PickingOrder;
                    ObjUserPrinterSettingsPickingHelper.AddedDateTime = item.AddedDateTime;
                    ObjUserPrinterSettingsPickingHelper.UpdatedDateTime = item.UpdatedDateTime;
                    var PickingSettings = dbContext.UserSettingsForPicking.Where(x => x.UserId == UserSettingsObj.UserId).FirstOrDefault();
                    if (PickingSettings != null)
                    {
                        ObjUserPrinterSettingsPickingHelper.PickingOrderBy = PickingSettings.PickingOrder;
                        ObjUserPrinterSettingsPickingHelper.PickingOrderType = PickingSettings.PickingType;
                    }
                    else
                    {
                        ObjUserPrinterSettingsPickingHelper.PickingOrderBy = "asc";
                        ObjUserPrinterSettingsPickingHelper.PickingOrderType = 0;
                    }
                    lst.Add(ObjUserPrinterSettingsPickingHelper);

                }

            }
            return Ok(new Response { Status = "Success", Message = "Printer settings Added/Updated successfully!", data = lst });
        }

        [HttpGet]
        [Route("GetPrinterSettings")]
        public Object GetPrinterSettings(string UserId)
        {
            List<UserPrinterSettingsPickingHelper> lst = new List<UserPrinterSettingsPickingHelper>();
            var settings = dbContext.UserPrinterSettings.Where(x => x.UserId == UserId).ToList();
            if (settings!=null && settings.Count>0)
            {
                foreach (var item in settings)
                {
                    UserPrinterSettingsPickingHelper ObjUserPrinterSettingsPickingHelper = new UserPrinterSettingsPickingHelper();
                    ObjUserPrinterSettingsPickingHelper.UserId = item.UserId;
                    ObjUserPrinterSettingsPickingHelper.Id = item.Id;
                    ObjUserPrinterSettingsPickingHelper.Port = item.Port;
                    ObjUserPrinterSettingsPickingHelper.IP = item.IP;
                    ObjUserPrinterSettingsPickingHelper.PrintWith = item.PrintWith;
                    ObjUserPrinterSettingsPickingHelper.DPI = item.DPI;
                    ObjUserPrinterSettingsPickingHelper.Printer = item.Printer;
                    ObjUserPrinterSettingsPickingHelper.PrinterType = item.PrinterType;
                    ObjUserPrinterSettingsPickingHelper.PickingOrder = item.PickingOrder;
                    ObjUserPrinterSettingsPickingHelper.AddedDateTime = item.AddedDateTime;
                    ObjUserPrinterSettingsPickingHelper.UpdatedDateTime = item.UpdatedDateTime;
                    var PickingSettings = dbContext.UserSettingsForPicking.Where(x => x.UserId == UserId).FirstOrDefault();
                    if (PickingSettings!=null)
                    {
                        ObjUserPrinterSettingsPickingHelper.PickingOrderBy = PickingSettings.PickingOrder;
                        ObjUserPrinterSettingsPickingHelper.PickingOrderType = PickingSettings.PickingType;
                    }
                    else
                    {
                        ObjUserPrinterSettingsPickingHelper.PickingOrderBy = "asc";
                        ObjUserPrinterSettingsPickingHelper.PickingOrderType = 0;
                    }
                    lst.Add(ObjUserPrinterSettingsPickingHelper);

                }
               
            }
            return Ok(new Response { Status = "Success", data = lst });
        }

        public class Response
        {
            public string Status { get; set; }
            public string Message { get; set; }
            public Object data { get; set; }
        }

        public string GetThreeDigitIdString(string Id)
        {
            if (Id != null)
            {
                if (Id.Length < 3)
                {
                    int currnetLenght = Id.Length;
                    int RemainingLength = 3 - currnetLenght;
                    for (int i = 0; i < RemainingLength; i++)
                    {
                        Id = 0 + Id;
                    }
                }
            }
            return Id;
        }
    }
}