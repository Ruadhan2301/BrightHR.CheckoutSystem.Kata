using System;
using System.Collections.Generic;
using System.Text;
using BrightHR.CheckoutSystem.Models;

namespace BrightHR.CheckoutSystem.Tests.TestModifiers
{
    internal class ModifierB : ModifierFixed
    {
        public ModifierB()
        {
            sku = new string[] { "B" };
            dealQuantity = 2;
            dealPrice = 45;
        }
    }
}
