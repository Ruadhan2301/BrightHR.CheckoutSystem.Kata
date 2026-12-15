using System;
using System.Collections.Generic;
using System.Text;

namespace BrightHR.CheckoutSystem.Models
{
    public class ModifierFixed: Modifier
    {
        public override decimal CalculateDiscountedValue (int quantity, decimal unitPrice)
        {
            // Calculate the number of full deals that can be applied
            int fullDeals = quantity / dealQuantity;
            // Calculate the total price for the full deals
            decimal totalDealPrice = fullDeals * dealPrice;
            // Calculate the remaining items that do not qualify for the deal
            int remainingItems = quantity % dealQuantity;
            // Calculate the total price for the remaining items at unit price
            decimal totalRemainingPrice = remainingItems * unitPrice;
            // Return the total discounted value
            return totalDealPrice + totalRemainingPrice;
        }
    }
}
