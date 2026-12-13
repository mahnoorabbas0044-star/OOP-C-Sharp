using System;
using System.Collections.Generic;

namespace FirstDesktopApp.Order
{
    internal class OrderService
    {
        private readonly OrderRepoDB _repository;

        public OrderService()
        {
            _repository = new OrderRepoDB();
        }

        public List<OrderModel> GetAllOrders()
        {
            return _repository.GetAll();
        }

        public bool SaveOrder(OrderModel order)
        {
            return _repository.Create(order);
        }

        public OrderModel SearchById(int id)
        {
            return _repository.Find(id);
        }

        public List<OrderModel> GetOrdersByCustomers(int customerId)
        {
            return _repository.FindByCustomer(customerId);
        }

        public bool IsProductInOrders(string productName)
        {
            return _repository.IsProductInOrders(productName);
        }

        public bool DeleteOrder(int id)
        {
            return _repository.Delete(id);
        }
    }
}