using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace prKol_ind1_panarin_v7
{
    class Program
    {
        static void Main(string[] args)
        {
            string filepath = "employers.txt";
            while (true)
            {
                try
                {
                    Console.WriteLine("Введите путь к файлу с сотрудниками: ");
                    filepath = Console.ReadLine()?.Trim();

                    if (string.IsNullOrWhiteSpace(filepath))
                    {
                        Console.WriteLine("Путь к файлу не может быть пустым");
                        continue;
                    }

                    if (!File.Exists(filepath))
                    {
                        Console.WriteLine($"Файл {filepath} не найден");
                        continue;
                    }

                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            var manager = new EmployeeManager();
            if (!manager.LoadFromFile(filepath))
            {
                Console.WriteLine("Не удалось загрузить данные:");
                foreach (var error in manager.Errors)
                {
                    Console.WriteLine($"  {error}");
                }
                return;
            }
            Console.WriteLine($"Сотрудников успешно загружено: {manager.Count}");
            if (manager.Errors.Count > 0)
            {
                Console.WriteLine($"Предупреждений при загрузке: {manager.Errors.Count}");
                foreach (var error in manager.Errors)
                {
                    Console.WriteLine($"  {error}");
                }
            }
            if (manager.Count == 0)
            {
                Console.WriteLine("Нет данных для обработки");
                return;
            }
            manager.PrintResults();
            try
            {
                string respath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "respath.txt");
                manager.SaveResults(respath);
                Console.WriteLine($"\nРезультат сохранен в файл: {respath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось сохранить в файл: {ex.Message}");
            }
        }
    }
}