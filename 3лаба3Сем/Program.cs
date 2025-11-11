using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Practice3{
  public class Program
  {
    static void NextStep(){Console.Write("\nНажмите любую клавишу для продолжения");Console.ReadLine();}
    static void Main(string[] args)
    {
      string filePath;
      FileHandler[] fileArray = new FileHandler[2];   //создаем массив размера 2 для хранения двух объектов класса FileClass.

      int select,run = 1;
      while (run==1)
      {
        Console.Clear();
        Console.WriteLine("Меню:");
        Console.WriteLine("1. Открыть файлы.");
        Console.WriteLine("2. Создать новый файл из повторяющихся слов в обоих файлах.");
        Console.WriteLine("3. Заменить каждое четное слово из первого файла на слово из второго.");
        Console.WriteLine("4. Заменить каждое нечетное слово из второго файла на слово из соответсвующее первого.");
        Console.WriteLine(new string('-',9));
        Console.WriteLine("5. Выход.");
        while (!int.TryParse(Console.ReadLine(), out select)){Console.WriteLine("Ошибка введите число!");}
        switch (select)
        {
          case 1:
            Console.Clear();
            Console.WriteLine("Введите название 1-го файла, который нужно открыть:");
            filePath = Console.ReadLine();
            if (filePath == null) filePath = "test1.txt";   //если в filename ничего не передано, задаем файл по умолчанию
            fileArray[0] = new FileHandler(filePath, true);
            Console.WriteLine("\nВведите название 2-го файла, который нужно открыть:");
            filePath = Console.ReadLine();
            if (filePath == null) filePath = "test2.txt";   //если в filename ничего не передано, задаем файл по умолчанию
            fileArray[1] = new FileHandler(filePath, true);       
            NextStep();
          break;
        
          case 2:
            Console.Clear();
            if (fileArray[0] == null || fileArray[1] == null){Console.WriteLine("Файлы не открыты.");break;}
            fileArray[0].CreateIntersectionFile(fileArray[1]);
            NextStep();
          break;
          
          case 3:
            Console.Clear();
            if (fileArray[0] == null || fileArray[1] == null){Console.WriteLine("Файлы не открыты.");break;}
            fileArray[0].ReplaceEvenWords(fileArray[1]);
            NextStep();
          break;

          case 4: 
            Console.Clear();
            if (fileArray[0] == null || fileArray[1] == null){Console.WriteLine("Файлы не открыты.");break;}
            fileArray[1].ReplaceOddWords(fileArray[0]);
            NextStep();
          break;

          case 5:
            Console.Clear();
            run = 0;
            if (fileArray[0] != null && fileArray[1] != null){fileArray[0].Dispose();fileArray[1].Dispose();}
            Console.WriteLine("Завершение работы программы...");
          break;

          default:
            Console.WriteLine("Неверный ввод.");
          break;
        }
      }
    }
  }
}
