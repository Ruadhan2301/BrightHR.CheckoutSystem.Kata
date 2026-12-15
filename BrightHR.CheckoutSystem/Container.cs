using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem
{
    public sealed class Container
    {
        private readonly List<Product> _products = new List<Product>();
        private readonly List<Modifier> _modifiers = new List<Modifier>();

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public void AddModifier(Modifier modifier)
        {
            _modifiers.Add(modifier);
        }

        public int GetProductCount()
        {
            return _products.Count;
        }

        public List<Product> GetProducts()
        {
            return _products;
        }

        public decimal CalculateTotalPrice()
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
