using System;
using System.Collections.Generic;
using System.Text;
using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem.Tests.TestModifiers
{
    internal class ModifierC : Modifier
    {
        public ModifierC()
        {
            sku = new string[] { "A" };
            modifierType = ModifierType.FixedDiscount;
            dealQuantity = 4;
            dealPrice = 110; // 50 * 4 = 200, so this is a discount of 90
        }
    }
}
