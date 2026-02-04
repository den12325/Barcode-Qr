using BarcodeLibrary;
namespace ProductLibrary
{
    public abstract class Product : IProduct
    {
        private int _id; // ID продукта
        public event EventHandler<IdChangedEventArgs> IdChangeProduct; // Событие, вызываемое при изменении ID продукта

        public int Id // Свойство ID продукта с обработкой события при изменении
        {
            get => _id;
            set
            {
                int oldId = _id;
                _id = value;
                IdChangeProduct?.Invoke(this, new IdChangedEventArgs { OldId = oldId, NewId = value }); // Вызов события, если ID изменилось
                Barcode.Text = value.ToString(); // Обновление текста штрих-кода
            }
        }
        public string Name { get; set; } // Название продукта
        public IBarcode Barcode { get; } // Штрих-код продукта
        protected Product(int id, string name) // Конструктор
        {
            Barcode = new Barcode(id.ToString()); // Создание штрих-кода
            Id = id;
            Name = name;
        }

        protected abstract string GetInfo(); // Абстрактный метод для получения дополнительной информации о продукте
        protected abstract string ProductType { get; } // Абстрактное свойство для типа продукта
        public override string ToString() => $"{ProductType}: {Name}\n{GetInfo()}\n{Barcode}"; // Переопределение метода ToString
    }
}
