using InventoryRepository.Models.ViewModels.PurchaseOLine;
using InventoryRepository.Paging;
using InventoryServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryWebApp.Controllers
{
    public class PurchaseOrderLineController : Controller
    {
        private IPurchaseOrderLineRepo _purchaseOrderLineRepo;
        private IPurchaseOrderRepo _purchaseOrderRepo;
        private IProductRepo _productRepo;

        public PurchaseOrderLineController(IPurchaseOrderLineRepo purchaseOrderLineRepo, IPurchaseOrderRepo purchaseOrderRepo, IProductRepo productRepo)
        {
            _purchaseOrderLineRepo = purchaseOrderLineRepo;
            _purchaseOrderRepo = purchaseOrderRepo;
            _productRepo = productRepo;
        }

        public IActionResult Index(int pageSize = 10, int pageNumber = 1)
        {
            PagedResult<PurchaseOrderLineModel> models;
            models = _purchaseOrderLineRepo.GetAllPaged(pageSize, pageNumber);

            return View(models);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.products = new SelectList(_productRepo.GetALLNoPaging(), "ProductId", "ProductName");
            ViewBag.PurchaseOrders = new SelectList(_purchaseOrderRepo.GetALLNoPaging(), "PurchaseOrderId", "PurchaseOrderName");
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreatePurchaseOrderLineModel model)
        {
            if (ModelState.IsValid)
            {
                _purchaseOrderLineRepo.Add(model);
                return RedirectToAction("Index");
            }
            ViewBag.products = new SelectList(_productRepo.GetALLNoPaging(), "ProductId", "ProductName");
            ViewBag.PurchaseOrders = new SelectList(_purchaseOrderRepo.GetALLNoPaging(), "PurchaseOrderId", "PurchaseOrderName");
            return View(model);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _purchaseOrderLineRepo.GetById(id);
            ViewBag.products = new SelectList(_productRepo.GetALLNoPaging(), "ProductId", "ProductName", model.ProductId);
            ViewBag.PurchaseOrders = new SelectList(_purchaseOrderRepo.GetALLNoPaging(), "PurchaseOrderId", "PurchaseOrderName", model.PurchaseOrderId);
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(PurchaseOrderLineModel model)
        {
            if (ModelState.IsValid)
            {
                _purchaseOrderLineRepo.Update(model);
                return RedirectToAction("Index");
            }
            ViewBag.products = new SelectList(_productRepo.GetALLNoPaging(), "ProductId", "ProductName", model.ProductId);
            ViewBag.PurchaseOrders = new SelectList(_purchaseOrderRepo.GetALLNoPaging(), "PurchaseOrderId", "PurchaseOrderName", model.PurchaseOrderId);
            return View(model);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            _purchaseOrderLineRepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
