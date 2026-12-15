using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem
{
    public sealed class Container
    {
        private readonly List<Product> _products = new List<Product>();

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public int GetProductCount()
        {
            return _products.Count;
        }

        public List<Product> GetProducts()
        {
            return _products;
        }

        public decimal CalculateTotalBasePrice()
        {
            decimal totalPrice = 0;
            foreach (var product in _products)
            {
                totalPrice += product.Price;
            }
            return totalPrice;
        }

    }
}
