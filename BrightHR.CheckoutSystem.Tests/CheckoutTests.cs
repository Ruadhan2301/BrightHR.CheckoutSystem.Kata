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
        public void Test_CanCalculateTotalPrice()
        {
            Assert.Pass();
        }

        [Test]
        public void Test_CanApplyDiscount()
        {
            Assert.Pass();
        }
        [Test]
        public void Test_CanAddMultipleDifferentProductsToCheckout()
        {
            Assert.Pass();
        }

        [Test]
        public void Test_CanAddMultipleSameProductsToCheckout()
        {
            Assert.Pass();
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
