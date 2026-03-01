// namespace Infrastructure;

// public class Account
// {
//     private double balance;

//     public Account(double initialBalance)
//     {
//         balance = initialBalance;
//     }

//     public void Deposit(double amount)
//     {
//         balance += amount;
//     }

//     public void PrintBalance()
//     {
//         Console.WriteLine(balance);
//     }
// }

// public class Program
// {
//     public static void Main()
//     {
//         Account myAccount = new Account(100.0);
//         myAccount.Deposit(20.0);
//         myAccount.PrintBalance();
//     }
// }





// ---------------------------------------------------------------------------------



// public class Account
// {
//     private string name;
//     private double balance;

//     public Account(string accountName, double initialBalance)
//     {
//         name = accountName;
//         balance = initialBalance;
//     }

//     public void Deposit(double amount)
//     {
//         balance += amount;
//     }

//     public void Withdraw(double amount)
//     {
//         balance -= amount;
//     }

//     public override string ToString()
//     {
//         return $"{name} balance: {balance}";
//     }
// }

// public class Program
// {
//     public static void Main()
//     {
//         Account heikkiAccount = new Account("Heikki's account", 1000.0);
//         Account personalAccount = new Account("Personal account", 0);

//         heikkiAccount.Withdraw(100.0);
//         personalAccount.Deposit(100.0);

//         Console.WriteLine(heikkiAccount);
//         Console.WriteLine(personalAccount);
//     }
// }


// ---------------------------------------------------------------------------


// public class Dog
// {
//     private string name;
//     private string breed;
//     private int age;

//     public Dog(string dogName, string dogBreed, int dogAge)
//     {
//         name = dogName;
//         breed = dogBreed;
//         age = dogAge;
//     }

//     public void PrintDog()
//     {
//         Console.WriteLine($"Name: {name}, Breed: {breed}, Age: {age}");
//     }
// }







// ---------------------------------------------------------------------------



// public class Product
// {
//     private string name;
//     private double price;
//     private int quantity;

//     public Product(string productName, double productPrice, int productQuantity)
//     {
//         name = productName;
//         price = productPrice;
//         quantity = productQuantity;
//     }

//     public void PrintProduct()
//     {
//         Console.WriteLine($"{name}: price {price}: {quantity} pcs");
//     }
// }






// ----------------------------------------------------------------------





// public class Counter
// {
//     private int value;

//     public Counter(int initialValue)
//     {
//         value = initialValue;
//     }

//     public void Decrement()
//     {
//         if (value > 0)
//             value--;
//     }

//     public void Reset()
//     {
//         value = 0;
//     }

//     public void PrintValue()
//     {
//         Console.WriteLine(value);
//     }
// }