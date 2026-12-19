using System;
using System.IO;
using System.Xml;
using System.Xml.Linq;
namespace FileSystemManager
{
    class Program
    {
        public static string cwf = @"C:\";  //current working file (full path)
        static public void Main()
        {
            while (true)
            {
                Console.Clear();
                PrintMainMenu();
            }
        }
        

        public static void PrintMainMenu()
        {
            if (isDir(cwf))
            {
                Console.WriteLine($"Текущая директория: {cwf}\n");
            }
            else
            {
                Console.WriteLine($"Текущий файл: {cwf}\n");
            }
            if (isDir(cwf))
            {
                
                if (Path.GetPathRoot(cwf) == cwf)
                {
                    Console.WriteLine("1. Посмотреть содержимое папки");
                    Console.WriteLine("2. Выход");
                    string choice_1 = Console.ReadLine();
                    switch (choice_1)
                    {
                        case "1": CheckContents(); break;
                        case "2": Exit(); break;
                    }
                }
                else
                {
                    Console.WriteLine("1. Посмотреть содержимое папки");
                    Console.WriteLine("2. Переместиться на уровень выше");
                    Console.WriteLine("3. Информация о папке");
                    Console.WriteLine("4. Выход");
                    string choice_2 = Console.ReadLine();
                    switch (choice_2)
                    {
                        case "1": CheckContents(); break;
                        case "2": cwf = Ascend(); break;
                        case "3": CheckInfo(); break;
                        case "4": Exit(); break;
                    }
                }
            }
            else
            {
                if (Path.GetExtension(cwf) == ".txt")
                {
                    Console.WriteLine("1. Просмотреть текстовое содержимое файла");
                    Console.WriteLine("2. Информация о файле");
                    Console.WriteLine("3. Переместиться на уровень выше");
                    Console.WriteLine("4. Запись в файл (в конец)");
                    Console.WriteLine("5. Выход");
                    string choice_3 = Console.ReadLine();
                    switch (choice_3)
                    {
                        case "1": CheckContents(); break;
                        case "2": CheckInfo(); break;
                        case "3": cwf = Ascend(); break;
                        case "4": Append(); break;
                        case "5": Exit(); break;
                    }
                }
                else
                {
                    Console.WriteLine("1. Информация о файле");
                    Console.WriteLine("2. Переместиться на уровень выше");
                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1": CheckInfo(); break;
                        case "2": cwf = Ascend(); break;
                    }
                }
            }
        }
        public static void CheckContents()
        {
            if (isDir(cwf))
            {
                PrintDirMenu();
            }
            else
            {
                Console.WriteLine($"Содержимое файла {Path.GetFileName(cwf)}");
                string[] readText = File.ReadAllLines(cwf);
                foreach (string line in readText)
                {
                    Console.WriteLine(line);
                }
                Console.ReadKey();
            }
        }
        public static void Exit()
        {
            Environment.Exit(0);
        }
        
        public static void CheckInfo()
        {
            Console.WriteLine($"Время создания: {File.GetCreationTimeUtc(cwf)}");
            Console.WriteLine($"Время последнего изменения: {File.GetLastWriteTimeUtc(cwf)}");
            Console.ReadKey();

        }

        public static string Ascend()
        {
            var parent = Directory.GetParent(cwf);
            return parent.ToString();
        }

        public static void Append()
        {
            Console.WriteLine("Введите текст: ");
            string text = Console.ReadLine();
            File.AppendAllText(cwf, text);
            Console.WriteLine("Текст успешно записан");
            Console.ReadKey();
        }

        public static void PrintDirMenu()
        {
            
            while (true)
            {
                bool exit = false;
                if (isDir(cwf))
                {
                    Console.Clear();
                    Console.WriteLine($"Содержимое папки {cwf}\n");
                    string[] contents = Directory.GetFileSystemEntries(cwf);
                    Dictionary<int, string> dict = new Dictionary<int, string>();
                    for (int i = 0; i < contents.Length; i++)
                    {
                        Console.WriteLine($"{i + 1} - {contents[i]}");
                        dict.Add(i, contents[i]);
                    }
                    Console.WriteLine("1. Добавить новую папку");
                    Console.WriteLine("2. Удалить файл или папку");
                    Console.WriteLine("3. Перейти к файлу или папке");
                    Console.WriteLine("4. Вернуться в главное меню");
                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1": Console.Clear(); AddNewDir(dict); break;
                        case "2": Delete(dict); break;
                        case "3": GoTo(dict); break;
                        case "4": exit = true; break;
                        default: Console.WriteLine("Невалидный ввод"); break;
                    }
                    if (exit)
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }
            }
        }

        public static void AddNewDir(Dictionary<int, string> dict)
        {
            Console.WriteLine("Введите название новой папки");
            string newDirName = Console.ReadLine();
            var newDirPath = Path.Combine(Path.TrimEndingDirectorySeparator(cwf), newDirName);
            if (dict.Values.Contains(newDirPath))
            {
                Console.WriteLine("Папка с таким названием уже существует");
                Console.ReadKey();
            }
            else
            {
                Directory.CreateDirectory(newDirPath);
                Console.WriteLine("Папка успешно создана");
                Console.ReadKey();
            }
        }

        public static void Delete(Dictionary<int, string> dict)
        {
            Console.WriteLine("Введите номер элемента, который хотите удалить");
            bool _ = int.TryParse(Console.ReadLine(), out int choice);
            if (dict.Keys.Contains(choice - 1))
            {
                if (isDir(dict[choice - 1]))
                {
                    Directory.Delete(dict[choice - 1], true);
                    Console.WriteLine("Успешно удалено");
                    Console.ReadKey();
                }
                else
                {
                    File.Delete(dict[choice - 1]);
                    Console.WriteLine("Успешно удалено");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.WriteLine("Невалидный номер");
                Console.ReadKey();
            }
        }

        public static void GoTo(Dictionary<int, string> dict)
        {
            Console.WriteLine("Введите номер элемента, к которому надо перейти");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Нужно ввести число");
                Console.ReadKey();
                return;
            }

            if (dict.ContainsKey(choice - 1))
            {
                cwf = dict[choice - 1];
            }
            else
            {
                Console.WriteLine("Невалидный номер");
                Console.ReadKey();
            }
        }
        public static bool isDir(string cwf)
        {
            FileAttributes attributes = File.GetAttributes(cwf);
            return attributes.HasFlag(FileAttributes.Directory);
        }
    }
}