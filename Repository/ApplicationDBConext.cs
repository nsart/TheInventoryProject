using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using InventoryRepository.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository
{
    public class ApplicationDBConext : IdentityDbContext
    {
        public ApplicationDBConext(DbContextOptions<ApplicationDBConext> options) : base(options){ }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);
        }


        public DbSet<InventoryRepository.Models.ApplicationUser> ApplicationUser { get; set; }

        public DbSet<UserProfile> UserProfile { get; set; }


        public DbSet<Branch> Branch { get; set; }


        public DbSet<Customer> Customer { get; set; }

        public DbSet<CustomerType> CustomerType { get; set; }
        public DbSet<Order> Order { get; set; }


        public DbSet<Product> Product { get; set; }


        public DbSet<PurchaseOrder> PurchaseOrder { get; set; }

        public DbSet<PurchaseOrderLine> PurchaseOrderLine { get; set; }
        public DbSet<SalesOrder> SalesOrder { get; set; }

        public DbSet<SalesOrderLine> SalesOrderLine { get; set; }


        public DbSet<Shipment> Shipment { get; set; }


        public DbSet<UnitOfMeasure> UnitOfMeasure { get; set; }

        public DbSet<Vendor> Vendor { get; set; }
        public DbSet<Warehouse> Warehouse { get; set; }
    }
}
