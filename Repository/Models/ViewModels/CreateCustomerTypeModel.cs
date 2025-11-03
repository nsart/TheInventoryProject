using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels
{
    public class CreateCustomerTypeModel
    {
        public int CustomerTypeId { get; set; }
        public string CustomerTypeName { get; set; }
        public string Description { get; set; }
        public CreateCustomerTypeModel() { }
        public CreateCustomerTypeModel(CustomerType model)
        {
            CustomerTypeId = model.CustomerTypeId;
            CustomerTypeName = model.CustomerTypeName;
            Description = model.Description;
        }
        public CustomerType Convert(CreateCustomerTypeModel viewmodel)
        {
            CustomerType model = new CustomerType();
            model.CustomerTypeId = viewmodel.CustomerTypeId;
            model.CustomerTypeName = viewmodel.CustomerTypeName;
            model.Description = viewmodel.Description;
            return model;
        }
        public CustomerType VMToModel()
        {
            return new CustomerType
            {
                CustomerTypeId = this.CustomerTypeId,
                CustomerTypeName = this.CustomerTypeName,
                Description = this.Description
            };

        }
    }
}
