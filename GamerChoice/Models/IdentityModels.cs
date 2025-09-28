//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Sku_scanning_app.Models
//{
//	//public class ApplicationUser : IdentityUser
//	//{ 
//	//	public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
//	//	{
//	//		// Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
//	//		var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
//	//		// Add custom user claims here
//	//		return userIdentity;
//	//	}
//	//}

//	public class ApplicationDbContext : DbContext
//	{
//		//public ApplicationDbContext()
//		//	: base("DefaultConnection", throwIfV1Schema: false)
//		//{
//		//}

//		//protected override void OnModelCreating(DbModelBuilder modelBuilder)
//		//{
//		//	base.OnModelCreating(modelBuilder);
//		//	modelBuilder.Entity<ClipItem>().HasMany(s => s.FavouriteClips).WithRequired(s => s.Clip).WillCascadeOnDelete(true);
//		//}

//		//public static ApplicationDbContext Create()
//		//{
//		//	return new ApplicationDbContext();
//		//}

//		public DbSet<Products> Products { get; set; } 
//	}
//}
