using System;
using System.Globalization;
using System.Text;

namespace RentalApp
{
    internal class Program
    {
        const int Capacity = 100;
        static int[] ids = new int[Capacity];
        static string[] addresses = new string[Capacity];   // "Район, вулиця, будинок"
        static int[] rooms = new int[Capacity];
        static double[] areas = new double[Capacity];
        static int[] floors = new int[Capacity];
        static decimal[] prices = new decimal[Capacity];
        static DateTime[] published = new DateTime[Capacity];
        static bool[] isRented = new bool[Capacity];

        static int count = 0;   // скільки комірок заповнено
        static int nextId = 1;  // код наступного оголошення

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Seed();
            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("Оренда житла");
                Console.WriteLine("1 — додати оголошення");
                Console.WriteLine("2 — показати всі");
                Console.WriteLine("3 — знайти за кодом");
                Console.WriteLine("4 — видалити за кодом");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");
                string choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1": AddListing(); break;
                    case "2": PrintAll(); break;
                    case "3": FindById(); break;
                    case "4": DeleteById(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту меню."); break;
                }
            }
            Console.WriteLine("Роботу завершено.");
        }
        static void Store(string address, int roomCount, double area, int floor,
                          decimal price, DateTime date, bool rented)
        {
            ids[count] = nextId;
            addresses[count] = address;
            rooms[count] = roomCount;
            areas[count] = area;
            floors[count] = floor;
            prices[count] = price;
            published[count] = date;
            isRented[count] = rented;
            count++;
            nextId++;
        }
        static void Seed()
        {
            Store("Центр, Корятовича 12", 2, 54.5, 3, 12000m, new DateTime(2025, 11, 1), false);
            Store("Боздош, Минайська 7", 1, 32.0, 5, 7500m, new DateTime(2025, 11, 10), true);
            Store("Центр, Капушанська 20", 3, 78.0, 2, 18000m, new DateTime(2025, 11, 15), false);
        }
        static int IndexOfId(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id) return i;
            }
            return -1;
        }

        // Район = текст адреси до першої коми
        static string District(string address)
        {
            return address.Split(',')[0].Trim();
        }
        static string ReadText(string text)
        {
            while (true)
            {
                Console.Write(text);
                string s = (Console.ReadLine() ?? "").Trim();
                if (s.Length > 0) return s;
                Console.WriteLine("Поле не може бути порожнім.");
            }
        }
        static int ReadInt(string text, int min)
        {
            while (true)
            {
                Console.Write(text);
                if (int.TryParse(Console.ReadLine(), out int x) && x >= min) return x;
                Console.WriteLine($"Потрібне ціле число не менше {min}.");
            }
        }
        static double ReadDouble(string text)
        {
            while (true)
            {
                Console.Write(text);
                string s = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double x) && x > 0)
                    return x;
                Console.WriteLine("Потрібне додатне число.");
            }
        }
        static decimal ReadDecimal(string text)
        {
            while (true)
            {
                Console.Write(text);
                string s = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal x) && x > 0)
                    return x;
                Console.WriteLine("Потрібне додатне число.");
            }
        }
        static DateTime ReadDate(string text)
        {
            while (true)
            {
                Console.Write(text);
                if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime d))
                    return d;
                Console.WriteLine("Формат дд.мм.рррр, наприклад 05.11.2025.");
            }
        }
        // 1 Додати
        static void AddListing()
        {
            if (count >= Capacity)
            {
                Console.WriteLine($"Сховище заповнене: максимум {Capacity} оголошень.");
                return;
            }
            string address = ReadText("Адреса (Район, вулиця, будинок): ");
            int roomCount = ReadInt("Кількість кімнат: ", 1);
            double area = ReadDouble("Площа, м²: ");
            int floor = ReadInt("Поверх: ", 1);
            decimal price = ReadDecimal("Ціна за місяць, грн: ");
            DateTime date = ReadDate("Дата публікації (дд.мм.рррр): ");

            Store(address, roomCount, area, floor, price, date, false);
            Console.WriteLine($"Додано оголошення №{ids[count - 1]} у позицію {count - 1}.");
        }
        //  2 Показати всі 
        static void PrintAll()
        {
            if (count == 0)
            {
                Console.WriteLine("Оголошень поки немає.");
                return;
            }
            Console.WriteLine();
            Console.WriteLine($"{"№",3} | {"Адреса",-24} | {"Кімн",5} | {"Площа",6} | {"Поверх",6} | {"Ціна",10} | {"Дата",-10} | Стан");
            Console.WriteLine(new string('-', 90));
            int rentedCount = 0;
            for (int i = 0; i < count; i++)
            {
                string state = isRented[i] ? "здано" : "вільно";
                Console.WriteLine($"{ids[i],3} | {addresses[i],-24} | {rooms[i],5} | {areas[i],6:F1} | " +
                                  $"{floors[i],6} | {prices[i],10:F2} | {published[i]:dd.MM.yyyy} | {state}");
                if (isRented[i]) rentedCount++;
            }
            Console.WriteLine($"Усього оголошень: {count}, здано: {rentedCount}.");
            PrintAveragePerDistrict();
        }

        // Середня ціна за м² по районах
        static void PrintAveragePerDistrict()
        {
            string[] districts = new string[count];
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string d = District(addresses[i]);
                if (Array.IndexOf(districts, d) == -1)
                {
                    districts[found] = d;
                    found++;
                }
            }
            Console.WriteLine("Середня ціна за м² по районах:");
            for (int k = 0; k < found; k++)
            {
                double sum = 0;
                int n = 0;
                for (int i = 0; i < count; i++)
                {
                    if (District(addresses[i]) == districts[k])
                    {
                        sum += (double)prices[i] / areas[i];
                        n++;
                    }
                }
                Console.WriteLine($"  {districts[k],-12} {sum / n,8:F2} грн/м²");
            }
        }

        //  3 Знайти 
        static void FindById()
        {
            Console.Write("Код оголошення: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Код має бути цілим числом.");
                return;
            }

            int index = IndexOfId(id);
            if (index == -1)
            {
                Console.WriteLine($"Оголошення №{id} немає.");
                return;
            }

            Console.WriteLine($"Знайдено в позиції {index}:");
            Console.WriteLine($"  адреса:   {addresses[index]}");
            Console.WriteLine($"  кімнат:   {rooms[index]}");
            Console.WriteLine($"  площа:    {areas[index]:F1} м²");
            Console.WriteLine($"  поверх:   {floors[index]}");
            Console.WriteLine($"  ціна:     {prices[index]:F2} грн/міс");
            Console.WriteLine($"  дата:     {published[index]:dd.MM.yyyy}");
            Console.WriteLine($"  стан:     {(isRented[index] ? "здано" : "вільно")}");
        }

        
        static void DeleteById()
        {
            Console.Write("Код оголошення для видалення: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Код має бути цілим числом.");
                return;
            }
            int index = IndexOfId(id);
            if (index == -1)
            {
                Console.WriteLine($"Оголошення №{id} немає.");
                return;
            }
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                addresses[i] = addresses[i + 1];
                rooms[i] = rooms[i + 1];
                areas[i] = areas[i + 1];
                floors[i] = floors[i + 1];
                prices[i] = prices[i + 1];
                published[i] = published[i + 1];
                isRented[i] = isRented[i + 1];
            }
            count--;
            ids[count] = 0;
            addresses[count] = "";
            rooms[count] = 0;
            areas[count] = 0;
            floors[count] = 0;
            prices[count] = 0m;
            published[count] = default;
            isRented[count] = false;

            Console.WriteLine($"Оголошення №{id} видалено.");
            PrintAll();
        }
    }
}