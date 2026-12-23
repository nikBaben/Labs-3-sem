using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace ToyShop
{
    class Program
    {
        public static void playToys(IPlayble toy)
        {
            toy.className();
            toy.play();
            toy.hide();

        }
        public static void ShowMenu()
        {
            Console.WriteLine("С каким объектом продолжить работу?");
            Console.WriteLine("1 - Конструктор.");
            Console.WriteLine("2 - Железная дорога.");
            Console.WriteLine("3 - Кукла.");
            Console.WriteLine("4 - Настольная игра.");
        }
        public static void NextStep(){Console.Write("\nНажмите любую клавишу для продолжения");Console.ReadLine();}

        private static void Main(string[] args)
        {
            bool flag = true;
            int menu,menu1,menu2;
            int count,index; 

            Constructor constructor = new Constructor();

            Constructor constructor1 = new Constructor();
            RailwayToy railway = new RailwayToy();
            Doll doll = new Doll();
            BoardGame boardGame = new BoardGame();

            
            while (flag)
            {  
                Console.Clear();
                Console.WriteLine("Задание 1:");
                Console.WriteLine("1 - Задать параметры игрушки.");
                Console.WriteLine("2 - Вывод свойств игрушки.");
                Console.WriteLine("3 - Распаковать игрушку.");
                Console.WriteLine("4 - Запаковать игрушку.");
                Console.WriteLine("5 - Проверить на соответсвие возврату (Статический метод).");
                Console.WriteLine("6 - Играть.");
                Console.WriteLine("7 - Перегруженный оператор.");
                Console.WriteLine(new string('-', 25));
                Console.WriteLine("8 - Перейти к заданию 2.\n");

                while (!int.TryParse(Console.ReadLine(), out menu)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                switch (menu)
                {
                    case 1:
                        Console.Clear();
                        constructor.SetData();
                        NextStep();
                    break;

                    case 2: 
                        Console.Clear();
                        Console.WriteLine(constructor.ToString());
                        NextStep();
                    break; 

                    case 3: 
                        Console.Clear();
                        constructor.unboxing();
                        NextStep();
                    break;

                    case 4: 
                        Console.Clear();
                        constructor.hide();
                        NextStep();
                    break;

                    case 5: 
                        Console.Clear();
                        Console.WriteLine("Вызван статический метод.");
                        Constructor.refund();
                        NextStep();
                    break;

                    case 6: 
                        Console.Clear();
                        constructor.play();
                        NextStep();
                    break;

                    case 7: 
                        int newPrice;
                        Console.Clear();
                        Console.WriteLine("Проверка работы перегруженного оператора.");
                        Console.WriteLine("Введите на сколько увелить стоимость продукта: ");
                        while (!int.TryParse(Console.ReadLine(), out newPrice)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                        constructor = constructor + newPrice;
                        Console.WriteLine(constructor.ToString());
                        NextStep();
                    break;

                    case 8: 
                        flag = false;
                    break;
                    default:
                        Console.WriteLine("Данного пункта меню не существует.");
                        NextStep();
                    break;


                }
            }
            flag = true;
            while (flag)
            {
                Console.Clear();
                Console.WriteLine("Задание 2:");
                Console.WriteLine("1 - Задать параметры объекта.");
                Console.WriteLine("2 - Вывод свойств объекта.");
                Console.WriteLine("3 - Методы объекта.");
                Console.WriteLine("4 - Имя объекта.");
                Console.WriteLine(new string('-', 25));
                Console.WriteLine("5 - Перейти к заданию 3.\n");
                while (!int.TryParse(Console.ReadLine(), out menu)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                switch (menu)
                {
                    case 1:
                        Console.Clear();
                        ShowMenu();
                        while (!int.TryParse(Console.ReadLine(), out menu1)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                        switch (menu1)
                        {
                            case 1:
                                Console.Clear();
                                constructor1.SetData();
                                NextStep();
                            break;

                            case 2:
                                Console.Clear();
                                railway.SetData();
                                NextStep();
                            break;

                            case 3:
                                Console.Clear();
                                doll.SetData();
                                NextStep();
                            break;

                            case 4:
                                Console.Clear();
                                boardGame.SetData();
                                NextStep();
                            break;
                        }
                    break;

                    case 2:
                        Console.Clear();
                        ShowMenu();
                        while (!int.TryParse(Console.ReadLine(), out menu1)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                        switch (menu1)
                        {
                            case 1:
                                Console.Clear();
                                Console.WriteLine(constructor1.ToString());
                                NextStep();
                            break;

                            case 2:
                                Console.Clear();
                                Console.WriteLine(railway.ToString());
                                NextStep();
                            break;

                            case 3:
                                Console.Clear();
                                Console.WriteLine(doll.ToString());
                                NextStep();
                            break;

                            case 4:
                                Console.Clear();
                                Console.WriteLine(boardGame.ToString());
                                NextStep();
                            break;
                        }
                    break;  

                    case 3:
                        Console.Clear();
                        ShowMenu();
                        while (!int.TryParse(Console.ReadLine(), out menu1)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                        switch (menu1)
                        {
                            case 1:
                                Console.Clear();
                                constructor.LegitCheck();
                                NextStep();
                            break;

                            case 2:
                                Console.Clear();
                                railway.insertBatteries();
                                NextStep();
                            break;

                            case 3:
                                Console.Clear();
                                doll.MoveIt();
                                NextStep();
                            break;

                            case 4:
                                Console.Clear();
                                boardGame.throwDice();
                                NextStep();
                            break;
                        }
                    break; 

                    case 4:
                        Console.Clear();
                        ShowMenu();
                        while (!int.TryParse(Console.ReadLine(), out menu1)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                        switch (menu1)
                        {
                            case 1:
                               constructor1.className();
                               NextStep();
                            break;

                            case 2:
                                railway.className();
                                NextStep();
                            break;

                            case 3:
                                doll.className();
                                NextStep();
                            break;

                            case 4:
                                boardGame.className();
                                NextStep();
                            break;
                        }

                    break;
                    case 5:
                        flag = false;
                    break;
                }
            
            }
            
            List<IPlayble> interfaceObjects = new List<IPlayble>{  //создаем список объектов классов, реализующих разработанный интерфейс
            new Constructor("от 5 лет","Звездные войны","Конструктор",150,1050,10,true),           //добавляем по 1 объекту каждого класса с заполненными параметрами
            new RailwayToy("от 2","Томас","Железная дорога",1,500,5,true),
            new Doll("от 0","Медведь","Кукла",1,2500,0,true),
            new BoardGame("6+","Монополия","Настольная игра",47,4500,6,true),
            new VideoGame("18+","Astro Bot","Компьютерная игра",1,5000,18,true)
            };
            flag = true;
            while (flag)
            {
                Console.Clear();
                Console.WriteLine("Задание 3:");
                Console.WriteLine("1. Добавить объект в список.");
                Console.WriteLine("2. Вывести свойства объектов из списка.");
                Console.WriteLine("3. Выполнить методы объектов из списка.");
                Console.WriteLine("4. Вывести всю информацию о всех объектах в списке.");
                Console.WriteLine("5. Выполнить созданную функции с указанным объектом из списка.");
                Console.WriteLine("6. Завершение работы.");
                while (!int.TryParse(Console.ReadLine(), out menu)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                switch (menu)
                {
                    case 1: 
                        Console.Clear();
                        ShowMenu();
                        while (!int.TryParse(Console.ReadLine(), out menu2)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                        switch (menu2)
                        {
                            case 1:
                            Console.Clear();
                            interfaceObjects.Add(new Constructor());
                            interfaceObjects.Last().SetData();
                            NextStep();
                            break;

                            case 2:
                            Console.Clear();
                            interfaceObjects.Add(new RailwayToy());
                            interfaceObjects.Last().SetData();
                            NextStep();
                            break;

                            case 3:
                            Console.Clear();
                            interfaceObjects.Add(new Doll());
                            interfaceObjects.Last().SetData();
                            NextStep();
                            break;

                            case 4:
                            Console.Clear();
                            interfaceObjects.Add(new BoardGame());
                            interfaceObjects.Last().SetData();
                            NextStep();
                            break;

                            case 5:
                            Console.Clear();
                            interfaceObjects.Add(new VideoGame());
                            interfaceObjects.Last().SetData();
                            NextStep();
                            break;
                        }
                    break;

                    case 2:
                        Console.Clear();
                        count=0;
                        foreach (IPlayble toyObject in interfaceObjects){
                        Console.WriteLine($"Свойство name и price объекта списка под индексом [{count}] = {toyObject.name},{toyObject.price}");
                        count++;
                        }
                        NextStep();
                    break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine("Для демонстрации у каждого из объектов списка будет вызван только метод play");
                        count=0;
                        foreach (IPlayble toyObject in interfaceObjects){
                        Console.WriteLine($"Выполнение методов объекта списка под индексом [{count}]:");
                        toyObject.play();
                        count++;                  //подсчет индексов
                        Console.WriteLine("");
                        }
                        NextStep();
                    break;

                    case 4:
                        Console.Clear();
                        count = 0;
                        foreach (IPlayble toyObject in interfaceObjects){
                        Console.WriteLine($"Информация об объекте с индексом [{count}]:");
                        Console.WriteLine(toyObject.ToString());
                        toyObject.className();
                        Console.WriteLine("--------------------------------------------------------------------");
                        count++;        
                        }
                        NextStep();
                    break;

                    case 5:
                        Console.Clear();
                        Console.WriteLine("Введите индекс объекта, для которого вы хотите использовать функцию playToys: ");
                        while (!int.TryParse(Console.ReadLine(), out index)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");}
                        playToys(interfaceObjects[index]);
                        NextStep();
                    break;

                    case 6:
                        flag = false;
                        Console.WriteLine("Заврешение работы");
                    break;

                }
            }
        }
    }
}