using System;
using System.Collections;
using System.IO;

class Employee
{
    public string Surname;
    public string Name;
    public string Patronymic;
    public string Gender;
    public int Age;
    public double Salary;

    public Employee(string surname,
                    string name,
                    string patronymic,
                    string gender,
                    int age,
                    double salary)
    {
        Surname = surname;
        Name = name;
        Patronymic = patronymic;
        Gender = gender;
        Age = age;
        Salary = salary;
    }

    public void Show()
    {
        Console.WriteLine(
            $"{Surname} {Name} {Patronymic}, " +
            $"Стать: {Gender}, Вік: {Age}, Зарплата: {Salary}");
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string fileName = "employees.txt";

        if (!File.Exists(fileName))
        {
            Console.WriteLine("Файл employees.txt не знайдено!");
            return;
        }

        ArrayList lowSalary = new ArrayList();
        ArrayList highSalary = new ArrayList();

        using (StreamReader reader = new StreamReader(fileName))
        {
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] parts = line.Split(';');

                Employee emp = new Employee(
                    parts[0],
                    parts[1],
                    parts[2],
                    parts[3],
                    Convert.ToInt32(parts[4]),
                    Convert.ToDouble(parts[5])
                );

                // Розподіл
                if (emp.Salary < 10000)
                    lowSalary.Add(emp);
                else
                    highSalary.Add(emp);
            }
        }

        Console.WriteLine("Зарплата менше 10000:\n");

        foreach (Employee emp in lowSalary)
        {
            emp.Show();
        }

        Console.WriteLine("\nІнші співробітники:\n");

        foreach (Employee emp in highSalary)
        {
            emp.Show();
        }
    }
}