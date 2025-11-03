using InventoryRepository.Models.ViewModels.SalesOLine;
using InventoryRepository.Models.ViewModels.VendorVM;
using InventoryRepository.Paging;
using InventoryServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryWebApp.Controllers
{
    public class VendorController : Controller
    {
        private IVendorRepo _vendorRepo;

        public VendorController(IVendorRepo vendorRepo)
        {
            _vendorRepo = vendorRepo;
        }

        public IActionResult Index(int pageSize = 10, int pageNumber = 1, string? searching = null)
        {
            PagedResult<VendorModel> vendors;
            vendors = _vendorRepo.GetAllPaged(pageSize, pageNumber);
            if (!String.IsNullOrEmpty(searching))
            {
                vendors = _vendorRepo.Search(searching, pageSize, pageNumber);
            }
            return View(vendors);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
            //return await Task.Run(() => View());
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateVendorModel model)
        {
            if (ModelState.IsValid)
            {
                await _vendorRepo.AddAsync(model);
                return RedirectToAction("Index");
            }
            return View(model);
        }
        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            var model = await _vendorRepo.GetByIdAsync(id);
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(VendorModel model)
        {
            if (ModelState.IsValid)
            {
                await _vendorRepo.UpdateAsync(model);
                return RedirectToAction("Index");
            }
            // Task.Run тут надмірний, тому що _vendorRepo.Update(model) вже є асинхронним
            //return await Task.Run(() => View(model));
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            await _vendorRepo.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
