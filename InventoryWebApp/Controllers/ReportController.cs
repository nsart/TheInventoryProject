using InventoryRepository;
using InventoryServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryWebApp.Models;

namespace InventoryWebApp.Controllers
{
    public class ReportController : Controller
    {
        private IPurchaseOrderLineRepo _purchaseOrderLineRepo;
        private IPurchaseOrderRepo _purchaseOrderRepo;
        private IProductRepo _productRepo;
        private ISalesOrderLineRepo _salesOrderLineRepo;
        private ISalesOrderRepo _salesOrderRepo;
        private ApplicationDBConext _context;

        public ReportController(IPurchaseOrderLineRepo purchaseOrderLineRepo, IPurchaseOrderRepo purchaseOrderRepo, IProductRepo productRepo, ISalesOrderLineRepo salesOrderLineRepo, ISalesOrderRepo salesOrderRepo, ApplicationDBConext context)
        {
            _purchaseOrderLineRepo = purchaseOrderLineRepo;
            _purchaseOrderRepo = purchaseOrderRepo;
            _productRepo = productRepo;
            _salesOrderLineRepo = salesOrderLineRepo;
            _salesOrderRepo = salesOrderRepo;
            _context = context;
        }

        public IActionResult Index()
        {
            //var productsWithTotal = _context.Product
            //.Join(_context.PurchaseOrderLine,
            //      product => product.ProductId,
            //      line => line.ProductId,
            //      (product, line) => new { product, line })
            //.GroupBy(x => x.product.ProductId)
            //.Select(g => new PurchaseProductReport
            //{
            //    ProductId = g.Key,
            //    ProductName = g.FirstOrDefault().product.ProductName,
            //    TotalQuantity = g.Sum(x => x.line.Quantity)

            //})
            //.ToList();

            //
            var querysale = from Product in _context.Product
                        join SalesOrderLine in _context.SalesOrderLine
                        on Product.ProductId equals SalesOrderLine.ProductId into subGroup
                        from item in subGroup.DefaultIfEmpty()
                        group item by new { Product.ProductId, Product.ProductName } into grouped
                        select new PurchaseProductReport
                        {
                            ProductId = grouped.Key.ProductId,
                            ProductName = grouped.Key.ProductName,
                            TotalQuantity = grouped.Sum(x => (decimal?)x.Quantity) ?? 0
                        };
            var querypurchase = from Product in _context.Product
                        join PurchaseOrderLine in _context.PurchaseOrderLine
                        on Product.ProductId equals PurchaseOrderLine.ProductId into subGroup
                        from item in subGroup.DefaultIfEmpty() 
                        group item by new { Product.ProductId, Product.ProductName } into grouped
                        select new PurchaseProductReport
                        {
                            ProductId = grouped.Key.ProductId,
                            ProductName = grouped.Key.ProductName,
                            TotalQuantity = grouped.Sum(x => (decimal?)x.Quantity) ?? 0 
                        };
            var list1 = querypurchase.ToList();
            var list2 = querysale.ToList();

            var result = list1.Join(list2,
                                    item1 => item1.ProductId,
                                    item2 => item2.ProductId,
                                    (item1, item2) =>
                                    {
                                        item1.TotalQuantity -= item2.TotalQuantity;
                                        return item1;
                                    })
                                    .ToList();
            return View(result);
        }
        public IActionResult SalesProducts()
        {
            var query = from Product in _context.Product
                        join SalesOrderLine in _context.SalesOrderLine
                        on Product.ProductId equals SalesOrderLine.ProductId into subGroup
                        from item in subGroup.DefaultIfEmpty()
                        group item by new { Product.ProductId, Product.ProductName } into grouped
                        select new PurchaseProductReport
                        {
                            ProductId = grouped.Key.ProductId,
                            ProductName = grouped.Key.ProductName,
                            TotalQuantity = grouped.Sum(x => (decimal?)x.Quantity) ?? 0
                        };
            return View(query.ToList());
        }
        public IActionResult PurchaseProducts()
        {
            var query = from Product in _context.Product
                        join PurchaseOrderLine in _context.PurchaseOrderLine
                        on Product.ProductId equals PurchaseOrderLine.ProductId into subGroup
                        from item in subGroup.DefaultIfEmpty() 
                        group item by new { Product.ProductId, Product.ProductName } into grouped
                        select new PurchaseProductReport
                        {
                            ProductId = grouped.Key.ProductId,
                            ProductName = grouped.Key.ProductName,
                            TotalQuantity = grouped.Sum(x => (decimal?)x.Quantity) ?? 0
                        };
            return View(query.ToList());
        }
    }
}
