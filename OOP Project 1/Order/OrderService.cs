using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Project_1.Order
{
    internal class OrderService
    {
        private OrderRepo repo = new OrderRepo();
        public OrderService() { }
        public List<OrderModel> GetAllOrders()
        {
            return repo.GetOrdersFromFile();
        }
        public void SaveOrder(OrderModel order)
        {
            order.SetId(repo.GetHighestId() + 1);
            repo.SaveInFile(order);
        }
        public OrderModel SearchById(int id)
        {
            foreach(OrderModel order in repo.GetOrdersFromFile())
            {
                if(order.getId() == id)
                {
                    return order;
                }
            }
            return null;
        }
        public List<OrderModel> GetOrdersByCustomers(int customerId)
        {
            List<OrderModel> found = new List<OrderModel>();
            foreach (OrderModel order in repo.GetOrdersFromFile())
            {
                if (order.GetCustomer().GetId() == customerId)
                {
                    found.Add(order);
                }
            }
            return found;
        }
        public bool IsProductInOrders(string productName)
        {
            foreach(OrderModel order in repo.GetOrdersFromFile())
            {
                foreach(OrderItemModel item in order.GetItems())
                {
                    if(item.GetProduct().GetName() == productName)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public bool DeleteOrder(int id)
        {
            return repo.DeleteOrderFromFile(id);
        }
    }
}
