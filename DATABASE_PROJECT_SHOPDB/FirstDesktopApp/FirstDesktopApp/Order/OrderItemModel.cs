using System;
using FirstDesktopApp.Product;

namespace FirstDesktopApp.Order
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