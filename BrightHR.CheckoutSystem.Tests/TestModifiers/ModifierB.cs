using System;
using System.Collections.Generic;
using System.Text;
using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem.Tests.TestModifiers
{
    internal class ModifierB : Modifier
    {
        public ModifierB()
        {
            sku = new string[] { "B" };
            modifierType = ModifierType.FixedDiscount;
            dealQuantity = 2;
            dealPrice = 45;
        }
    }
}
