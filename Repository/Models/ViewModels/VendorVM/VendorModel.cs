using InventoryRepository.Models.ViewModels.SalesOrderVM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels.VendorVM
{
    public class VendorModel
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
        public VendorModel() { }
        public VendorModel(Models.Vendor model)
        {
            this.VendorId = model.VendorId;
            this.VendorName = model.VendorName;
            this.Address = model.Address;
            this.City = model.City;
            this.State = model.State;
            this.ZipCode = model.ZipCode;
            this.Phone = model.Phone;
            this.Email = model.Email;
            this.ContactPerson = model.ContactPerson;
        }
        public Vendor Convert(VendorModel vmodel)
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
