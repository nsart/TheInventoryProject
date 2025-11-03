using InventoryRepository.Models;
using InventoryRepository.Models.ViewModels;
using InventoryRepository.Models.ViewModels.SalesOLine;
using InventoryRepository.Paging;
using InventoryServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryWebApp.Controllers
{
    public class SalesOrderLineController : Controller
    {
        private ISalesOrderLineRepo _salesOrderLineRepo;
        private ISalesOrderRepo _salesOrderRepo;
        private IProductRepo _productRepo;

        public SalesOrderLineController(ISalesOrderLineRepo salesOrderLineRepo, ISalesOrderRepo salesOrderRepo, IProductRepo productRepo)
        {
            _salesOrderLineRepo = salesOrderLineRepo;
            _salesOrderRepo = salesOrderRepo;
            _productRepo = productRepo;
        }

        public IActionResult Index(int pageSize = 10, int pageNumber = 1)
        {
            PagedResult<SalesOrderLineModel> models;
            models = _salesOrderLineRepo.GetAllPaged(pageSize, pageNumber);
            
            return View(models);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.products = new SelectList(_productRepo.GetALLNoPaging(), "ProductId", "ProductName");
            ViewBag.salesOrders = new SelectList(_salesOrderRepo.GetALLNoPaging(), "SalesOrderId", "SalesOrderName");
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateSalesOrderLineModel model)
        {
            if (ModelState.IsValid)
            {
                _salesOrderLineRepo.Add(model);
                return RedirectToAction("Index");
            }
            ViewBag.products = new SelectList(_productRepo.GetALLNoPaging(), "ProductId", "ProductName");
            ViewBag.salesOrders = new SelectList(_salesOrderRepo.GetALLNoPaging(), "SalesOrderId", "SalesOrderName");
            return View(model);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _salesOrderLineRepo.GetById(id);
            ViewBag.products = new SelectList(_productRepo.GetALLNoPaging(), "ProductId", "ProductName", model.ProductId);
            ViewBag.salesOrders = new SelectList(_salesOrderRepo.GetALLNoPaging(), "SalesOrderId", "SalesOrderName", model.SalesOrderId);
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(SalesOrderLineModel model)
        {
            if (ModelState.IsValid)
            {
                _salesOrderLineRepo.Update(model);
                return RedirectToAction("Index");
            }
            ViewBag.products = new SelectList(_productRepo.GetALLNoPaging(), "ProductId", "ProductName", model.ProductId);
            ViewBag.salesOrders = new SelectList(_salesOrderRepo.GetALLNoPaging(), "SalesOrderId", "SalesOrderName", model.SalesOrderId);
            return View(model);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            _salesOrderLineRepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
