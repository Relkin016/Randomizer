using System;
using System.IO;
using System.Windows.Forms;

namespace Randomizer
{
    class Program
    {
        [STAThread] //Атрибут для копирования  буфер обмена
        static void Main()
        {
            int n = 0, count = 0;
            Random random = new();
            string[] Ans = new string[n];
            string result = null;
            while (true)
            {
                Console.WriteLine("Меню выбора рандомайзера\n");
                Console.WriteLine("1. Орёл/решка\n2. Игральный кубик\n3. Карты\n4. Барабан из поля чудес\n5. Цифра в диапазоне\n6. Координаты\n7. Показать прошлые значения\n8. О программе\n9. Выйти из программы");
                Console.WriteLine("0. Сохранить ответы в файл");
                string input = Console.ReadLine();
                bool ex = byte.TryParse(input, out byte a);
                if (ex != true) a = 255;
                int c;
                switch (a)
                {
                    case 1:
                        c = random.Next(10);
                        if (c < 5) result = "Решка";
                        else if (c >= 5) result = "Орел";
                        Console.WriteLine(result);
                        break;

                    case 2:
                        result = $"На кубику выпала цифра {random.Next(1, 6)}";
                        Console.WriteLine(result);
                        break;

                    case 3:
                        Console.WriteLine("Выберите колоду:\n1. На 36\n2. На 54");
                        input = Console.ReadLine(); ex = byte.TryParse(input, out a); if (ex != true) a = 255;
                        if (a == 1)
                        {
                            string[] CardM = { "пика", "креста", "бубна", "черва" };
                            string[] CardN = { "6", "7", "8", "9", "10", "Валетт", "Дама", "Король", "Туз" };
                            c = random.Next(3);
                            int d = random.Next(8);
                            result = CardN[d] + " " + CardM[c];
                            Console.WriteLine(result);
                        }
                        else if (a == 2)
                        {
                            string[] CardJ = { "Крастный Джокер", "Черный Джокер" };
                            string[] CardM = { "пика", "креста", "бубна", "черва" };
                            string[] CardN = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "Валетт", "Дама", "Король", "Туз" };
                            int e = random.Next(53);
                            e += 1;
                            if ((e == 10) || (e == 20))
                            {
                                e = random.Next(10);
                                if (e <= 5) result = CardJ[1];
                                else result = CardJ[2];
                                Console.WriteLine(result);
                            }
                            else if ((e != 10) && (e != 20))
                            {
                                c = random.Next(0, 3);
                                int d = random.Next(0, 8);
                                result = CardN[d] + " " + CardM[c];
                                Console.WriteLine(result);
                            }

                        }
                        else Console.WriteLine("Не верный вариант"); result = null;
                        break;

                    case 4:
                        switch (random.Next(1, 15))
                        {
                            case 1: result = "Сектор +"; Console.WriteLine(result); break;
                            case 2:
                            case 12: result = "5 очков"; Console.WriteLine(result);break;
                            case 9:
                            case 3: result = "Дуля"; Console.WriteLine(result); break;
                            case 8:
                            case 4: result = "10 очков"; Console.WriteLine(result); break;
                            case 5: result = "25 очков"; Console.WriteLine(result); break;
                            case 15:
                            case 6: result = "15 очков"; Console.WriteLine(result); break;
                            case 7: result = "Сектор Приз"; Console.WriteLine(result); break;
                            case 10:
                            case 16: result = "20 очков"; Console.WriteLine(result); break;
                            case 11: result = "x4"; Console.WriteLine(result); break;
                            case 13: result = "x2 очков"; Console.WriteLine(result); break;
                            case 14: result = "Банкрот"; Console.WriteLine(result); break;
                        }
                        break;

                    case 5:
                        Console.WriteLine("Введите 1-е число");
                        int n1 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Введите 2-е число");
                        int n2 = int.Parse(Console.ReadLine());
                        result = "Ваше число - " + random.Next(n1, n2);
                        Console.WriteLine(result);
                        break;

                    case 6:
                        Console.WriteLine("1. Ввести свой диапазон");
                        Console.WriteLine("2. Рандом диапазон от -100000 до 100000");
                        input = Console.ReadLine(); ex = byte.TryParse(input, out a); if (ex != true) a = 255;
                        string coordinates, x = null, y = null, z = null;
                        if (a == 1)
                        {
                            Console.WriteLine("Введите 1-е число");
                            n1 = int.Parse(Console.ReadLine());
                            Console.WriteLine("Введите 2-е число");
                            n2 = int.Parse(Console.ReadLine());
                            result = ($"x = {random.Next(n1, n2)}; y = {random.Next(n1, n2)}; z = {random.Next(n1, n2)}");
                        }
                        else if (a == 2)
                        {
                            x = Convert.ToString(random.Next(-100000, 100000));
                            y = Convert.ToString(random.Next(-100000, 100000));
                            z = Convert.ToString(random.Next(-100000, 100000));
                            result = ($"x = {random.Next(-100000, 100000)}; y = {random.Next(-100000, 100000)}; z = {random.Next(-100000, 100000)}");
                        }
                        Console.WriteLine(result);
                        coordinates = $"{x} {y} {z}";  //Переменная для копирования в буфер обмена
                        Clipboard.SetText(coordinates);     //Копирует в буфер обмена
                        Console.WriteLine("Координаты успешно скопированы в буфер обмена");
                        break;

                    case 7:
                        Console.WriteLine();
                        foreach (string ya in Ans)
                        {
                            count++;
                            Console.WriteLine(count + ". " + ya);
                        }
                        count = 0;
                        result = null;
                        break;

                    case 8:
                        Console.WriteLine("\n1. Что нового\n2. Разработчик\n"); //Добавить системные требования
                        input = Console.ReadLine(); ex = byte.TryParse(input, out a); if (ex != true) a = 255;
                        if (a == 1)
                        {
                            Console.WriteLine("v0.1     Первая Beta");
                            Console.WriteLine("v0.2     Добавлена колода на 54 карты");
                            Console.WriteLine("v0.3     Добавлена функция сохранения в результатов (Beta-функция)");
                            Console.WriteLine("v0.4     Исправлены ошибки, связанные с сохранением результатов");
                            Console.WriteLine("v1.0     Первый релиз. Добавлен барабан Якубовича");
                            Console.WriteLine("v1.1     Добавлен пункт 'Что нового'\n   Добавлено использование кодировки UTF-8");
                            Console.WriteLine("v1.2     Добавлены координаты");
                            Console.WriteLine("v1.2.1   Координаты копируются в буфер обмена");
                            Console.WriteLine("v1.3   Добавлен вывод сохраненных результатов в файл");
                            Console.WriteLine("v1.4   Добавлен вывод даты и времени в файле с результатами");
                            Console.WriteLine("v1.5   Код оптимизирован");
                            //2.0 WinForm
                            result = null;
                        }
                        else if (a == 2) Console.WriteLine("\nРазработчик: Relkin 016\nКомпания: PC Edge©\nДата релиза: 31.10.2022\nДата обновления: 31.05.2023\nВерсия 1.5"); result = null;
                        break;

                    case 0:
                        DateTime dt = DateTime.Now;
                        SaveFileDialog sfd = new() { Title = "Сохранить в:", FileName = dt.ToString("MM.dd.yyyy HH.mm.ss"), DefaultExt = "txt" };
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            string txt = "Результаты рандома:\n", tmp;
                            foreach (string ya in Ans)
                            {
                                count++;
                                tmp = txt + "\n";
                                txt = tmp + count + ". " + ya;
                            }
                            count = 0;
                            txt = txt + "\n\n" + dt.ToString("MM.dd.yyyy HH:mm:ss");
                            File.WriteAllText(sfd.FileName, txt);
                            Console.WriteLine("Сохранение успешно");
                            result = null;
                        }
                        break;

                    case 9: Environment.Exit(0); break;
                    default: Console.WriteLine("Не верный вариант"); result = null; break;
                }
                if (result != null)
                {
                    Array.Resize(ref Ans, Ans.Length + 1);
                    Ans[n++] = result;
                }
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}