//using System;
//using System.ComponentModel;

#region Task 1 
//namespace Consoleapp4
//{
//    internal class Student

//    {
//        private string _name;
//        private int _age;

//        public string Name
//        {
//            get { return _name; }
//            set { _name = value; }

//        }

//        public int Age
//        {
//            get { return _age; }
//            set { _age = value; }
//        }
//    }
//    public class Program
//    {
//        static void Main(string[] args)
//        {
//            Student s = new Student();

//            //Settings properties 
//            s.Name = "Sabir";
//            s.Age = 20;

//            //Printing

//            Console.WriteLine("Name: " + s.Name);
//            Console.WriteLine("Age: " + s.Age);
//        }

//    }

//}

#endregion

#region Task 2 
//using System;
//using System.Runtime.CompilerServices;


//class BankAccount
//{
//    private int _balance = 0;

//    public void Deposit(int amount)
//    {

//        if (amount > 0)
//        {
//            _balance += amount;
//            Console.WriteLine($"{amount} AZN deposited.");

//        }
//        else
//        {
//            Console.WriteLine("Error: Deposit cannot be negative or zero");

//        }

//    }

//    public int Getbalance()
//    {
//        return _balance;
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        BankAccount acc = new BankAccount();

//        acc.Deposit(100);
//        acc.Deposit(-50);

//        Console.WriteLine("Balance: " + acc.Getbalance());
//    }
//}
#endregion

#region Task 3 

//using System;

//class Mathtools
//{
//    public int Add(int a, int b)

//    {
//        return a + b;
//    }
//    public int Subtract(int a, int b)
//    {
//        return a - b;
//    }

//    public int multiply(int a, int b)
//    {
//        return a * b;
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        Mathtools mt = new Mathtools();

//        Console.WriteLine("Add: " + mt.Add(5, 3));
//        Console.WriteLine("Subtract: " + mt.Subtract(5, 3));
//        Console.WriteLine("Multiply: " + mt.multiply(5, 3));

//    }
//}

#endregion

#region Task 4 

//using System;

//class Book
//{

//    public string Title { get; set; }
//    public string Author { get; set; }
//    public int pages { get; set; }
//}
//class Program
//{
//    static void Main(string[] args)

//    {
//        Book b = new Book();

//        b.Title = "The Alchemist";
//        b.Author = "Paulo Coelho";
//        b.pages = 208;

//        Console.WriteLine("Title: " + b.Title);
//            Console.WriteLine("Author: " + b.Author);
//            Console.WriteLine("Pages: " + b.pages);
//        }
//    }

#endregion

#region Task 5 

//using System;

//class user
//{
//    private string _password;

//    public string Password

//    {

//        get { return _password; }
//        set
//        {
//            if (value.Length < 6)
//            {
//                Console.WriteLine("Password too short!");

//            }
//            else
//            {
//                _password = value;
//            }
//        }
//    }
//}
//class Program
//{
//    static void Main(string[] args)

//    {
//        user u = new user();
//        u.Password = "123";
//        u.Password = "abc12345";
//        Console.WriteLine("Password: " + u.Password);
//    }
//}
#endregion

#region Task 6 

//using System;

//class Product
//{

//    private int _stock;

//    public int Stock

//    {
//        get { return _stock; }
//        private set { _stock = value; }
//    }
//    public void Addstock(int amount)
//    {
//        if (amount > 0)
//        {
//            Stock += amount;
//            Console.WriteLine($"{amount} items added to stock.");

//        }
//        else
//        {
//            Console.WriteLine("Cannot add negative stock");

//        }
//    }
//    public void Sell(int amount)
//    {
//        if (amount <= Stock)
//        {
//            Stock -= amount;
//            Console.WriteLine($"{amount} items sold ");
//        }
//        else
//        {
//            Console.WriteLine("Not enough stock");
//        }
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Product p = new Product();
//        p.Addstock(50);
//        p.Sell(20);
//        p.Sell(40);

//        Console.WriteLine("Current stock: " + p.Stock);
//    }
//}
#endregion Task 6

#region Task 7
//using System;
//    class Program
//{
//    static void Increase(ref int number)

//    {
//        number++;
//    }

//    static void Main(string[] args)
//    {
//        int value = 5;
//        Console.WriteLine("Before: " + value);
//        Increase(ref value);
//        Console.WriteLine("After:" + value);
//    }
//}
#endregion

#region Task 8
//using System;

//class Program
//{
//    static bool TryDivide(int a, int b, out int result)
//    {
//        if (b == 0)
//        {
//            result = 0;
//            return false;

//        }
//        result = a / b;
//        return true;
//    }

//    static void Main(string[] args)
//    {
//        int x = 10;
//        int y = 2;

//        if (TryDivide(x, y, out int divisionResult))
//        {
//            Console.WriteLine($"{x} / {y} = {divisionResult}");

//        }
//        else
//        {
//            Console.WriteLine("Cannot divide by zero!");

//        }

//        y = 0;
//        if (TryDivide(x, y, out divisionResult))
//        {
//            Console.WriteLine($"{x} / {y} = {divisionResult}");

//        }
//        else
//            Console.WriteLine("cannot divide by zero!");
//    }
//}
#endregion 