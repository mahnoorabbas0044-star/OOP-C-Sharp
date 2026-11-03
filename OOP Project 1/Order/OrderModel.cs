using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Project_1.Customer;

namespace OOP_Project_1.Order
{
    internal class OrderModel
    {
        private int id;
        private CustomerModel customer;
        private string date;
        private List<OrderItemModel> items = new List<OrderItemModel>();
        public OrderModel(int id,CustomerModel customer,string date)
        {
            this.id = id;
            this.customer = customer;
            this.date = date;
        }
        public void SetId(int id) { this.id = id; }
        public int getId() { return this.id; }
        public CustomerModel GetCustomer() { return this.customer; }
        public string getDate() { return this.date; }

        public void AddItem(OrderItemModel item)
        {
            this.items.Add(item);
        }
        public List<OrderItemModel> GetItems()
        {
            return this.items;
        }
        public float GetTotal()
        {
            float total = 0;
            foreach (OrderItemModel item in items)
            {
                total = total + item.GetTotal();
            }
            return total;
        }
        public override string ToString()
        {
            string itemsText = "";
            foreach (OrderItemModel item in items)
            {
                if (itemsText != "")
                {
                    itemsText = itemsText + ",";
                }
                itemsText = itemsText + item.ToString();
            }
            return $"{id},{customer.GetId()},{date},{itemsText}";
        }
    }
}
