using System;
using System.Collections.Generic;
using System.Text;
using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem.Tests.TestModifiers
{
    internal class ModifierD : Modifier
    {
        public ModifierD()
        {
            sku = new string[] { "A" };
            modifierType = ModifierType.PercentageDiscount;
            dealQuantity = 1;
            dealPrice = 10; //10% discount
        }
    }
}
