using ProductLibrary;
namespace ShowCase
{
    public static class Extended
    {
        public static void Update<T>(this IProduct material, IProductCase<T> Vitr) where T : class, IProduct
        {
            material.Barcode.Text = $"{Vitr.Id} {Vitr.FindByIndex(material.Id) + 1} {material.Id}"; // Обновляет текст штрих-кода
        }
        public static void Sub<T>(this IProduct material, IProductCase<T> Vitr) where T : class, IProduct
        {
            if (Vitr == null) return;
            Vitr.ChangedId += (sender, e) => Update(material, Vitr); // Подписываем продукт на событие изменения ID витрины
            material.IdChangeProduct += (sender, e) => Update(material, Vitr); // Подписываем продукт на событие изменения своего ID
        }

        public static void Unsub<T>(this IProduct material, IProductCase<T> Vitr) where T : class, IProduct
        {
            if (material == null || Vitr == null) return;
            Vitr.ChangedId -= (sender, e) => Update(material, Vitr); // Отписываем продукт от события изменения ID витрины
            material.IdChangeProduct -= (sender, e) => Update(material, Vitr); // Отписываем продукт от события изменения своего ID
        }

    }
}
