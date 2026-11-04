using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Project_1.Product
{
    internal class ProductService
    {
        private ProductRepo repo = new ProductRepo();
        public ProductService()
        {

        }

        public List<ProductModel> GetAllData()
        {
            return repo.GetProductsFromFile();
        }

        public void SaveProduct(ProductModel product)
        {
            repo.SaveInFile(product);
        }

        // For Category
        public List<ProductModel> GetFilteredData()
        {
            repo.SaveAllFilteredData(product);
            return repo.GetAllFilteredData(category);
            
        }
        //For Numeric Value
        public List<ProductModel> GetFilterNumeric()
        {
            return repo.GetFilterNumericData();
        }

        public bool matchingRecord()
        public ProductModel SearchByName(string name)
        {
            foreach (ProductModel product in repo.GetProductsFromFile())
            {
                if (product.GetName() == name)
                {
                    return product;
                }
            }
            return null;
        }
        public bool UpdateProductPrice(string name, float SalePrice)
        {
            List<ProductModel> products = repo.GetProductsFromFile();
            foreach (ProductModel product in products)
            {
                if (product.GetName() == name)
                {
                    product.SetSalePrice(SalePrice);
                    repo.SaveAllDataIntoFile(products);
                    return true;
                }
            }
            return false;
        }

        public bool DeleteProduct(string name)
        {
            List<ProductModel> products = repo.GetProductsFromFile();
            int count = 0;
            foreach (ProductModel product in products)
            {
                if (product.GetName() == name)
                {
                    products.RemoveAt(count);
                    repo.SaveAllDataIntoFile(products);
                    return true;
                }
                count++;
            }
            return false;
        }

        public ProductModel GetCheapest()
        {
            List<ProductModel> products = repo.GetProductsFromFile();
            ProductModel cheapest = null;
            foreach (ProductModel product in products)
            {
                if (cheapest == null || product.GetSalePrice() < cheapest.GetSalePrice())
                {
                    cheapest = product;
                }
            }
            return cheapest;
        }

        public ProductModel GetMostExpensive()
        {
            List<ProductModel> products = repo.GetProductsFromFile();
            ProductModel expensive = null;
            foreach (ProductModel product in products)
            {
                if (expensive == null || product.GetSalePrice() > expensive.GetSalePrice())
                {
                    expensive = product;
                }
            }
            return expensive;
        }

        public List<ProductModel> GetLowStockProducts()
        {
            int lowStockLimit = 10;
            List<ProductModel> products = repo.GetProductsFromFile();
            List<ProductModel> lowStock = new List<ProductModel>();
            foreach (ProductModel product in products)
            {
                if (product.GetStock() < lowStockLimit)
                {
                    lowStock.Add(product);
                }
            }
            return lowStock;
        }

        public float CalculateInventoryCost()
        {
            float total = 0;
            foreach (ProductModel product in repo.GetProductsFromFile())
            {
                total = total + product.GetSalePrice() * product.GetStock();
            }
            return total;
        }

        public float CalculateInventorySaleValue()
        {
            float total = 0;
            foreach (ProductModel product in repo.GetProductsFromFile())
            {
                total = total + product.GetSalePrice() * product.GetStock();
            }
            return total;
        }
        public List<ProductModel> SortbyPrice()
        {
            List<ProductModel> products = repo.GetProductsFromFile();
            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = 0; j < products.Count - 1 - i; j++)
                {
                    if (products[j].GetSalePrice() > products[j + 1].GetSalePrice())
                    {
                        ProductModel temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }
            return products;
        }

        public List<ProductModel> SortByName()
        {
            List<ProductModel> products = repo.GetProductsFromFile();
            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = 0; j < products.Count - 1 - i; j++)
                {
                    if (products[j].GetName().CompareTo(products[j + 1].GetName()) > 0)
                    {
                        ProductModel temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }
            return products;

        }

        public bool ReduceStock(string name, int quantity)
        {
            if (quantity <= 0)
            {
                return false;
            }
            List<ProductModel> products = repo.GetProductsFromFile();
            foreach(ProductModel product in products)
            {
                if(product.GetName()== name)
                {
                    if (product.GetStock() < quantity)
                    {
                        return false;
                    }
                    product.SetStock(product.GetStock() - quantity);
                    repo.SaveAllDataIntoFile(products);
                    return true;
                }
            }
            return false;
        }

        public void RestockProduct(string name, int quantity)
        {
            List<ProductModel> products = repo.GetProductsFromFile();
            foreach (ProductModel product in products)
            {
                if (product.GetName() == name)
                {
                    product.AddStock(quantity);
                    repo.SaveAllDataIntoFile(products);
                }
            }
        }
    }
}