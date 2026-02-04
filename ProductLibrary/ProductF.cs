using BarcodeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductLibrary
{
    public sealed class ProductF : HeaterProduct, IProduct
    {
        private BarcodeRec barcode;
        IBarcode IProduct.Barcode
        {
            get => barcode;
        }
        int IProduct.Id
        {
            get => Id;
            set { }
        }

        public new int Id
        {
            get => base.Id;
            set => barcode.Text = value.ToString();
        }

        public new BarcodeRec Barcode
        {
            get => barcode;
            set => barcode = value;
        }
        public ProductF(int id, string name, int price, double power, string color) : base(id, name, price, power, color)
        {
            barcode = new BarcodeRec($"{id}");
        }

        protected override string ProductType => "F";
        public override string ToString() => $"{ProductType}: {Name}\n{GetInfo()}\n{Barcode}";
    }
}
