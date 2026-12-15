using BrightHR.CheckoutSystem.Models;
using BrightHR.CheckoutSystem.Tests.TestProducts;
using BrightHR.CheckoutSystem.Tests.TestModifiers;
using BrightHR.CheckoutSystem.Exceptions;

namespace BrightHR.CheckoutSystem.Tests
{
    public class CheckoutTests
    {

        [Test]
        public void Test_PopulateProducts_MultipleDifferent()
        {
            var container = new Container();
            container.PopulateProducts(new List<Product> { new ProductA(), new ProductB() });
            Assert.That(container.GetProductCount(), Is.EqualTo(2));
        }

        [Test]
        public void Test_PopulateProducts_MultipleSame()
        {
            var container = new Container();
            container.PopulateProducts(new List<Product> { new ProductA(), new ProductA() });
            Assert.That(container.GetProductCount(), Is.EqualTo(2));
        }

        [Test]
        public void Test_ScanProduct()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.Scan("A");
            Assert.That(container.GetScannedProducts().First(), Is.EqualTo(productA));
        }

        [Test]
        public void Test_ScanProduct_NotFound()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            Assert.Throws<ProductNotFoundException>(() => container.Scan("B"));
        }


        [Test]
        public void Test_CanAddProductToCheckout()
        {
            var container = new Container();
            var product = new ProductA();
            container.AddProduct(product);
            container.Scan("A");
            var scannedProducts = container.GetScannedProducts();
            Assert.That(scannedProducts.Count, Is.EqualTo(1));
        }

        [Test]
        public void Test_CanCalculateTotalPrice_SingleProduct()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.Scan("A");
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(50));
        }

        [Test]
        public void Test_CanCalculateTotalPrice_MultipleProducts()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.Scan("A");
            container.Scan("A");
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(100));
        }

        [Test]
        public void Test_CanApplyDiscount_ModifierA_Min()
        {
            var container = new Container();
            var productA = new ProductA();
            container.AddProduct(productA);
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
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
            container.Scan("A");
            container.Scan("A");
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
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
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
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
            container.AddModifier(new ModifierA());
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(310)); // 7 products with discount applied twice, 130 + 130 + 50 = 310
        }

        [Test]
        public void Test_CanAddMultipleDifferentProductsToCheckout()
        {
            var container = new Container();
            container.PopulateProducts(new List<Product> { new ProductA(), new ProductB() });
            container.Scan("A");
            container.Scan("B");
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(80));
        }

        //Testing the case of adding multiple different products and applying a discount to both of them
        [Test]
        public void Test_CanApplyDiscount_MultipleTypes()
        {
            var container = new Container();
            container.PopulateProducts(new List<Product> { new ProductA(), new ProductB() });
            container.AddModifier(new ModifierA());
            container.AddModifier(new ModifierB());
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
            container.Scan("B");
            container.Scan("B");
            // Should be 130 + 45 = 175
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(175));
        }

        //Affirm that the same products with no discounts applied will yield undiscounted prices.
        [Test]
        public void Test_NoDiscount_SameData()
        {
            var container = new Container();
            container.PopulateProducts(new List<Product> { new ProductA(), new ProductB() });
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
            container.Scan("B");
            container.Scan("B");
            // Should be 150 + 60 = 210
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(210));
        }

        //Multiple products out of sequence, apply discounts to some, and calculate total price
        [Test]
        public void Test_CanCalculateTotalPrice_MultipleMisorderedProductsWithDiscounts()
        {
            var container = new Container();
            container.AddModifier(new ModifierA());
            container.AddModifier(new ModifierB()); // Discount B is available, but not enough products to trigger it
            container.PopulateProducts(new List<Product> { new ProductA(), new ProductB(), new ProductC(), new ProductD() });
            container.Scan("B");
            container.Scan("A");
            container.Scan("C");
            container.Scan("C");
            container.Scan("A");
            container.Scan("D");
            container.Scan("A");
            container.Scan("D");
            // Should be discounted for Product A, and undiscounted for the rest
            // 130 + 30 + 40 + 30 = 230
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(230));
        }

        //We should see an exception if we attempt to total a checkout with no products scanned.
        [Test]
        public void Test_CanCalculateTotalPrice_NoProducts()
        {
            var container = new Container();
            Assert.Throws<NoProductsException>(() => container.GetTotalPrice());
        }
        //We should see an exception if we attempt to total a checkout with no products scanned.
        [Test]
        public void Test_CanCalculateTotalPrice_Products_NoScannedProducts()
        {
            var container = new Container();
            container.PopulateProducts(new List<Product> { new ProductA() });
            Assert.Throws<NoScannedProductsException>(() => container.GetTotalPrice());
        }


        /// More complex discount scenarios:
        [Test]
        public void Test_CanApplyBetterDiscounts()
        {
            var container = new Container();
            var modifierC = new ModifierC();
            container.PopulateProducts(new List<Product> { new ProductA() });
            container.AddModifier(new ModifierA());
            container.AddModifier(modifierC);
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
            container.Scan("A");
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(modifierC.dealPrice));
        }

        // Percentage-based discount tests
        [Test]
        public void Test_ApplyPercentageDiscount()
        {
            var container = new Container();
            var modifierD = new ModifierD();
            container.PopulateProducts(new List<Product> { new ProductA() });
            container.AddModifier(modifierD);
            container.Scan("A");
            container.Scan("A");
            var totalPrice = container.GetTotalPrice();
            Assert.That(totalPrice, Is.EqualTo(90));
        }
    }
}
