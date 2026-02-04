using System.Text;

namespace BarcodeLibrary
{
    public class Barcode : IBarcode
    {
        private string text;
        private string barcodeString;
        private string BarcodeString => barcodeString;
        public static BarcodeType OutFormat { get; set; } = BarcodeType.Full;

        public string Text
        {
            get => text;
            set
            {
                if (text == value) return;
                text = value;
                barcodeString = BarcodeCommands.BarcodeCreate(value, OutFormat);
            }
        }

        public Barcode(string textForCoding)
        {
            Text = textForCoding;
        }

        public override string ToString() => barcodeString;

    }
}
