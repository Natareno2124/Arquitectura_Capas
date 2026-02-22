using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data;
using Domain;



namespace Business //REGLAS
{
    public class OrderService
    {
        private readonly OrderRepository repository = new OrderRepository();

        public void CreateOrder(string customer, int quantity, decimal price)
        {
            if (string.IsNullOrWhiteSpace(customer))
                throw new Exception("El cliente es obligatorio");

            if (quantity <= 0)
                throw new Exception("La cantidad debe ser mayor a 0");

            if (price <= 0)
                throw new Exception("El precio debe ser mayor a 0");

            Order order = new Order
            {
                Customer = customer,
                Quantity = quantity,
                Price = price
            };

            order.CalculateTotal();

            repository.Add(order);
        }

        public List<Order> GetOrders()
        {
            return repository.GetAll();
        }
    }
}
