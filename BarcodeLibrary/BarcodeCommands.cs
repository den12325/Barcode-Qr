using System.Text;

namespace BarcodeLibrary
{
    public static class BarcodeCommands
    {
        public static string BarcodeCreate(string txt, BarcodeType tp, bool framed_t = false)
        {
            string brcode = BarcodeHelper.GetCode(txt);
            return Output(txt, brcode, tp, framed_t);
        }

        private static string Output(string txt, string brcode, BarcodeType tp, bool framed_t)
        {
            switch (tp)
            {
                case BarcodeType.Text:
                    return framed_t ? $"* {txt} *" : txt;
                case BarcodeType.Barcode:
                    return BarcodeToPrint(brcode);
                case BarcodeType.Full:
                    string barcodeDisplay = BarcodeToPrint(brcode);
                    //Середина текста
                    int indent = (brcode.Length - txt.Length) / 2;
                    string centeredText = new string(' ', Math.Max(indent, 0)) + (framed_t ? $"* {txt} *" : txt);
                    return $"{barcodeDisplay}{centeredText}";
                default:
                    return $"Ошибка выбора метода вывода текста {txt}";
            }
        }

        private static string BarcodeToPrint(string barcodeString)
        {
            StringBuilder BarcodeBuild = new StringBuilder();
            string fullLine = new string('█', barcodeString.Length);
            BarcodeBuild.AppendLine(fullLine); // Рамка
            // Штрихкод 
            for (int i = 0; i < BarcodeHelper.Height; i++)
            {
                BarcodeBuild.AppendLine(barcodeString);
            }
            BarcodeBuild.AppendLine(fullLine); // Рамка
            return BarcodeBuild.ToString();
        }
    }
}
