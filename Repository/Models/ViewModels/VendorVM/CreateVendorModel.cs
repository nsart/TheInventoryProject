using InventoryRepository.Models.ViewModels.SalesOrderVM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.VendorVM
{
    public class CreateVendorModel
    {
        public int VendorId { get; set; }
        [Required]
        public string VendorName { get; set; }
        [Display(Name = "Street Address")]
        public string Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        [Display(Name = "Zip Code")]
        public string? ZipCode { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        [Display(Name = "Contact Person")]
        public string? ContactPerson { get; set; }
        public CreateVendorModel() { }
        public CreateVendorModel(Vendor model)
        {
            VendorId = model.VendorId;
            VendorName = model.VendorName;
            Address = model.Address;
            City = model.City;
            State = model.State;
            ZipCode = model.ZipCode;
            Phone = model.Phone;
            Email = model.Email;
            ContactPerson = model.ContactPerson;
        }
        public Vendor Convert(CreateVendorModel vmodel)
        {
            Vendor model = new Vendor();
            model.VendorId = vmodel.VendorId;
            model.VendorName = vmodel.VendorName;
            model.Address = vmodel.Address;
            model.City = vmodel.City;
            model.State = vmodel.State;
            model.ZipCode = vmodel.ZipCode;
            model.Phone = vmodel.Phone;
            model.Email = vmodel.Email;
            model.ContactPerson = vmodel.ContactPerson;
            return model;
        }
    }
}
