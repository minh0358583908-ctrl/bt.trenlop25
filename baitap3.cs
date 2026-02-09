using System;
using System.Collections.Generic;
class bai2
{
    static void Main()
    {
        Dictionary<string,string> dict = new Dictionary<string,string>();
        Console.WriteLine("Nhap tu English: ");
        string word = Console.ReadLine();
        if (dict.ContainsKey(word))
        {
            Console.WriteLine("Nghia: " + dict[word]);
        }
        else 
        {
            Console.Write("Tu moi,nhap nghia: ");
            string meaning = Console.ReadLine();
            dict.Add(word, meaning);
            Console.WriteLine("Da luu");
        }

    }
}