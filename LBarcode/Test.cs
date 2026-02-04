using ProductLibrary;
using ShowCase;
static void Test()
{
    var p1 = new ProductF(1, "Никифор", 200, 2.0, "Серый");
    var p2 = new HeaterProduct(2, "Ника", 202, 2.8, "Черный");
    var p3 = new HeaterProduct(3, "Ник", 222, 2.5, "Черныш");
    IProductCase<IProduct> sc = (ProductCase<IProduct>)(2, 10);
    sc[0] = p1;
    sc[1] = p2;
    sc[2] = p3;
    Console.WriteLine(sc.ToString());
    while (true)
    {
        Console.WriteLine("Выберите действие" + "\n"
            + "1.Вывести витрину" + "\n"
            + "2.Добавить товар " + "\n"
            + "3.Добавить особый товар " + "\n"
            + "4.Удалить товар " + "\n"
            + "5.Поиск товара по идентификатору " + "\n"
            + "6.Сортировка витрины по именам " + "\n"
            + "7.Сортировка витрины по идентификаторам " + "\n"
            + "8.Поиск товара по имени");
        int.TryParse(Console.ReadLine(), out int numberAction);
        switch (numberAction)
        {
            case 1:
                Console.WriteLine(sc);
                break;
            case 2:
                {
                    Console.WriteLine("Введите идентификатор товара");
                    int.TryParse(Console.ReadLine(), out int idPr);
                    Console.WriteLine("Введите название товара");
                    string namePr = Console.ReadLine();
                    Console.WriteLine("Введите стоимость товара");
                    int.TryParse(Console.ReadLine(), out int pricePr);
                    Console.WriteLine("Введите мощность товара");
                    double.TryParse(Console.ReadLine(), out double powerPr);
                    Console.WriteLine("Введите цвет товара");
                    string colorPr = Console.ReadLine();
                    var pr = new HeaterProduct(idPr, namePr, pricePr, powerPr, colorPr);
                    sc.Push(pr);
                    break;
                }
            case 3:
                {
                    Console.WriteLine("Введите идентификатор товара");
                    int.TryParse(Console.ReadLine(), out int idPr);
                    Console.WriteLine("Введите название товара");
                    string namePr = Console.ReadLine();
                    Console.WriteLine("Введите стоимость товара");
                    int.TryParse(Console.ReadLine(), out int pricePr);
                    Console.WriteLine("Введите мощность товара");
                    double.TryParse(Console.ReadLine(), out double powerPr);
                    Console.WriteLine("Введите цвет товара");
                    string colorPr = Console.ReadLine();
                    var pr = new ProductF(idPr, namePr, pricePr, powerPr, colorPr);
                    sc.Push(pr);
                    break;
                }
            case 4:
                Console.WriteLine("Введите позицию товара который необходимо удалить");
                int indexProduct;
                int.TryParse(Console.ReadLine(), out indexProduct);
                sc.Delete(indexProduct - 1);
                break;
            case 5:
                Console.WriteLine("Введите индекс товара который необходимо найти");
                int indexFindProduct;
                int.TryParse(Console.ReadLine(), out indexFindProduct);
                if (sc.FindByIndex(indexFindProduct) != -1)
                {
                    Console.WriteLine($"Данный товар расположен на витрине под номером {sc.FindByIndex(indexFindProduct) + 1}");
                }
                else Console.WriteLine("Товара с данным идентификатором не существует");
                break;
            case 6:
                sc.SortByName();
                Console.WriteLine("Витрина была отсортирована по именам");
                break;
            case 7:
                sc.SortByIndex();
                Console.WriteLine("Витрина была отсортирована по идентификаторам");
                break;
            case 8:
                Console.WriteLine("Введите имя товара который необходимо найти");
                string name = Console.ReadLine();
                if (sc.FindByName(name) != -1)
                {
                    Console.WriteLine($"Данный товар расположен на витрине под номером {sc.FindByName(name) + 1}");
                }
                else Console.WriteLine("Товара с данным именем не существует");
                break;
            default:
                Console.WriteLine("Такого действия не существует, повторите попытку");
                break;
        }
    }
}
Test();