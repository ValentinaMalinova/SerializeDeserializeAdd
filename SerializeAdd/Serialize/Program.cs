using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class Student
{
    public string Name { get; set; }
    public int Grade { get; set; }
    public double Average { get; set; }
}

class Program
{
    static void Main()
    {
        string filePath = "students.json";
        List<Student> students = new List<Student>();

        // 1️ Проверяваме дали файлът вече съществува
        if (File.Exists(filePath))
        {
            // Ако съществува, прочитаме съдържанието му
            string jsonFromFile = File.ReadAllText(filePath);

            // Десериализираме (превръщаме JSON текста обратно в списък от ученици)
            students = JsonSerializer.Deserialize<List<Student>>(jsonFromFile);

            Console.WriteLine($"Заредени са {students.Count} ученика от файла.");
        }
        else
        {
            Console.WriteLine("Няма намерен файл. Ще бъде създаден нов.");
        }

        // 2️ Въвеждаме нов ученик от клавиатурата
        Console.Write("Въведи име на новия ученик: ");
        string name = Console.ReadLine();

        Console.Write("Въведи клас: ");
        int grade = int.Parse(Console.ReadLine());

        Console.Write("Въведи среден успех: ");
        double average = double.Parse(Console.ReadLine());

        // 3️ Добавяме новия ученик в списъка
        students.Add(new Student { Name = name, Grade = grade, Average = average });

        // 4️ Сериализираме отново целия списък в JSON
        string newJson = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });

        // 5️ Записваме файла (презаписваме го с обновеното съдържание)
        File.WriteAllText(filePath, newJson);

        Console.WriteLine("Новият ученик беше добавен успешно!");
    }


   
//1. Проверка - Ако students.json вече съществува, програмата го прочита.
//2. Десериализация - Превръща JSON текста от файла обратно в List<Student>.
//3. Добавяне - Потребителят въвежда нов ученик, който се добавя към списъка.
//4. Сериализация - Целият обновен списък се преобразува обратно в JSON текст.
//5. Запис - Файлът се презаписва с новата версия, която съдържа и старите ученици, и новия.
}
