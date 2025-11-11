using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


struct Toys
{
    public string Name;      //Имя игрушки.
    public string Type;      //Тип игрушки.
    public float Price;      //Цена игрушки.
    public int Count;        //Количество.
    public int Age;          //Возрастные ограничения.

    public Toys(string name, string type, float price, int count, int age)
    {
        Name = name;
        Type = type;
        Price = price;
        Count = count;
        Age = age;
    }
}


//Класс для обработки файла.
class FileHandler
{
    //Функция для загрузки данных из файла.
    public static void LoadFile(List<Toys> toys, string filePath)
    {
        try
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split(',');
                    Toys toy = new Toys(data[0], data[1], float.Parse(data[2]), int.Parse(data[3]), int.Parse(data[4]));
                    toys.Add(toy);
                }

            }
            Console.WriteLine($"Данные успешно загружены из файла: {filePath}");
        }
        catch (Exception e){Console.WriteLine("Ошибка при загрузке данных: " + e.Message);}
    }

    //Функция для сохранения данных в файл.
    public static void SaveFile(List<Toys> toys, string filePath)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var toy in toys){writer.WriteLine($"{toy.Name},{toy.Type},{toy.Price},{toy.Count},{toy.Age}");}
            }
            Console.WriteLine($"Данные успешно сохранены в файл: {filePath}");
        }
        catch (Exception e){Console.WriteLine("Ошибка при сохранении данных: " + e.Message);}
    }

}


class ImplementationFucntions
{
    public static Toys AddToy()
    {
        Console.WriteLine("Введите название игрушки: ");
        string name = Console.ReadLine();
        Console.WriteLine("Введите тип игрушки: ");
        string type = Console.ReadLine();
        Console.WriteLine("Введите цену игрушки: ");
        float price = float.Parse(Console.ReadLine());
        Console.WriteLine("Введите количество: ");
        int count = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите возрастное ограничение: ");
        int age = int.Parse(Console.ReadLine());
        return new Toys(name, type, price, count, age);
    }

    //Функция вывода содержимого списка.
    public static void PrintToys(List<Toys> toys)
    {
        int i = 0;
        Console.WriteLine($"|{ "№",-3} | { "Название",-20} | { "Тип",-15} | { "Цена $",-10} | { "Количество",-12} | { "Возрастное ограничение +",-25 }|");
        foreach (var toy in toys)
        {
            i+=1;
            Console.WriteLine(new string('-', 102));
            Console.WriteLine($"|{i,-3} | {toy.Name,-20} | {toy.Type,-15} | {toy.Price,-10:F2} | {toy.Count,-12} | {toy.Age,-25}|");
        }
        Console.WriteLine(new string('-', 102));
    }

    //Функция удаления элемента списка.
    public static void DeleteToy(ref List<Toys> toys) 
    { 
        Console.Write("Введите индекс игрушки для удаления: "); 
        if (!int.TryParse(Console.ReadLine(), out int index) || index < 0 || index >= toys.Count){Console.WriteLine("Неверный индекс.");return;} 

        toys.RemoveAt(index); 
        Console.WriteLine($"Игрушка под индексом - {index} удалена."); 
    }
    
    //Функция сортировки списка.
    public static void SortToysByPrice(ref List<Toys> toys)
    {
        toys.Sort((x, y) => y.Price.CompareTo(x.Price));
        Console.WriteLine("Список игрушек отсортирован по цене.");
    }


    //Функция изменения элемента списка.
    public static void EditToy(List<Toys> toys)
    {
        if (toys.Count == 0){Console.WriteLine("Список игрушек пуст, вы не можете их отредактировать.");return;}

        int index;
        bool found = true;
        while (true)
        {
            Console.Write("Введите индекс игрушки для редактирования: "); 
            // Проверяем, что ввод является числом и находится в допустимом диапазоне
            if (int.TryParse(Console.ReadLine(), out index) && index >= 0 && index < toys.Count){found = true;break;}
            else{Console.WriteLine("Неверный индекс. Пожалуйста, попробуйте снова.");found = false;}
        }

        if (found)
        {
            Toys toy = toys[index];
            toys.RemoveAt(index);
            Console.Write("Введите новое имя: ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName)) toy.Name = newName;

            Console.Write("Введите новый тип: ");
            string newType = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newType)) toy.Type = newType;

            Console.Write("Введите новую цену: ");
            string inputPrice = Console.ReadLine();
            if (float.TryParse(inputPrice, out float newPrice)) toy.Price = newPrice;

            Console.Write("Введите кол-во: ");
            string inputCount = Console.ReadLine();
            if (int.TryParse(inputCount, out int newCount)) toy.Count = newCount;

            Console.Write("Введите новое возрастное ограничение: ");
            string inputAge = Console.ReadLine();
            if (int.TryParse(inputAge, out int newAge)) toy.Age = newAge;

            toys.Insert(index,toy);
        }

    }

    //Функция вывода содержимого списка по критериям.
    public static void DisplaySuitableToys(List<Toys> toys)
    {
        Console.Write("Введите минимальный возраст: ");
        int minAge = int.Parse(Console.ReadLine());
        Console.Write("Введите максимальную цену: ");
        float maxPrice = float.Parse(Console.ReadLine());

        Console.WriteLine($"\nИгрушки, подходящие детям от {minAge} лет и стоящие не более {maxPrice}:\n");
        bool foundToy = false;
        int i = 0;
        Console.WriteLine($"|{ "№",-3} | { "Название",-20} | { "Тип",-15} | { "Цена $",-10} | { "Количество",-12} | { "Возрастное ограничение +",-25 }|");
        foreach (var toy in toys)
        {
            if (toy.Age <= minAge && toy.Price <= maxPrice)
            {
                i+=1;
                Console.WriteLine(new string('-', 102));
                Console.WriteLine($"|{i,-3} | {toy.Name,-20} | {toy.Type,-15} | {toy.Price,-10:F2} | {toy.Count,-12} | {toy.Age,-25}|");
                foundToy = true;
            }
        }
        Console.WriteLine(new string('-', 102));

        if (!foundToy){Console.WriteLine("Нет игрушек, соответствующих заданным критериям.");}
    }

    //Функция посика самого дорого элемента.
    public static void MostExpensive(List<Toys> toys)
    {
        Console.Write("Введите категорию: "); 
        string type = Console.ReadLine(); 
        float price = 0;
        int index =0 ;
        bool foundToy = false; 
        for (int i = 0; i < toys.Count; i++) 
        { 
            var toy = toys[i]; 
            if (toy.Type == type && toy.Price >= price) 
            { 
                index = i;
                price = toy.Price;
                foundToy = true; 
            } 
        }

        if (foundToy){
            Console.Write("Самая дорогая игрушка в этой категории: "); 
            var findToy = toys[index];
            Console.WriteLine($"{findToy.Name}, цена - {findToy.Price}$"); 
        }


    }
    public static void NextStep(){Console.Write("\nНажмите любую клавишу для продолжения");Console.ReadLine();}
}


class Programm
{
    static void Main(string[] args)
    {
        List<Toys> toys = new List<Toys>();
        string filePath;

        Console.WriteLine("Введите название файла, c расширением (.txt/.bin)");
        filePath = Console.ReadLine();

        if (File.Exists(filePath)){FileHandler.LoadFile(toys, filePath);}
        else
        {
            Console.WriteLine("Файл не найден. Создаётся новый файл.");
            FileHandler.SaveFile(toys, filePath);
        }


        int menu,menu1,run = 1;
        while (run == 1)
        {
            Console.Clear();
            Console.WriteLine("Меню:");
            Console.WriteLine("1 - Показать все игрушки.");
            Console.WriteLine("2 - Добавить игрушку.");
            Console.WriteLine("3 - Удалить игрушку.");
            Console.WriteLine("4 - Изменить парметры игрушки.");
            Console.WriteLine("5 - Игршки до определнного возраста и цены.");
            Console.WriteLine("6 - Самая дорогая игрушка в категории.");
            Console.WriteLine("7 - Сортировка списка.");
            Console.WriteLine("8 - Выход");
            Console.Write("Выберите пункт: ");
            while (!int.TryParse(Console.ReadLine(), out menu)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
            switch(menu)
            {
                case 1:
                    Console.Clear();
                    ImplementationFucntions.PrintToys(toys);
                    ImplementationFucntions.NextStep();
                break;
                
                case 2:
                    Console.Clear();
                    int index;
                    Console.WriteLine("1 - Добавить в начало списка\n2 - Добавить в произвольное место\n");
                    while (!int.TryParse(Console.ReadLine(), out menu1)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                    if (menu1 == 1){toys.Insert(0,ImplementationFucntions.AddToy());}
                    if (menu1 == 2)
                    {
                        Console.WriteLine("Введите индекс, куда вставить игрушку");
                        index = int.Parse(Console.ReadLine());
                        toys.Insert(index,ImplementationFucntions.AddToy());
                    }
                    FileHandler.SaveFile(toys, filePath);
                    ImplementationFucntions.NextStep();
                break;

                case 3:
                    Console.Clear();
                    ImplementationFucntions.PrintToys(toys);Console.WriteLine("\n");
                    ImplementationFucntions.DeleteToy(ref toys);
                    FileHandler.SaveFile(toys, filePath);
                    ImplementationFucntions.NextStep();
                break;

                case 4:
                    Console.Clear();
                    ImplementationFucntions.PrintToys(toys);Console.WriteLine("\n");
                    ImplementationFucntions.EditToy(toys);
                    FileHandler.SaveFile(toys, filePath);
                    ImplementationFucntions.NextStep();
                break;

                case 5:
                    Console.Clear();
                    ImplementationFucntions.DisplaySuitableToys(toys);
                    ImplementationFucntions.NextStep();
                break;

                case 6:
                    Console.Clear();
                    ImplementationFucntions.MostExpensive(toys);
                    ImplementationFucntions.NextStep();
                break;

                case 7:
                    Console.Clear();
                    ImplementationFucntions.SortToysByPrice(ref toys);
                    FileHandler.SaveFile(toys, filePath);
                    ImplementationFucntions.NextStep();
                break;

                case 8:
                    run = 0;
                break;

                default:
                    Console.WriteLine("Такого пункта нет.");
                    ImplementationFucntions.NextStep();
                    break;
            }
        }

    }
}


