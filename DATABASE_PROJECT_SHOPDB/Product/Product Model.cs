using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATABASE_PROJECT_SHOPDB.Product
{
    internal class ProductModel
    {
        public string Name;
            public string Description;
            public float PurchasePrice;
            public float SalePrice;
            public float Discount;
            public int Stock;
            public string Category;

            public ProductModel() { }

            public ProductModel(string name, string desc, float pprice, float salePrice, float discount, int stock, string category)
            {
                Name = name;
                Description = desc;
                PurchasePrice = pprice;
                SalePrice = salePrice;
                Discount = discount;
                Stock = stock;
                Category = category;
            }

            // Price after discount (same as your old GetSalePrice)
            public float GetFinalPrice()
            {
                return SalePrice - Discount;
            }

            public override string ToString()
            {
                return $"{Name},{Description},{PurchasePrice},{SalePrice},{Discount},{Stock},{Category}";
            }
        
    }
}

