using Microsoft.EntityFrameworkCore;

namespace cursiOSNOVA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var db = new AppDbContext();

            System.Console.WriteLine("Це програма для роботи зі студентами :)");

            while (true)
            {
                System.Console.WriteLine("\nОберіть дію:");
                System.Console.WriteLine("1 - Додати нового студента");
                System.Console.WriteLine("2 - Оновити дані студента");
                System.Console.WriteLine("3 - Видалити студента");
                System.Console.WriteLine("4 - Вивести всіх студентів");
                System.Console.WriteLine("5 - Вийти");

                System.Console.Write("Вибір: ");
                var choice = System.Console.ReadLine();

                if (choice == "1")
                {
                    System.Console.Write("Введіть ім'я: ");
                    string name = System.Console.ReadLine();

                    System.Console.Write("Вік: ");
                    int age = int.Parse(System.Console.ReadLine());

                    System.Console.Write("Оцінка: ");
                    int grade = int.Parse(System.Console.ReadLine());

                    System.Console.Write("Email: ");
                    string email = System.Console.ReadLine();

                    var student = new Student
                    {
                        FullName = name,
                        Age = age,
                        Grades = grade,
                        Email = email
                    };

                    db.Students.Add(student);
                    db.SaveChanges();
                    System.Console.WriteLine(" Студента додано!");
                }

                else if (choice == "2")
                {
                    System.Console.Write("Введіть ID студента для оновлення: ");
                    int id = int.Parse(System.Console.ReadLine());

                    var st = db.Students.FirstOrDefault(s => s.Id == id);
                    if (st != null)
                    {
                        System.Console.Write("Нове ім'я: ");
                        st.FullName = System.Console.ReadLine();

                        System.Console.Write("Новий вік: ");
                        st.Age = int.Parse(System.Console.ReadLine());

                        System.Console.Write("Нова оцінка: ");
                        st.Grades = int.Parse(System.Console.ReadLine());

                        System.Console.Write("Новий Email: ");
                        st.Email = System.Console.ReadLine();

                        db.SaveChanges();
                        System.Console.WriteLine(" Дані оновлено!");
                    }
                    else
                    {
                        System.Console.WriteLine(" Студента не знайдено!");
                    }
                }

                else if (choice == "3")
                {
                    System.Console.Write("Введіть ID студента для видалення: ");
                    int id = int.Parse(System.Console.ReadLine());

                    var st = db.Students.FirstOrDefault(s => s.Id == id);
                    if (st != null)
                    {
                        db.Students.Remove(st);
                        db.SaveChanges();
                        System.Console.WriteLine(" Студента видалено!");
                    }
                    else
                    {
                        System.Console.WriteLine(" Студента не знайдено!");
                    }
                }

                else if (choice == "4")
                {
                    var students = db.Students.ToList();
                    System.Console.WriteLine("\nСписок студентів:");
                    foreach (var s in students)
                    {
                        System.Console.WriteLine($"Id: {s.Id} | {s.FullName} | Вік: {s.Age} | Оцінка: {s.Grades} | Email: {s.Email}");
                    }
                }

                else if (choice == "5")
                {
                    System.Console.WriteLine(" Вихід з програми...");
                    break;
                }

                else
                {
                    System.Console.WriteLine("Невірний вибір. Спробуй ще раз!");
                }
            }
        }
    }
}

