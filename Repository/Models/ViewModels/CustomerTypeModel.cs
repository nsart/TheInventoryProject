using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels
{
    public class CustomerTypeModel
    {
        public int CustomerTypeId { get; set; }
        public string CustomerTypeName { get; set; }
        public string Description { get; set; }
        public CustomerTypeModel() { }
        public CustomerTypeModel(CustomerType model)
        {
            CustomerTypeId = model.CustomerTypeId;
            CustomerTypeName = model.CustomerTypeName;
            Description = model.Description;
        }
        public CustomerType Convert(CustomerTypeModel viewmodel)
        {
            CustomerType model = new CustomerType();
            model.CustomerTypeId = viewmodel.CustomerTypeId;
            model.CustomerTypeName = viewmodel.CustomerTypeName;
            model.Description = viewmodel.Description;
            return model;
        }
    }
}