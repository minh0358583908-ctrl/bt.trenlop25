using System;
using System.Collections.Generic;
class Book
{
    public string Title;
    public string Author;
    public double Price;
}
class Program
{
    static void Main()
    {
        List<Book> library = new List<Book>();
        int choice;

        do
        {
            Console.WriteLine("\n MENU ");
            Console.WriteLine("1. Them sach");
            Console.WriteLine("2. Hien thi danh sach");
            Console.WriteLine("3. Xoa sach theo ten");
            Console.WriteLine("4. Tinh tong tien");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon: ");
            choice = int.Parse(Console.ReadLine());
            if (choice == 1)
            {
                Book b = new Book();

                Console.Write("Nhap ten sach: ");
                b.Title = Console.ReadLine();
                Console.Write("Nhap tac gia: ");
                b.Author = Console.ReadLine();
                Console.Write("Nhap gia: ");
                b.Price = double.Parse(Console.ReadLine());
                library.Add(b);
                Console.WriteLine("Da them sach!");
            }
            else if (choice == 2)
            {
                Console.WriteLine("\nDanh sach sach:");
                foreach (Book b in library)
                {
                    Console.WriteLine(b.Title + " - " + b.Author + " - " + b.Price);
                }
            }
            else if (choice == 3)
            {
                Console.Write("Nhap ten sach can xoa: ");
                string name = Console.ReadLine();

                bool found = false;

                for (int i = 0; i < library.Count; i++)
                {
                    if (library[i].Title == name)
                    {
                        library.RemoveAt(i);
                        found = true;
                        Console.WriteLine("Da xoa sach!");
                        break;
                    }
                }
                if (!found)
                {
                    Console.WriteLine("Khong tim thay sach!");
                }
            }
            else if (choice == 4)
            {
                double sum = 0;
                foreach (Book b in library)
                {
                    sum += b.Price;
                }
                Console.WriteLine("Tong tien: " + sum);
            }

        } while (choice != 0);
    }
}
