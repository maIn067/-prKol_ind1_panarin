using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace prKol_ind1_panarin_v7
{
    class Employee
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}";
        public override string ToString()
        {
            return $"{FullName}, {Gender}, {Age} лет, {Salary:F2} руб.";
        }
        public static bool TryParse(string line, out Employee employee, out string error)
        {
            employee = null;
            error = null;

            if (string.IsNullOrWhiteSpace(line))
            {
                error = "Пустая строка";
                return false;
            }
            string[] parts = line.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 6)
            {
                error = $"Недостаточно данных";
                return false;
            }
            if (!int.TryParse(parts[4].Trim(), out int age))
            {
                error = $"Некорректный возраст";
                return false;
            }
            if (!decimal.TryParse(parts[5].Trim(), out decimal salary))
            {
                error = $"Некорректная зарплата";
                return false;
            }
            employee = new Employee
            {
                LastName = parts[0].Trim(),
                FirstName = parts[1].Trim(),
                MiddleName = parts[2].Trim(),
                Gender = parts[3].Trim(),
                Age = age,
                Salary = salary
            };
            return true;
        }
    }
    class EmployeeManager
    {
        private List<Employee> _employees = new List<Employee>();
        private List<string> _errors = new List<string>();

        public IReadOnlyList<Employee> Employees => _employees;
        public IReadOnlyList<string> Errors => _errors;
        public int Count => _employees.Count;
        public bool LoadFromFile(string filePath)
        {
            _employees.Clear();
            _errors.Clear();

            if (!File.Exists(filePath))
            {
                _errors.Add($"Файл не найден");
                return false;
            }
            string[] lines;
            try
            {
                lines = File.ReadAllLines(filePath);
            }
            catch (Exception ex)
            {
                _errors.Add($"Ошибка чтения файла: {ex.Message}");
                return false;
            }
            if (lines.Length == 0)
            {
                _errors.Add("Файл пуст");
                return false;
            }
            for (int i = 0; i < lines.Length; i++)
            {
                if (Employee.TryParse(lines[i], out Employee emp, out string error))
                {
                    _employees.Add(emp);
                }
                else
                {
                    _errors.Add($"Строка {i + 1}: {error}");
                }
            }
            return _employees.Count > 0;
        }
        public Queue<Employee> GetLowSalaryQueue(decimal threshold = 10000)
        {
            var queue = new Queue<Employee>();
            foreach (var emp in _employees)
            {
                if (emp.Salary < threshold)
                    queue.Enqueue(emp);
            }
            return queue;
        }
        public Queue<Employee> GetHighSalaryQueue(decimal threshold = 10000)
        {
            var queue = new Queue<Employee>();
            foreach (var emp in _employees)
            {
                if (emp.Salary >= threshold)
                    queue.Enqueue(emp);
            }
            return queue;
        }
        public decimal GetAverageSalary()
        {
            if (_employees.Count == 0) return 0;
            return _employees.Average(e => e.Salary);
        }
        public int GetMinAge()
        {
            if (_employees.Count == 0) return 0;
            return _employees.Min(e => e.Age);
        }
        public int GetMaxAge()
        {
            if (_employees.Count == 0) return 0;
            return _employees.Max(e => e.Age);
        }
        public Dictionary<string, int> GetGenderCounts()
        {
            return _employees.GroupBy(e => e.Gender)
                             .ToDictionary(g => g.Key, g => g.Count());
        }
        public void SaveResults(string outputPath)
        {
            var lowSalaryQueue = GetLowSalaryQueue();
            var highSalaryQueue = GetHighSalaryQueue();
            using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
            {
                writer.WriteLine("Сотрудники с зарплатой меньше 10000:");
                writer.WriteLine($"Количество: {lowSalaryQueue.Count}");

                while (lowSalaryQueue.Count > 0)
                {
                    writer.WriteLine(lowSalaryQueue.Dequeue().ToString());
                }
                writer.WriteLine();
                writer.WriteLine("Остальные сотрудники:");
                writer.WriteLine($"Количество: {highSalaryQueue.Count}");
                while (highSalaryQueue.Count > 0)
                {
                    writer.WriteLine(highSalaryQueue.Dequeue().ToString());
                }
                writer.WriteLine();
                writer.WriteLine($"Средняя зарплата: {GetAverageSalary():F2} рублей");
                writer.WriteLine($"Самый молодой сотрудник: {GetMinAge()} лет");
                writer.WriteLine($"Самый взрослый сотрудник: {GetMaxAge()} лет");
                writer.WriteLine("Распределение по полу:");
                foreach (var g in GetGenderCounts())
                {
                    writer.WriteLine($"{g.Key}: {g.Value} человек");
                }
            }
        }
        public void PrintResults()
        {
            var lowSalaryQueue = GetLowSalaryQueue();
            var highSalaryQueue = GetHighSalaryQueue();
            Console.WriteLine();
            Console.WriteLine($"Сотрудники с зарплатой меньше 10000 рублей: {lowSalaryQueue.Count} человек");
            int index = 1;
            while (lowSalaryQueue.Count > 0)
            {
                Console.WriteLine($"{index++}. {lowSalaryQueue.Dequeue()}");
            }
            Console.WriteLine();
            Console.WriteLine($"Остальные сотрудники: {highSalaryQueue.Count} человек");
            index = 1;
            while (highSalaryQueue.Count > 0)
            {
                Console.WriteLine($"{index++}. {highSalaryQueue.Dequeue()}");
            }
            Console.WriteLine();
            Console.WriteLine($"Средняя зарплата: {GetAverageSalary():F2} рублей");
            Console.WriteLine($"Самый молодой сотрудник: {GetMinAge()} лет");
            Console.WriteLine($"Самый взрослый сотрудник: {GetMaxAge()} лет");
            Console.WriteLine("Распределение по полу:");
            foreach (var g in GetGenderCounts())
            {
                Console.WriteLine($"{g.Key}: {g.Value} человек");
            }
        }
    }
}