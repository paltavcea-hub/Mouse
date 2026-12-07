using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace PIS_laba1
{
    class RealEstate
    {
        public string Owner { get; set; }
        public DateTime RegDate { get; set; }
        public int Cost { get; set; }

        public void Print()
        {
            Console.WriteLine("Тип объекта: Недвижимость");
            Console.WriteLine("Владелец: " + Owner);
            Console.WriteLine("Дата учета: " + RegDate.ToString("yyyy.mm.dd"));
            Console.WriteLine("Стоимость: " + Cost + "руб.");
        }

        public static RealEstate CreateFromString(string input)
        {
            string[] parts = input.Split('"');
            if (parts.Length != 3)
            {
                Console.WriteLine("Ошибка ввода");
            }

            string type = parts[0].Trim();
            if (type != "Недвижимость")
            {
                Console.WriteLine("Неправильно набран объект " + type);
                return null;
            }

            string owner = parts[1];
            string[] rest = parts[2].Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (rest.Length != 2)
            {
                Console.WriteLine("Ошибка, введены не все данные");
                return null;
            }

            string[] d = rest[0].Split('.');
            DateTime regDate = new DateTime(int.Parse(d[0]),
                                           int.Parse(d[1]),
                                           int.Parse(d[2]));

            int cost = int.Parse(rest[1]);

            RealEstate obj = new RealEstate();
            obj.Owner = owner;
            obj.RegDate = regDate;
            obj.Cost = cost;

            return obj;
        }
    }

}
