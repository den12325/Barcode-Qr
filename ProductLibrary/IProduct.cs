using BarcodeLibrary;
namespace ProductLibrary
{
    public interface IProduct
    {
        int Id { get; set; } // ID продукта
        string Name { get; set; } // Название продукта
        IBarcode Barcode { get; } // Штрих-код продукта

        event EventHandler<IdChangedEventArgs> IdChangeProduct; // Событие, вызываемое при изменении ID продукта
    }
}
