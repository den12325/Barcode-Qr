using ProductLibrary;
namespace ShowCase
{
    public interface IProductCase<T> where T : class, IProduct
    {
        int Id { get; set; } // ID витрины
        T this[int id] { get; set; } // Индексатор для доступа к продуктам по индексу
        void Push(T p); // Добавление продукта в первую свободную ячейку
        void Add(int index, T p); // Добавление продукта в указанный индекс
        void Delete(int index); // Удаление продукта по индексу
        void SortByIndex(); // Сортировка по ID
        void SortByName(); // Сортировка по имени
        int FindByIndex(int index); // Поиск продукта по ID
        int FindByName(string name); // Поиск продукта по имени

        event EventHandler<IdChangedEventArgs> ChangedId; // Событие, вызываемое при изменении ID витрины
    }
}
