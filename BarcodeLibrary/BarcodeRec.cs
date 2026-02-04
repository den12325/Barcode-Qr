using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BarcodeLibrary
{
    public record BarcodeRec : IBarcode
    {
        private static BarcodeType OutFormat { get; set; } = BarcodeType.Full;
        private string text;
        private string barcodeString;
        public string Text
        {
            get => text;
            set
            {
                if (text == value) return;
                text = value;
                barcodeString = BarcodeCommands.BarcodeCreate(value, OutFormat, true);
            }
        }
        string IBarcode.Text
        {
            get => text;
            set { }
        }
        public BarcodeRec(string text)
        {
            Text = text;
        }
        public override string ToString() => barcodeString;
    }
}
