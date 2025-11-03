using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices
{
    public interface IDbinitializer
    {
        Task CreateSuperAdmin();
        Task InitApplicationData();
    }
}
