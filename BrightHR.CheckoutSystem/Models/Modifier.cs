using System;
using System.Collections.Generic;
using System.Text;

namespace BrightHR.CheckoutSystem.Models
{
    // This class represents a modification that can be applied to one or more products in the checkout system.
    // For example, a modification could be a discount or a special offer that affects the product's price.
    // At this point, my intent would be that we create a list of products through the checkout system,
    //  and then query a list of available modifications that can be applied to those products.
    // The modifications would then be applied to the products, and the final price would be calculated.
    public class Modifier
    {
        public string[] sku { get; set; }
        public int dealQuantity { get; set; }
        public decimal dealPrice { get; set; }

        public virtual decimal CalculateDiscountedValue(int quantity, decimal unitPrice)
        {
            // Base implementation does nothing, derived classes will override this method
            return 0;
        }
    }
}
