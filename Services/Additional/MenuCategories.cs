using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryServices.Additional
{
    public class MenuCategories
    {
        public static class Customer
        {
            public const string RoleName = "Покупець";
        }

        public static class Vendor
        {            
            public const string RoleName = "Продавець";
        }
        public static class SalesOrderLine
        {
            public const string RoleName = "Пул продажів";
        }
        public static class PurchaseOrderLine
        {
            public const string RoleName = "Пул закупівель";
        }

        public static class Product
        {            
            public const string RoleName = "Товар";
        }

        public static class PurchaseOrder
        {            
            public const string RoleName = "Замовлення на купівлю";
        }

        public static class SalesOrder
        {
            public const string RoleName = "Замовлення на продаж";
        }

        public static class Shipment
        {
            public const string RoleName = "Відвантаження";
        }


        public static class Branch
        {
            public const string RoleName = "Відділення";
        }

        public static class CustomerType
        {
            public const string RoleName = "Категорія покупця";
        }


        public static class UnitOfMeasure
        {            
            public const string RoleName = "Одиниця виміру";
        }


        public static class Warehouse
        {            
            public const string RoleName = "Склад";
        }

        public static class User
        {
            public const string RoleName = "Користувач";
        }

        public static class Role
        {            
            public const string RoleName = "Роль";
        }

       
    }
}