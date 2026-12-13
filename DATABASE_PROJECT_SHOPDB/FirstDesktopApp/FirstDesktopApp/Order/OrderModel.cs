using System;
using System.Collections.Generic;
using FirstDesktopApp.Customer;

namespace FirstDesktopApp.Order
{
    internal class OrderModel
    {
        public int Id;
        public CustomerModel Customer;
        public string Date;
        public List<OrderItemModel> Items = new List<OrderItemModel>();

        public OrderModel() { }

        public OrderModel(int id, CustomerModel customer, string date)
        {
            Id = id;
            Customer = customer;
            Date = date;
        }

        public void AddItem(OrderItemModel item)
        {
            Items.Add(item);
        }

        public float GetTotal()
        {
            float total = 0;
            foreach (OrderItemModel item in Items)
            {
                total = total + item.GetTotal();
            }
            return total;
        }
    }
}