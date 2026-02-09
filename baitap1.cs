using System;

class BankAccount
{
    public string Name;
    public string AccountNumber;
    public double Balance;
    public static string BankName;

    public BankAccount(string name, string acc, double money)
    {
        Name = name;
        AccountNumber = acc;
        Balance = money;
    }

    public void Deposit(double money)
    {
        Balance += money;
    }

    public void GetInfo()
    {
        Console.WriteLine(Name + " | " + AccountNumber + " | " + Balance + " | " + BankName);
    }

    public static void ChangeBankName(string newName)
    {
        BankName = newName;
    }

    static void Main()
    {
        BankName = "Vietcombank";

        BankAccount user1 = new BankAccount("Bui Duc Minh", "01", 10000);
        BankAccount user2 = new BankAccount("Dinh Manh Hung", "02", 20000);

        BankAccount.ChangeBankName("Techcombank");

        user1.GetInfo();
        user2.GetInfo();
    }
}
