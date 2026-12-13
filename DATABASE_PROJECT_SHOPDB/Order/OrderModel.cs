using DATABASE_PROJECT_SHOPDB.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATABASE_PROJECT_SHOPDB.Order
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

            public override string ToString()
            {
                string itemsText = "";
                foreach (OrderItemModel item in Items)
                {
                    if (itemsText != "")
                    {
                        itemsText = itemsText + ",";
                    }
                    itemsText = itemsText + item.ToString();
                }
                return $"{Id},{Customer.Id},{Date},{itemsText}";
            }
        
    }
}

