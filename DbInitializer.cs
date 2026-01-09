using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartSolution.Application.CommonFolder.Interfaces;
using SmartSolution.Application.CommonFolder.Utility;
using SmartSolution.Application.Services.Interface;
using SmartSolution.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smartsolution.Infrastructure.Data
{
    public class DbInitializer : IDbInitializer
    {
        
        
        private readonly UserManager<ApplicationUser> _userManager;
        
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _db;

        public DbInitializer(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext db)
        {
            _roleManager = roleManager;
            
            _userManager = userManager;
            _db = db;

        }
        
        public void Initialize()
        {
            try
            {
                if(_db.Database.GetPendingMigrations().Count() > 0)
                {
                    _db.Database.Migrate();
                }
                if (!_roleManager.RoleExistsAsync(SD.Role_Admin).GetAwaiter().GetResult())
                {
                    _roleManager.CreateAsync(new IdentityRole(SD.Role_Admin)).Wait();
                    _roleManager.CreateAsync(new IdentityRole(SD.Role_TravelAgency)).Wait();
                    _roleManager.CreateAsync(new IdentityRole(SD.Role_Customer)).Wait();

                    _userManager.CreateAsync(new ApplicationUser
                    {
                        UserName = "ranahuzaifagee@gmail.com",
                        Email = "ranahuzaifagee@gmail.com",
                        FirstName = "Rana",
                        LastName = "Huzaifa",
                        NormalizedEmail = "RANAHUZAIFAGEE@GMAIL.COM",
                        NormalizedUserName = "RANAHUZAIFAGEE@GMAIL.COM",
                        PhoneNumber = "03234520009",
                        CNIC_Passport = "3520187558795",
                    }, "Hifarana1@").GetAwaiter().GetResult();

                    
                    ApplicationUser user = _db.ApplicationUsers.FirstOrDefault(u => u.Email == "ranahuzaifagee@gmail.com");
                    _userManager.AddToRoleAsync(user, SD.Role_Admin).GetAwaiter().GetResult();
                }
                
            }
            catch(Exception e)
            {
                throw;
            }
        }
    }
}
