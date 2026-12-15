using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.HerancaPolimorfismo.ExProduct.Entities
{
    class ImportedProduct : Product
    {
        public double CustomsFee { get; set; }
        public ImportedProduct()
        {
        }
        public ImportedProduct(string name, double price, double customsFee) : base(name, price)
        {
            CustomsFee = customsFee;
            Price += CustomsFee;
        }
        public override string PriceTag()
        {
            return base.PriceTag() + " (Customs Fee: $ " + CustomsFee.ToString("F2") + ")";
        }
    }
}
