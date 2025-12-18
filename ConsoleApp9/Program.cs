using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        Console.WriteLine("--- Расчет заработной платы ---");

      
        var employees = new List<Employee>
        {
            new Manager("Иван Петров", 100000, 5000),
            new Developer("Анна Сидорова", 90000, 10500),
            new Manager("Олег Васильев", 120000, 10000)
        };

        
        foreach (var emp in employees)
        {
            Console.WriteLine($"Зарплата для {emp.GetType().Name} {emp.Name}: {emp.CalculateMonthlySalary()}");
        }
    }
}