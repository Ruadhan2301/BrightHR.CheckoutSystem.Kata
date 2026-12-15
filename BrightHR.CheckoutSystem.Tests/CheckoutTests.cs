using BrightHR.CheckoutSystem.Models;
using BrightHR.CheckoutSystem;
using BrightHR.CheckoutSystem.Tests.TestProducts;
using BrightHR.CheckoutSystem.Tests.TestModifiers;

namespace BrightHR.CheckoutSystem.Tests
{
    public class CheckoutTests
    {

        [Test]
        public void Test_PopulateProducts_MultipleDifferent()
        {
            var container = new Container();
            var productA = new ProductA();
            var productB = new ProductB();
            container.PopulateProducts(new List<Product> { productA, productB });
            Assert.That(container.GetProductCount(), Is.EqualTo(2));
        }

        [Test]
        public void Test_PopulateProducts_MultipleSame()
        {
            var container = new Container();
            var productA = new ProductA();
            container.PopulateProducts(new List<Product> { productA, productA });
            Assert.That(container.GetProductCount(), Is.EqualTo(2));
        }

        [Test]
        public void Test_ScanProduct()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            var scannedProduct = container.Scan("A");
            Assert.That(scannedProduct, Is.EqualTo(productA));
        }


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
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(50));
        }

        [Test]
        public void Test_CanCalculateTotalPrice_MultipleProducts()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.AddProduct(productA);
            var totalPrice = container.GetTotalPrice();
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
            var totalPrice = container.GetTotalPrice();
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
            var totalPrice = container.GetTotalPrice();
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
            var totalPrice = container.GetTotalPrice();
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
            var totalPrice = container.GetTotalPrice();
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
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(80));
        }

        //Testing the case of adding multiple different products and applying a discount to both of them
        [Test]
        public void Test_CanApplyDiscount_MultipleTypes()
        {
            var container = new Container();
            var productA = new ProductA();
            var productB = new ProductB();
            container.AddModifier(new ModifierA());
            container.AddModifier(new ModifierB());
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productB);
            container.AddProduct(productB);
            // Should be 130 + 45 = 175
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(175));
        }

        //Affirm that the same products with no discounts applied will yield undiscounted prices.
        [Test]
        public void Test_NoDiscount_SameData()
        {
            var container = new Container();
            var productA = new ProductA();
            var productB = new ProductB();
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productA);
            container.AddProduct(productB);
            container.AddProduct(productB);
            // Should be 150 + 60 = 210
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(210));
        }

        //Multiple products out of sequence, apply discounts to some, and calculate total price
        [Test]
        public void Test_CanCalculateTotalPrice_MultipleMisorderedProductsWithDiscounts()
        {
            var container = new Container();
            var productA = new ProductA();
            var productB = new ProductB();
            var productC = new ProductC();
            var productD = new ProductD();
            container.AddModifier(new ModifierA());
            container.AddModifier(new ModifierB()); // Discount B is available, but not enough products to trigger it
            container.AddProduct(productB);
            container.AddProduct(productA);
            container.AddProduct(productC);
            container.AddProduct(productC);
            container.AddProduct(productA);
            container.AddProduct(productD);
            container.AddProduct(productA);
            container.AddProduct(productD);
            // Should be discounted for Product A, and undiscounted for the rest
            // 130 + 30 + 40 + 30 = 230
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(230));
        }
    }
}
