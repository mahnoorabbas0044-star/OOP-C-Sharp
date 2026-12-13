using DATABASE_PROJECT_SHOPDB.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATABASE_PROJECT_SHOPDB.Order
{
    internal class OrderItemModel
    {
        public ProductModel Product;
            public int Quantity;
            public float Price;

            public OrderItemModel() { }

            public OrderItemModel(ProductModel product, int quantity, float price)
            {
                Product = product;
                Quantity = quantity;
                Price = price;
            }

            public float GetTotal()
            {
                return Price * Quantity;
            }

            public override string ToString()
            {
                return Product.Name + "," + Quantity + "," + Price;
            }
        
    }
}

