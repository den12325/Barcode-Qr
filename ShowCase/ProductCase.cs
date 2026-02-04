using ProductLibrary;
using System.Text;

namespace ShowCase
{
    public class ProductCase<T> : IProductCase<T> where T : class, IProduct
    {
        public event EventHandler<IdChangedEventArgs> ChangedId; // Событие, вызываемое при изменении ID витрины
        private int _id; // ID витрины
        private T[] _prcase; // Массив продуктов на витрине

        public int Id // Свойство ID витрины с обработкой события при изменении
        {
            get { return _id; }
            set
            {
                if (_id != value)
                {
                    ChangedId?.Invoke(this, new IdChangedEventArgs { OldId = Id, NewId = value, Cntnr = this }); // Вызов события, если ID изменилось
                }
                _id = value;
            }
        }
        private ProductCase(int id, int size) // Приватный конструктор, создающий витрину с заданным ID и размером
        {
            _prcase = new T[size];
            Id = id;
        }
        public static implicit operator ProductCase<T>((int id, int capacity) data) => new(data.id, data.capacity); // Неявное преобразование кортежа (id, capacity) в ProductCase<T>

        public T this[int index] // Индексатор для доступа к продуктам по индексу
        {
            get
            {
                if (InValidIndex(index)) // Проверка на корректность индекса
                    return null;
                T tmp = _prcase[index]; // Временная переменная для хранения продукта
                _prcase[index] = null; // Удаляем продукт из массива (для отписки от событий)
                tmp?.Unsub(this); // Отписываем продукт от событий витрины
                _prcase[index] = tmp; // Возвращаем продукт обратно в массив
                return tmp;
            }
            set
            {
                if (InValidIndex(index)) // Проверка на корректность индекса
                    return;
                _prcase[index] = value; // Устанавливаем продукт в указанный индекс
                if (value is null) return; // Если значение null, то ничего не делаем
                value.Sub(this); // Подписываем продукт на события витрины
            }
        }
        private void UpdateBr() // Обновляет штрих-коды всех продуктов на витрине
        {
            for (int i = 0; i < _prcase.Length; i++)
            {
                _prcase[i].Update(this); // Вызывает метод Update для каждого продукта
            }
        }
        public void SortProducts(Comparison<T> comparer) // Сортирует продукты на витрине с помощью заданного компаратора
        {
            Array.Sort(_prcase, comparer);
            UpdateBr(); // Обновляет штрих-коды после сортировки
        }
        public void SortByIndex() => SortProducts((pr1, pr2) => pr1?.Id.CompareTo(pr2?.Id) ?? 0); // Сортировка по ID продукта
        public void SortByName() => SortProducts((pr1, pr2) => pr1?.Name.CompareTo(pr2?.Name) ?? 0); // Сортировка по имени продукта

        public int FindProduct(Predicate<T> predicate) => Array.FindIndex(_prcase, predicate); // Поиск продукта по предикату
        public int FindByIndex(int index) => FindProduct(pr => pr?.Id == index); // Поиск продукта по ID
        public int FindByName(string name) => FindProduct(pr => pr?.Name == name); // Поиск продукта по имени

        public override string ToString() // Переопределение метода ToString для вывода информации о витрине
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Витрина: {Id}, размер: {_prcase.Length}\n");
            for (int i = 0; i < _prcase.Length; i++)
            {
                sb.AppendLine(_prcase[i]?.ToString() ?? "Пустая ячейка"); // Вывод информации о каждом продукте или "Пустая ячейка"
            }
            sb.AppendLine("\nКонец витрины");
            return sb.ToString();
        }
        private bool InValidIndex(int index) => index < 0 || index >= _prcase.Length; // Проверка на корректность индекса
        public void Add(int index, T tmp) // Добавление продукта в указанный индекс
        {
            if (InValidIndex(index) || _prcase[index] != null)
                return;
            _prcase[index] = tmp;
            tmp.Update(this); // Обновляет штрих-код добавленного продукта
        }
        public void Push(T tmp) // Добавление продукта в первую свободную ячейку
        {
            int index = Array.FindIndex(_prcase, pr => pr == null);
            _prcase[index] = tmp;
            tmp.Update(this); // Обновляет штрих-код добавленного продукта
        }
        public void Delete(int index) // Удаление продукта по индексу
        {
            this[index] = null;
        }
    }
}
