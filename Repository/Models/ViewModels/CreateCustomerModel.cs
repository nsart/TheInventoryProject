using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels
{
    public class CreateCustomerModel
    {        
        [Required]
        [Display(Name = "Ім'я покупця")]
        public string CustomerName { get; set; }
        [Display(Name = "Тип покупця")]
        public int CustomerTypeId { get; set; }
        [Display(Name = "Адреса")]
        public string Address { get; set; }
        [Display(Name = "Місто")]
        public string City { get; set; }
        [Display(Name = "Штат")]
        public string State { get; set; }
        [Display(Name = "Поштовий індекс")]
        public string ZipCode { get; set; }
        [Display(Name = "Телефон")]
        public string Phone { get; set; }
        [EmailAddress(ErrorMessage = "Email адреса вказана неправильно")]
        public string Email { get; set; }
        [Display(Name = "Контактна особа")]
        public string ContactPerson { get; set; }
        public CreateCustomerModel() { }
        public CreateCustomerModel(Customer model)
        {
            CustomerName = model.CustomerName;
            CustomerTypeId = (int)model.CustomerTypeId;
            Address = model.Address;
            City = model.City;
            State = model.State;
            ZipCode = model.ZipCode;
            Phone = model.Phone;
            Email = model.Email;
            ContactPerson = model.ContactPerson;
        }
        public Customer Convert(CreateCustomerModel viewmodel)
        {
            Customer model = new Customer();
            model.CustomerName = viewmodel.CustomerName;
            model.CustomerTypeId = viewmodel.CustomerTypeId;
            model.Address = viewmodel.Address;
            model.City = viewmodel.City;
            model.State = viewmodel.State;
            model.ZipCode = viewmodel.ZipCode;
            model.Phone = viewmodel.Phone;
            model.Email = viewmodel.Email;
            model.ContactPerson = viewmodel.ContactPerson;
            return model;
        }        
    }
}
