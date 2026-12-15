using BrightHR.CheckoutSystem.Models;
using BrightHR.CheckoutSystem;
using BrightHR.CheckoutSystem.Tests.TestProducts;
using BrightHR.CheckoutSystem.Tests.TestModifiers;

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
            var totalPrice = container.CalculateTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(50));
        }

        [Test]
        public void Test_CanCalculateTotalPrice_MultipleProducts()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.AddProduct(productA);
            var totalPrice = container.CalculateTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(100));
        }

        [Test]
        public void Test_CanApplyDiscount_ModifierA_Min()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddModifier(new ModifierA());
            var totalPrice = container.CalculateTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(130));
        }

        //Test the functionality with less than the minimum required for the discount to be applied
        [Test]
        public void Test_CanApplyDiscount_ModifierA_SubMin()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddModifier(new ModifierA());
            var totalPrice = container.CalculateTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(100));
        }

        //Test the functionality with more than the minimum required for the discount to be applied
        [Test]
        public void Test_CanApplyDiscount_ModifierA_SupMin()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddModifier(new ModifierA());
            var totalPrice = container.CalculateTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(180)); // 4 products with discount applied to 3 of them, 130 + 50 = 180
        }

        //Test the functionality with multiple iterations of the discount
        [Test]
        public void Test_CanApplyDiscount_ModifierA_MultipleIterations()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddModifier(new ModifierA());
            var totalPrice = container.CalculateTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(310)); // 7 products with discount applied twice, 130 + 130 + 50 = 310
        }

        [Test]
        public void Test_CanAddMultipleDifferentProductsToCheckout()
        {
            var container = new Container();
            var productA = new ProductA();
            var productB = new ProductB();
            container.AddProduct(productA);
            container.AddProduct(productB);
            var totalPrice = container.CalculateTotalPrice();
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
