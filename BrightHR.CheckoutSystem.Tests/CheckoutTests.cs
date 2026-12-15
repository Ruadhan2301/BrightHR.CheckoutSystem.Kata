using BrightHR.CheckoutSystem.Models;
using BrightHR.CheckoutSystem;
using BrightHR.CheckoutSystem.Tests.TestProducts;

namespace BrightHR.CheckoutSystem.Tests
{
    public class CheckoutTests
    {
        [Test]
        public void Test_CanAddProductToCheckout()
        {
            var container = new Container();
            var product = new ProductA();
            container.AddProduct(product);
            var products = container.GetProducts();
            Assert.That(products.Count, Is.EqualTo(1));
        }

        [Test]
        public void Test_CanCalculateTotalPrice_SingleProduct()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            var totalPrice = container.CalculateTotalBasePrice();
            Assert.That(totalPrice, Is.EqualTo(50));
        }

        [Test]
        public void Test_CanCalculateTotalPrice_MultipleProducts()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.AddProduct(productA);
            var totalPrice = container.CalculateTotalBasePrice();
            Assert.That(totalPrice, Is.EqualTo(100));
        }

        [Test]
        public void Test_CanApplyDiscount()
        {
            Assert.Pass();
        }
        [Test]
        public void Test_CanAddMultipleDifferentProductsToCheckout()
        {
            var container = new Container();
            var productA = new ProductA();
            var productB = new ProductB();
            container.AddProduct(productA);
            container.AddProduct(productB);
            var totalPrice = container.CalculateTotalBasePrice();
            Assert.That(totalPrice, Is.EqualTo(80));
        }

        [Test]
        public void Test_CanApplyDiscount_MultipleTypes()
        {
            Assert.Pass();
        }

        //Multiple products out of sequence, apply discounts to some, and calculate total price
        [Test]
        public void Test_CanCalculateTotalPrice_MultipleMisorderedProductsWithDiscounts()
        {
            Assert.Pass();
        }

        //Extra tests
        [Test]
        public void Test_CanRemoveProductFromCheckout()
        {
            Assert.Pass();
        }
    }
}
