using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public override string ToString() => $"ID: {Id}, Ten: {Name}, Tuoi: {Age}";
}

class Program
{
    static void Main()
    {
        // Tao danh sach hoc sinh
        List<Student> students = new()
        {
            new Student { Id = 1, Name = "An", Age = 16 },
            new Student { Id = 2, Name = "Binh", Age = 18 },
            new Student { Id = 3, Name = "Cuong", Age = 14 },
            new Student { Id = 4, Name = "Dung", Age = 19 },
            new Student { Id = 5, Name = "Anh", Age = 17 }
        };

        int choice;
        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. In toan bo danh sach hoc sinh");
            Console.WriteLine("2. Hoc sinh co tuoi tu 15 den 18");
            Console.WriteLine("3. Hoc sinh co ten bat dau bang 'A'");
            Console.WriteLine("4. Tinh tong tuoi hoc sinh");
            Console.WriteLine("5. Hoc sinh co tuoi lon nhat");
            Console.WriteLine("6. Sap xep theo tuoi tang dan");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon: ");

            choice = int.Parse(Console.ReadLine());
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Danh sach hoc sinh:");
                    students.ForEach(s => Console.WriteLine(s));
                    break;

                case 2:
                    Console.WriteLine("Hoc sinh tuoi tu 15 den 18:");
                    students.Where(s => s.Age >= 15 && s.Age <= 18)
                            .ToList()
                            .ForEach(s => Console.WriteLine(s));
                    break;

                case 3:
                    Console.WriteLine("Hoc sinh co ten bat dau bang 'A':");
                    students.Where(s => s.Name.StartsWith("A"))
                            .ToList()
                            .ForEach(s => Console.WriteLine(s));
                    break;

                case 4:
                    int sumAge = students.Sum(s => s.Age);
                    Console.WriteLine($"Tong tuoi: {sumAge}");
                    break;

                case 5:
                    var maxAgeStudent = students.OrderByDescending(s => s.Age).First();
                    Console.WriteLine("Hoc sinh lon tuoi nhat: " + maxAgeStudent);
                    break;

                case 6:
                    Console.WriteLine("Danh sach sap xep theo tuoi tang dan:");
                    students.OrderBy(s => s.Age)
                            .ToList()
                            .ForEach(s => Console.WriteLine(s));
                    break;

                case 0:
                    Console.WriteLine("Thoat chuong trinh...");
                    break;

                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }
        } while (choice != 0);
    }
}