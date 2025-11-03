using InventoryRepository;
using InventoryServices;

namespace InventoryWebApp.Data
{
    public static class DataBaseInit
    {
        public static async Task Initialize(ApplicationDBConext context,
               IDbinitializer funcdbinit)
        {
            context.Database.EnsureCreated();

            //check for users
            if (context.ApplicationUser.Any())
            {
                return; //if user is not empty, DB has been seed
            }

            //init app with super admin user
            await funcdbinit.CreateSuperAdmin();

            await funcdbinit.InitApplicationData();

        }
    }
}
