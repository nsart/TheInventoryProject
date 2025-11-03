using InventoryRepository;
using InventoryRepository.Models;
using InventoryRepository.Models.Extentions;
using InventoryRepository.Models.ViewModels;
using InventoryRepository.Paging;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace InventoryServices
{
    public class Dbinitializer : IDbinitializer
    {        
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IRoles _roles;
        private SuperAdmin _superAdmin;
        private ApplicationDBConext _context;

        public Dbinitializer(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IOptions<SuperAdmin> superAdmin, IRoles roles, ApplicationDBConext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _superAdmin = superAdmin.Value;
            _roles = roles;
            _context = context;
        }

        public async Task CreateSuperAdmin()
        {
            try
            {
                await _roles.CreateNewRoleAsync();
                ApplicationUser user = new ApplicationUser();
                user.Email = _superAdmin.Email;
                user.UserName = "admin";
                user.EmailConfirmed = true;
                var response = await _userManager.CreateAsync(user, _superAdmin.Password);
                if (response.Succeeded)
                {
                    UserProfile profile = new UserProfile();
                    profile.FirstName = "Admin";
                    profile.LastName = "Admin";
                    profile.Email = user.Email;
                    profile.ApplicationUserId = user.Id;
                    profile.Password = user.PasswordHash;
                    profile.ConfirmPassword = user.PasswordHash;
                    await _context.UserProfile.AddAsync(profile);
                    await _context.SaveChangesAsync();
                    await _roles.AddRoleAsync(user.Id);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task InitApplicationData()
        {
            try
            {

                await _context.Branch.AddAsync(new Branch { BranchName = "Default" });
                await _context.SaveChangesAsync();

                await _context.Warehouse.AddAsync(new Warehouse { WarehouseName = "Default" });
                await _context.SaveChangesAsync();

                await _context.UnitOfMeasure.AddAsync(new UnitOfMeasure { UnitOfMeasureName = "PCS" });
                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                List<Product> products = new List<Product>() {
                    new Product{ProductName = "Chai"},
                    new Product{ProductName = "Chang"},
                    new Product{ProductName = "Aniseed Syrup"},
                    new Product{ProductName = "Chef Anton's Cajun Seasoning"},
                    new Product{ProductName = "Chef Anton's Gumbo Mix"},
                    new Product{ProductName = "Grandma's Boysenberry Spread"},
                    new Product{ProductName = "Uncle Bob's Organic Dried Pears"},
                    new Product{ProductName = "Northwoods Cranberry Sauce"},
                    new Product{ProductName = "Mishi Kobe Niku"},
                    new Product{ProductName = "Ikura"},
                    new Product{ProductName = "Queso Cabrales"},
                    new Product{ProductName = "Queso Manchego La Pastora"},
                    new Product{ProductName = "Konbu"},
                    new Product{ProductName = "Tofu"},
                    new Product{ProductName = "Genen Shouyu"},
                    new Product{ProductName = "Pavlova"},
                    new Product{ProductName = "Alice Mutton"},
                    new Product{ProductName = "Carnarvon Tigers"},
                    new Product{ProductName = "Teatime Chocolate Biscuits"},
                    new Product{ProductName = "Sir Rodney's Marmalade"}

                };
                await _context.Product.AddRangeAsync(products);
                await _context.SaveChangesAsync();

                await _context.CustomerType.AddAsync(new CustomerType { CustomerTypeName = "Default" });
                await _context.SaveChangesAsync();
                var tmpcusttype = _context.CustomerType.FirstOrDefault();
                int id_custtype = (tmpcusttype != null) ? tmpcusttype.CustomerTypeId : 1;
                List<Customer> customers = new List<Customer>() {
                    new Customer{CustomerName = "Hanari Carnes", Address = "Rua do Paço, 67", CustomerTypeId = id_custtype, City ="Vancouver", State="Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor4@mail.com", ContactPerson = "Adel Wilson"},
                    new Customer{CustomerName = "HILARION-Abastos", Address = "Carrera 22 con Ave. Carlos Soublette #8-35",CustomerTypeId = id_custtype, City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor4@mail.com", ContactPerson = "Adel Wilson" },
                    new Customer{CustomerName = "Hungry Coyote Import Store", Address = "City Center Plaza 516 Main St.", CustomerTypeId = id_custtype},
                    new Customer{CustomerName = "Hungry Owl All-Night Grocers", Address = "8 Johnstown Road", CustomerTypeId = id_custtype, City ="Vancouver", State="Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor4@mail.com", ContactPerson = "Adel Wilson"},
                    new Customer{CustomerName = "Island Trading", Address = "Garden House Crowther Way", CustomerTypeId = id_custtype, City ="Vancouver", State="Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor4@mail.com", ContactPerson = "Adel Wilson"},
                    new Customer{CustomerName = "Königlich Essen", Address = "Maubelstr. 90", CustomerTypeId = id_custtype, City = "Vancouver", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor4@mail.com", ContactPerson = "Adel Wilson"},
                    new Customer{CustomerName = "La corne d'abondance", Address = "67, avenue de l'Europe", CustomerTypeId = id_custtype, City = "Vancouver", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor4@mail.com", ContactPerson = "Adel Wilson"},
                    new Customer{CustomerName = "La maison d'Asie", Address = "1 rue Alsace-Lorraine", CustomerTypeId = id_custtype, City = "Vancouver", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor4@mail.com", ContactPerson = "Adel Wilson"},
                    new Customer{CustomerName = "Laughing Bacchus Wine Cellars", Address = "1900 Oak St.", CustomerTypeId = id_custtype, City = "Vancouver", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor4@mail.com", ContactPerson = "Adel Wilson"}              
                };
                await _context.Customer.AddRangeAsync(customers);
                await _context.SaveChangesAsync();

                List<Vendor> vendors = new List<Vendor>() {
                    new Vendor{VendorName = "Exotic Liquids", Address = "49 Gilbert St.",City ="Vancouver", State="Washington State", ZipCode="V5G 4V4", Phone="845-23-395", Email="vendor1@mail.com", ContactPerson="Adel Wilson"},
                    new Vendor{VendorName = "New Orleans Cajun Delights", Address = "P.O. Box 78934",City ="Virginia", State="Virginia State", ZipCode="V5G 4V4", Phone="845-23-395", Email="vendor2@mail.com", ContactPerson="Duck Sovin"},
                    new Vendor{VendorName = "Grandma Kelly's Homestead", Address = "707 Oxford Rd.",City ="Shelton", State="Connectikut State", ZipCode="V5G 4V4", Phone="845-23-395", Email="vendor2@mail.com", ContactPerson="Adel Wilson"},
                    new Vendor{VendorName = "Tokyo Traders", Address = "9-8 Sekimai Musashino-shi",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor3@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Cooperativa de Quesos 'Las Cabras'", Address = "Calle del Rosal 4",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor1@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Mayumi's", Address = "92 Setsuko Chuo-ku",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor4@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Pavlova, Ltd.", Address = "74 Rose St. Moonie Ponds",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor5@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Specialty Biscuits, Ltd.", Address = "29 King's Way",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor6@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "PB Knäckebröd AB", Address = "Kaloadagatan 13",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor7@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Refrescos Americanas LTDA", Address = "Av. das Americanas 12.890",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor8@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Heli Süßwaren GmbH & Co. KG", Address = "Tiergartenstraße 5",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor9@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Plutzer Lebensmittelgroßmärkte AG", Address = "Bogenallee 51",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor10@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Nord-Ost-Fisch Handelsgesellschaft mbH", Address = "Frahmredder 112a",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor11@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Formaggi Fortini s.r.l.", Address = "Viale Dante, 75",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor12@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Norske Meierier", Address = "Hatlevegen 5",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor13@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Bigfoot Breweries", Address = "3400 - 8th Avenue Suite 210",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor14@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Svensk Sjöföda AB", Address = "Brovallavägen 231",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor15@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "Aux joyeux ecclésiastiques", Address = "203, Rue des Francs-Bourgeois",City ="Virginia", State = "Washington State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor16@mail.com", ContactPerson = "Adel Wilson"},
                    new Vendor{VendorName = "New England Seafood Cannery", Address = "Order Processing Dept. 2100 Paul Revere Blvd.",City ="New York", State = "New York State", ZipCode = "V5G 4V4", Phone = "845-23-395", Email = "vendor1@mail.com", ContactPerson = "Adel Wilson"}                   
    };
                await _context.Vendor.AddRangeAsync(vendors);
                await _context.SaveChangesAsync();

            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
