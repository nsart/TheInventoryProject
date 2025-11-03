using InventoryRepository.Models.ViewModels.PurchaseOrderVM;
using InventoryRepository.Paging;
using InventoryServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryWebApp.Controllers
{
    public class PurchaseOrderController : Controller
    {
        private IPurchaseOrderRepo _purchaseOrderRepo;
        private IVendorRepo _vendorRepo;

        public PurchaseOrderController(IPurchaseOrderRepo purchaseOrderRepo, IVendorRepo vendorRepo)
        {
            _purchaseOrderRepo = purchaseOrderRepo;
            _vendorRepo = vendorRepo;
        }

        public IActionResult Index(int pageSize = 10, int pageNumber = 1)
        {
            PagedResult<PurchaseOrderModel> models;
            models = _purchaseOrderRepo.GetAllPaged(pageSize, pageNumber);

            return View(models);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.vendors = new SelectList(_vendorRepo.GetALLNoPaging(), "VendorId", "VendorName");
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreatePurchaseOrderModel model)
        {
            if (ModelState.IsValid)
            {
                _purchaseOrderRepo.Add(model);
                return RedirectToAction("Index");
            }
            ViewBag.vendors = new SelectList(_vendorRepo.GetALLNoPaging(), "VendorId", "VendorName");
            return View(model);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _purchaseOrderRepo.GetById(id);
            ViewBag.vendors = new SelectList(_vendorRepo.GetALLNoPaging(), "VendorId", "VendorName", model.VendorId);
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(PurchaseOrderModel model)
        {
            if (ModelState.IsValid)
            {
                _purchaseOrderRepo.Update(model);
                return RedirectToAction("Index");
            }
            ViewBag.vendors = new SelectList(_vendorRepo.GetALLNoPaging(), "VendorId", "VendorName", model.VendorId);
            return View(model);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            _purchaseOrderRepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
