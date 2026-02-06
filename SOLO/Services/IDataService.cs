using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SOLO.Models;

namespace SOLO.Services
{
        public interface IDataService
        {
            Task<List<Supplier>> GetSuppliersAsync();
            Task<Supplier?> GetSupplierByIdAsync(int id);
            Task AddSupplierAsync(Supplier supplier);
            Task UpdateSupplierAsync(Supplier supplier);
            Task DeleteSupplierAsync(int id);

            Task<List<Product>> GetProductsAsync();
            Task<Product?> GetProductByIdAsync(int id);
            Task AddProductAsync(Product product);
            Task UpdateProductAsync(Product product);
            Task DeleteProductAsync(int id);

            Task<List<Buyer>> GetBuyersAsync();
            Task<Buyer?> GetBuyerByIdAsync(int id);
            Task AddBuyerAsync(Buyer buyer);
            Task UpdateBuyerAsync(Buyer buyer);
            Task DeleteBuyerAsync(int id);

            Task<List<Employee>> GetEmployeesAsync();
            Task<Employee?> GetEmployeeByIdAsync(int id);
            Task AddEmployeeAsync(Employee employee);
            Task UpdateEmployeeAsync(Employee employee);
            Task DeleteEmployeeAsync(int id);

            Task<List<Order>> GetOrdersAsync();
            Task<Order?> GetOrderByIdAsync(int id);
            Task AddOrderAsync(Order order);
            Task UpdateOrderAsync(Order order);
            Task DeleteOrderAsync(int id);

            Task<List<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId);
            Task AddOrderItemAsync(OrderItem orderItem);
            Task DeleteOrderItemAsync(int id);
        }
    }

