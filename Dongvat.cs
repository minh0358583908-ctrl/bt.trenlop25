using System;
class DongVat
{
    public string Ten;
    public DongVat(string ten)
    {
        Ten = ten;
    }
    public virtual void Keu()
    {
        Console.WriteLine(Ten + ": Dong vat dang keu");
    }
}
class Dog : DongVat
{
    public Dog(string ten) : base(ten){ }
    public override void Keu()
    {
    Console.WriteLine(Ten + ": gau gau gau!");
    }
}
class Cat : DongVat
{
    public Cat(string ten) : base(ten) { }
    public override void Keu()
    {
    Console.WriteLine(Ten + ": meo meo meo!");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Dog dog = new Dog("Lu");
        Cat cat = new Cat("Mun");
        dog.Keu();  
        cat.Keu();
    }
}