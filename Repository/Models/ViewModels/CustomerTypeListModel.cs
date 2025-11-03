using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.ViewModels
{
    public class CustomerTypeListModel
    {
        public int CustomerTypeId { get; set; }
        [Required]
        public string CustomerTypeName { get; set; }
        public string Description { get; set; }
        public CustomerTypeListModel() { }
        public CustomerTypeListModel(CustomerType model)
        {
            CustomerTypeId = model.CustomerTypeId;
            CustomerTypeName = model.CustomerTypeName;
            Description = model.Description;
        }
    }
}
