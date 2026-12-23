using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public class FileHandler : IDisposable 
  {
    private bool disposed = false;
    private string pathName;
    public IntPtr fileW;
    public FileHandler(string path, bool mode)  //конструктор с двумя параметрами: path - путь к файлу, mode - режим открытия 
    {                                         //(true - только для чтения, false - чтение и запись, при этом прежнее содержимое файла стирается   
      pathName = path;
      while(true){
        try{fileW = open(pathName, mode);} //Открытие файла.
        catch (ExternalException ex){
          Console.WriteLine("Ошибка! Вы пытаетесь открыть несуществующий файл");
          Console.WriteLine("\nВведите другой файл:");
          pathName = Console.ReadLine();
        }
      }
    }


    private void OpenFile(bool mode)  //метод открытия файла
    {
      if (fileW == IntPtr.Zero)      //открываем только если файл не открыт
      {
        try{fileW = open(pathName, mode);}
        catch (ExternalException){throw new Exception("Ошибка открытия файла.");}
      }
    }

    private void CloseFile()  //метод для закрытия файла
    {
      if (fileW != IntPtr.Zero)
      {
        try{close(fileW);}
        catch (ExternalException){throw new Exception("Ошибка закрытия файла.");}
        finally{fileW = IntPtr.Zero;} //обнуляем указатель после закрытия
      }
    }

    public void Dispose()
    {
      if (!disposed)
      {
        CloseFile();
        disposed = true;
      }
      GC.SuppressFinalize(this);
    }

    ~FileHandler(){Dispose();}

    public string Path{get{return pathName;}} 

    
    public int Length()       //метод для получения длины файла
    {
      int num;
      OpenFile(true);
      
      try{num = length(fileW);}
      catch (ExternalException)
      {
        Console.WriteLine("Неизвестная ошибка при вызове метода 'length'!");
        num = 0;
      }
      return num;
    }

     public void WriteToFile(string text)   //метод для записи в файл
     {
      OpenFile(false);      //открываем файл для записи
      
      try{write(fileW, text);}
      catch (ExternalException){Console.WriteLine("Ошибка при записи в файл!");}
      CloseFile();          //закрываем файл
    } 


    public List<string> ReadToList()      //метод для считывания данных из файла в список
    {
      OpenFile(true);       //открываем файл для чтения

      List<string> wordList = new();
      int len;
      try{len = length(fileW);}   //записываем длину файла
      catch (ExternalException)
      {
        Console.WriteLine("Неизвестная ошибка при использовании метода length!");
        len = 0;
      }
       
      bool check;

      for (int i = 1; i <= len; i++)    //пока i меньше длины файла, увеличиваем i 
      {
        StringBuilder sb = new();
        sb.Capacity = 255;
        
        try{check = read(fileW, i, sb);}
        catch (ExternalException)
        {
          Console.WriteLine("Ошибка при чтении файла!");
          check = false;
        }

        if (!check) break; //если чтение не удалось, выходим из цикла          

        wordList.Add(sb.ToString()); //добавляем слово в список
      }
      
      CloseFile();         //закрываем файл
      return wordList;
    }

    public void CreateIntersectionFile(FileHandler otherFile) // метод для создания нового файла с пересекающимися словами
    {
        List<string> wordsInThisFile = ReadToList(); // считываем слова из текущего файла
        List<string> wordsInOtherFile = otherFile.ReadToList(); // считываем слова из другого файла

        HashSet<string> intersectionWords = new HashSet<string>(wordsInThisFile); // используем HashSet для уникальности

        intersectionWords.IntersectWith(wordsInOtherFile); // оставляем только пересекающиеся слова

        // Записываем пересекающиеся слова в новый файл
        using (var fileStream = new FileStream("IntersectionFile.txt", FileMode.Create))
        using (var writer = new StreamWriter(fileStream))
        {
            writer.Write(string.Join(" ", intersectionWords)); // записываем пересекающиеся слова в новый файл
        }
    }

    public void ReplaceEvenWords(FileHandler otherFile) // метод для замены четных слов из первого файла на слова из второго файла
    {
        List<string> wordsFile1 = ReadToList(); // считываем слова из первого файла
        List<string> wordsFile2 = otherFile.ReadToList(); // считываем слова из второго файла
    
        List<string> resultWords = new List<string>(); // создаем новый список для хранения результата
    
        int evenWordIndex = 0; // индекс для отслеживания четных слов во втором файле
    
        // Сохраняем длины строк из первого файла
        List<int> lineLengths = new List<int>();
        StringBuilder currentLine = new StringBuilder();
        
        foreach (var word in wordsFile1)
        {
            currentLine.Append(word + " ");
            if (currentLine.Length > 0 && (currentLine.Length - 1) % 80 == 0) // предположим, что максимальная длина строки 80 символов
            {
                lineLengths.Add(currentLine.Length - 1); // добавляем длину текущей строки без последнего пробела
                currentLine.Clear(); // очищаем текущую строку для следующей
            }
        }
        
        // Добавляем оставшуюся часть, если она есть
        if (currentLine.Length > 0)
        {
            lineLengths.Add(currentLine.Length - 1);
        }
    
        int wordNumber = 1; // номер текущего слова
    
        for (int i = 0; i < wordsFile1.Count; i++)
        {
            if (wordNumber % 2 == 0) // Если номер слова четный
            {
                // Проверяем, есть ли соответствующее слово в другом файле
                if (evenWordIndex < wordsFile2.Count)
                {
                    resultWords.Add(wordsFile2[evenWordIndex]); // Заменяем на слово из второго файла
                    evenWordIndex++; // Увеличиваем индекс для следующего четного слова
                }
                else
                {
                    resultWords.Add(wordsFile1[i]); // Если нет слова во втором файле, оставляем слово из первого
                }
            }
            else
            {
                resultWords.Add(wordsFile1[i]); // Оставляем слово из первого файла, если номер нечетный
            }
    
            wordNumber++; // Увеличиваем номер текущего слова
        }
    
        // Теперь разбиваем результат на строки по длинам, которые мы сохранили
        StringBuilder finalResult = new StringBuilder();
        int currentIndex = 0;
    
        foreach (var length in lineLengths)
        {
            StringBuilder line = new StringBuilder();
            while (currentIndex < resultWords.Count && line.Length + resultWords[currentIndex].Length + 1 <= length)
            {
                if (line.Length > 0) line.Append(" "); // добавляем пробел между словами
                line.Append(resultWords[currentIndex]);
                currentIndex++;
            }
            finalResult.AppendLine(line.ToString()); // добавляем строку к финальному результату
        }
    
        WriteToFile(finalResult.ToString().TrimEnd()); // записываем результат в выходной файл
    }
    public void ReplaceOddWords(FileHandler otherFile) // метод для замены нечётных слов из второго файла на слова из первого файла
    {
        List<string> wordsFile1 = ReadToList(); // считываем слова из первого файла
        List<string> wordsFile2 = otherFile.ReadToList(); // считываем слова из второго файла
    
        List<string> resultWords = new List<string>(); // создаем новый список для хранения результата
    
        int minLength = Math.Min(wordsFile1.Count, wordsFile2.Count); // находим меньшую длину файлов
    
        for (int i = 0; i < wordsFile2.Count; i++)
        {
            int wordNumber = i + 1; // Номер слова (начинаем с 1)
    
            if (wordNumber % 2 == 1) // Если номер слова нечётный
            {
                resultWords.Add(wordsFile2[i]); // Оставляем нечётное слово из второго файла
            }
            else
            {
                // Заменяем чётное слово на соответствующее слово из первого файла, циклично
                resultWords.Add(wordsFile1[(wordNumber / 2 - 1) % minLength]); // Используем модуль для цикличного доступа
            }
        }
    
        // Теперь разбиваем результат на строки по длинам, которые мы сохранили
        StringBuilder finalResult = new StringBuilder();
        int currentIndex = 0;
    
        // Сохраняем длины строк из второго файла
        List<int> lineLengths = new List<int>();
        StringBuilder currentLine = new StringBuilder();
    
        foreach (var word in wordsFile2)
        {
            currentLine.Append(word + " ");
            if (currentLine.Length > 0 && (currentLine.Length - 1) % 80 == 0) // предположим, что максимальная длина строки 80 символов
            {
                lineLengths.Add(currentLine.Length - 1); // добавляем длину текущей строки без последнего пробела
                currentLine.Clear(); // очищаем текущую строку для следующей
            }
        }
    
        // Добавляем оставшуюся часть, если она есть
        if (currentLine.Length > 0)
        {
            lineLengths.Add(currentLine.Length - 1);
        }
    
        currentIndex = 0;
    
        foreach (var length in lineLengths)
        {
            StringBuilder line = new StringBuilder();
            while (currentIndex < resultWords.Count && line.Length + resultWords[currentIndex].Length + 1 <= length)
            {
                if (line.Length > 0) line.Append(" "); // добавляем пробел между словами
                line.Append(resultWords[currentIndex]);
                currentIndex++;
            }
            finalResult.AppendLine(line.ToString()); // добавляем строку к финальному результату
        }
    
        WriteToFile(finalResult.ToString().TrimEnd()); // записываем результат в выходной файл
    }




    //МЕТОДЫ ИЗ БИБЛИОТЕКИ
    [DllImport("file64.dll")]
    public static extern IntPtr open(string path, bool read);
    [DllImport("file64.dll")]
    public static extern void close(IntPtr fileW);
    [DllImport("file64.dll")]
    public static extern bool read(IntPtr fileW, int num, StringBuilder word);
    [DllImport("file64.dll")]
    public static extern void write(IntPtr fileW, string text);
    [DllImport("file64.dll")]
    public static extern int length(IntPtr fileW);
  }
