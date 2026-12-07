using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace PIS_laba1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string filename = "realestate.txt";

            List<RealEstate> objects = new List<RealEstate>();
            bool running = true;

            while (running)
            {
                Console.WriteLine("Меню:");
                Console.WriteLine("1.Добавить объект");
                Console.WriteLine("2.Показать все объекты");
                Console.WriteLine("3.Выход");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":

                        Console.WriteLine("Введите описание объекта в формате: Недвижимость \"Владелец\" гггг.мм.дд стоимость ");
                        string input = Console.ReadLine();

                        RealEstate NewObjk = RealEstate.CreateFromString(input);
                        if (NewObjk != null)
                        {
                            objects.Add(NewObjk);
                            Console.WriteLine("Объект добавлен");

                        }
                        break;

                    case "2":
                        if (objects.Count == 0)
                        {
                            Console.WriteLine("Список пуст");
                        }
                        else
                        {
                            for (int i = 0; i < objects.Count; i++)
                            {
                                Console.WriteLine("Объект " + (i + 1));
                                objects[i].Print();
                            }
                        }
                        break;

                    case "3":
                        running = false;
                        Console.WriteLine("Выход из программы...");
                        break;

                    default:
                        Console.WriteLine("Попробуйте снова \n");
                        break;
                }
            }
        }

    }
}























































        //static void SaveFile(List<RealEstate> list, string filename)
        //{
        //    List<string> lines = new List<string>();

        //    foreach (RealEstate obj in list)
        //    {
        //        string line = $"Недвижимость \"{obj.Owner}\" {obj.RegDate:yyyy.mm.dd}{obj.Cost}";
        //        lines.Add(line);
        //    }

        //    System.IO.File.WriteAllLines(filename, lines);
        //    Console.WriteLine($"Сохранено {list.Count} объектов в файл {filename}");
        //}

        //static List<RealEstate> LoadFromFile(string filename)
        //{
        //    List<RealEstate> loadedObjects = new List<RealEstate>();

        //    if (!System.IO.File.Exists(filename))
        //    {
        //        Console.WriteLine("Файл не найден");
        //        return loadedObjects;
        //    }

        //    string[] lines = System.IO.File.ReadAllLines(filename);

        //    foreach (string line in lines)
        //    {
        //        RealEstate obj = RealEstate.CreateFromString(line);
        //        if (obj != null)
        //        {
        //            loadedObjects.Add(obj);
        //        }
        //    }

        //    Console.WriteLine($"Загружено {loadedObjects.Count} объектов из файла {filename}");
        //    return loadedObjects;
        //}

    }
}


