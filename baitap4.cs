using System;
using System.Collections.Generic;

class Student
{
    public string Id;
    public string Name;
    public int Score;
    public static int Count = 0;

    public Student(string id, string name, int score)
    {
        this.Id = id;      
        this.Name = name;
        this.Score = score;
        Count++;
    }
    static void Main()
    {
        Dictionary<string, Student> dict = new Dictionary<string, Student>();
        List<Student> list = new List<Student>();

        Student s1 = new Student("SV1", "Minh", 8);
        Student s2 = new Student("SV2", "Hieu", 9);

        if (!dict.ContainsKey(s1.Id))
        {
            dict.Add(s1.Id, s1);
            list.Add(s1);
        }
        if (!dict.ContainsKey(s2.Id))
        {
            dict.Add(s2.Id, s2);
            list.Add(s2);
        }

        foreach (Student s in list)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Score}");
        }

        Console.WriteLine("Tong SV: " + Student.Count);
        Console.ReadLine();
    }

}