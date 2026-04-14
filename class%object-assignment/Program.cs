// 1.  Student Class Create a Student class with:

// -   Properties: Id, Name, Age
// -   Method: DisplayInfo() Create 3 student objects and display their
//     details.
// namespace StudentApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Student student1 = new Student() { Id = 1, Name = "Salim", Age = 19 };
//             Student student2 = new Student() { Id = 2, Name = "Tiamiyu", Age = 25 };
//             Student student3 = new Student() { Id = 3, Name = "Ademola", Age = 20 };

//             student1.DisplayInfo();
//             student2.DisplayInfo();
//             student3.DisplayInfo();
//         }
//     }

//     public class Student
//     {
//         public int Id { get; set; }
//         public string Name { get; set; }
//         public int Age { get; set; }

//         public void DisplayInfo()
//         {
//             Console.WriteLine($"Id: {Id}, Name: {Name}, Age: {Age}");
//         }
//     }
// }


// 2.  Car Class Create a Car class:

// -   Properties: Brand, Model, Year
// -   Method: StartCar() Instantiate 2 cars and call the method.
 
// namespace CarApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Car car1 = new Car() { Brand = "Toyota", Model = "Camry", Year = 2020 };
//             Car car2 = new Car() { Brand = "Honda", Model = "Civic", Year = 2019 };
//             Car car3 = new Car() { Brand = "BMW", Model = "X5", Year = 2021 };

//             car1.StartCar();
//             car2.StartCar();
//             car3.StartCar();
//         }
//     }

//     public class Car
//     {
//         public string Brand { get; set; }
//         public string Model { get; set; }
//         public int Year { get; set; }

//         public void StartCar()
//         {
//             Console.WriteLine($"The {Brand} {Model} is starting.");
//         }
//     }
// }

// 3.  Rectangle Class Create a Rectangle class:

// -   Properties: Length, Width
// -   Method: CalculateArea() Print area for 2 rectangles.

// namespace RectangleApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Rectangle rect1 = new Rectangle() { Length = 5, Width = 3 };
//             Rectangle rect2 = new Rectangle() { Length = 10, Width = 4 };

//             Console.WriteLine($"Area of Rectangle 1: {rect1.CalculateArea()}");
//             Console.WriteLine($"Area of Rectangle 2: {rect2.CalculateArea()}");
//         }
//     }

//     public class Rectangle
//     {
//         public double Length { get; set; }
//         public double Width { get; set; }

//         public double CalculateArea()
//         {
//             return Length * Width;
//         }
//     }
// }

// 4. Bank Account (Basic) Create a BankAccount class:

// -   Properties: AccountNumber, Balance
// -   Methods: Deposit(), Withdraw() Perform multiple transactions.

// namespace BankApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             BankAccount account1 = new BankAccount() { AccountNumber = "8166941746", Balance = 100000 };
//             BankAccount account2 = new BankAccount() { AccountNumber = "8125068135", Balance = 500500 };

//             account1.Deposit(2000);
//             account1.Withdraw(1500);
//             Console.WriteLine($"Account {account1.AccountNumber} Balance: {account1.Balance}");

//             account2.Deposit(300);
//             account2.Withdraw(100);
//             Console.WriteLine($"Account {account2.AccountNumber} Balance: {account2.Balance}");
//         }
//     }

//     public class BankAccount
//     {
//         public string AccountNumber { get; set; }
//         public double Balance { get; set; }

//         public void Deposit(double amount)
//         {
//             Balance += amount;
//             Console.WriteLine($"Deposited {amount} to account {AccountNumber}. New balance: {Balance}");
//         }

//         public void Withdraw(double amount)
//         {
//             if (amount <= Balance)
//             {
//                 Balance -= amount;
//                 Console.WriteLine($"Withdrew {amount} from account {AccountNumber}. New balance: {Balance}");
//             }
//             else
//             {
//                 Console.WriteLine($"Insufficient funds in account {AccountNumber}. Withdrawal failed.");
//             }
//         }
//     }
// }



// 5.  Book Class Create a Book class:

// -   Properties: Title, Author, Price
// -   Method: DisplayBook() Create a mini list of books.

// INTERMEDIATE LEVEL

// namespace BookApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Book book1 = new Book() { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 10.99 };
//             Book book2 = new Book() { Title = "To Kill a Mockingbird", Author = "Harper Lee", Price = 8.99 };
//             Book book3 = new Book() { Title = "1984", Author = "George Orwell", Price = 9.99 };

//             book1.DisplayBook();
//             book2.DisplayBook();
//             book3.DisplayBook();
//         }
//     }

//     public class Book
//     {
//         public string Title { get; set; }
//         public string Author { get; set; }
//         public double Price { get; set; }

//         public void DisplayBook()
//         {
//             Console.WriteLine($"Title: {Title}, Author: {Author}, Price: ${Price}");
//         }
//     }
// }


// 6.  Employee Salary System Create an Employee class:

// -   Properties: Name, Salary
// -   Method: CalculateAnnualSalary() Display yearly salary.

// namespace EmployeeApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Employee employee1 = new Employee() { Name = "Alice", Salary = 3000 };
//             Employee employee2 = new Employee() { Name = "Bob", Salary = 4500 };

//             Console.WriteLine($"Annual Salary of {employee1.Name}: ${employee1.CalculateAnnualSalary()}");
//             Console.WriteLine($"Annual Salary of {employee2.Name}: ${employee2.CalculateAnnualSalary()}");
//         }
//     }

//     public class Employee
//     {
//         public string Name { get; set; }
//         public double Salary { get; set; }

//         public double CalculateAnnualSalary()
//         {
//             return Salary * 12;
//         }
//     }
// }

// 7.  Circle Class Create a Circle class:

// -   Property: Radius
// -   Methods: CalculateArea(), CalculateCircumference() Use different
//     radius values.

// namespace CircleApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Circle circle1 = new Circle() { Radius = 5 };
//             Circle circle2 = new Circle() { Radius = 10 };

//             Console.WriteLine($"Circle 1 - Area: {circle1.CalculateArea()}, Circumference: {circle1.CalculateCircumference()}");
//             Console.WriteLine($"Circle 2 - Area: {circle2.CalculateArea()}, Circumference: {circle2.CalculateCircumference()}");
//         }
//     }

//     public class Circle
//     {
//         public double Radius { get; set; }

//         public double CalculateArea()
//         {
//             return Math.PI * Math.Pow(Radius, 2);
//         }

//         public double CalculateCircumference()
//         {
//             return 2 * Math.PI * Radius;
//         }
//     }
// }

// 8.  Library System (Mini) Create a LibraryBook class:

// -   Properties: Title, IsAvailable
// -   Methods: BorrowBook(), ReturnBook() Simulate borrowing logic.

// namespace LibraryApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             LibraryBook book1 = new LibraryBook() { Title = "The Great Gatsby", IsAvailable = true };
//             LibraryBook book2 = new LibraryBook() { Title = "To Kill a Mockingbird", IsAvailable = true };

//             book1.BorrowBook();
//             book1.BorrowBook(); // Attempt to borrow again

//             book2.BorrowBook();
//             book2.ReturnBook();
//             book2.BorrowBook(); // Borrow again after returning
//         }
//     }

//     public class LibraryBook
//     {
//         public string Title { get; set; }
//         public bool IsAvailable { get; set; }

//         public void BorrowBook()
//         {
//             if (IsAvailable)
//             {
//                 IsAvailable = false;
//                 Console.WriteLine($"You have borrowed '{Title}'.");
//             }
//             else
//             {
//                 Console.WriteLine($"Sorry, '{Title}' is currently unavailable.");
//             }
//         }

//         public void ReturnBook()
//         {
//             IsAvailable = true;
//             Console.WriteLine($"You have returned '{Title}'.");
//         }
//     }
// }

// 9.  Product Inventory Create a Product class:

// -   Properties: Name, Quantity, Price
// -   Method: UpdateStock() Increase and decrease stock.

// namespace InventoryApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Product product1 = new Product() { Name = "Laptop", Quantity = 10, Price = 999.99 };
//             Product product2 = new Product() { Name = "Smartphone", Quantity = 20, Price = 499.99 };

//             product1.UpdateStock(5); // Increase stock
//             product1.UpdateStock(-3); // Decrease stock

//             product2.UpdateStock(10); // Increase stock
//             product2.UpdateStock(-15); // Decrease stock
//         }
//     }

//     public class Product
//     {
//         public string Name { get; set; }
//         public int Quantity { get; set; }
//         public double Price { get; set; }

//         public void UpdateStock(int amount)
//         {
//             Quantity += amount;
//             Console.WriteLine($"Updated stock for {Name}. New quantity: {Quantity}");
//         }
//     }
// }

// 10. Simple Calculator Class Create a Calculator class:

// -   Methods: Add, Subtract, Multiply, Divide Perform calculations using
//     object instance.

// ADVANCED LEVEL

// namespace CalculatorApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Calculator calculator = new Calculator();

//             double num1 = 10;
//             double num2 = 5;

//             Console.WriteLine($"Addition: {num1} + {num2} = {calculator.Add(num1, num2)}");
//             Console.WriteLine($"Subtraction: {num1} - {num2} = {calculator.Subtract(num1, num2)}");
//             Console.WriteLine($"Multiplication: {num1} * {num2} = {calculator.Multiply(num1, num2)}");
//             Console.WriteLine($"Division: {num1} / {num2} = {calculator.Divide(num1, num2)}");
//         }
//     }

//     public class Calculator
//     {
//         public double Add(double a, double b)
//         {
//             return a + b;
//         }

//         public double Subtract(double a, double b)
//         {
//             return a - b;
//         }

//         public double Multiply(double a, double b)
//         {
//             return a * b;
//         }

//         public double Divide(double a, double b)
//         {
//             if (b != 0)
//             {
//                 return a / b;
//             }
//             else
//             {
//                 Console.WriteLine("Error: Division by zero is not allowed.");
//                 return 0; // Return 0 or throw an exception as needed
//             }
//         }
//     }
// }


// 11. Student Grade System Create a Student class:

// -   Properties: Name, Scores (List)
// -   Methods: CalculateAverage(), GetGrade() Assign grades (A–F).

// namespace StudentGradeApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Student student1 = new Student() { Name = "Alice", Scores = new List<double> { 85, 90, 78 } };
//             Student student2 = new Student() { Name = "Bob", Scores = new List<double> { 70, 65, 80 } };

//             Console.WriteLine($"{student1.Name} - Average Score: {student1.CalculateAverage()}, Grade: {student1.GetGrade()}");
//             Console.WriteLine($"{student2.Name} - Average Score: {student2.CalculateAverage()}, Grade: {student2.GetGrade()}");
//         }
//     }

//     public class Student
//     {
//         public string Name { get; set; }
//         public List<double> Scores { get; set; }

//         public double CalculateAverage()
//         {
//             return Scores.Average();
//         }

//         public string GetGrade()
//         {
//             double average = CalculateAverage();
//             if (average >= 90) return "A";
//             else if (average >= 80) return "B";
//             else if (average >= 70) return "C";
//             else if (average >= 60) return "D";
//             else return "F";
//         }
//     }
// }

// 12. Bank System with Multiple Accounts Create a BankAccount class:

// -   Add: Transfer(BankAccount target, amount) Simulate transfer between
//     2 accounts.

// namespace BankTransferApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             BankAccount account1 = new BankAccount() { AccountNumber = "8166941746", Balance = 100000 };
//             BankAccount account2 = new BankAccount() { AccountNumber = "8125068135", Balance = 500500 };

//             account1.Transfer(account2, 2000);
//             Console.WriteLine($"Account {account1.AccountNumber} Balance: {account1.Balance}");
//             Console.WriteLine($"Account {account2.AccountNumber} Balance: {account2.Balance}");
//         }
//     }

//     public class BankAccount
//     {
//         public string AccountNumber { get; set; }
//         public double Balance { get; set; }

//         public void Transfer(BankAccount target, double amount)
//         {
//             if (amount <= Balance)
//             {
//                 Balance -= amount;
//                 target.Balance += amount;
//                 Console.WriteLine($"Transferred {amount} from account {AccountNumber} to account {target.AccountNumber}.");
//             }
//             else
//             {
//                 Console.WriteLine($"Insufficient funds in account {AccountNumber}. Transfer failed.");
//             }
//         }
//     }
// }

// 13. E-Commerce Cart Create:

// -   Product class
// -   Cart class (List of Products) Methods:
// -   AddProduct()
// -   RemoveProduct()
// -   GetTotalPrice()

// namespace ECommerceApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Product product1 = new Product() { Name = "Laptop", Price = 999.99 };
//             Product product2 = new Product() { Name = "Smartphone", Price = 499.99 };

//             Cart cart = new Cart();
//             cart.AddProduct(product1);
//             cart.AddProduct(product2);

//             Console.WriteLine($"Total Price: ${cart.GetTotalPrice()}");

//             cart.RemoveProduct(product1);
//             Console.WriteLine($"Total Price after removing laptop: ${cart.GetTotalPrice()}");
//         }
//     }

//     public class Product
//     {
//         public string Name { get; set; }
//         public double Price { get; set; }
//     }

//     public class Cart
//     {
//         private List<Product> products = new List<Product>();

//         public void AddProduct(Product product)
//         {
//             products.Add(product);
//             Console.WriteLine($"Added {product.Name} to cart.");
//         }

//         public void RemoveProduct(Product product)
//         {
//             if (products.Remove(product))
//             {
//                 Console.WriteLine($"Removed {product.Name} from cart.");
//             }
//             else
//             {
//                 Console.WriteLine($"{product.Name} not found in cart.");
//             }
//         }

//         public double GetTotalPrice()
//         {
//             return products.Sum(p => p.Price);
//         }
//     }
// }

// 14. Course Registration System Create:

// -   Course class
// -   Student class (List of Courses) Method:
// -   RegisterCourse()

// namespace CourseRegistrationApp
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             Course course1 = new Course() { Name = "Mathematics" };
//             Course course2 = new Course() { Name = "Physics" };

//             Student student = new Student() { Name = "Alice" };
//             student.RegisterCourse(course1);
//             student.RegisterCourse(course2);

//             Console.WriteLine($"{student.Name} is registered for the following courses:");
//             foreach (var course in student.Courses)
//             {
//                 Console.WriteLine(course.Name);
//             }
//         }
//     }

//     public class Course
//     {
//         public string Name { get; set; }
//     }

//     public class Student
//     {
//         public string Name { get; set; }
//         public List<Course> Courses { get; set; } = new List<Course>();

//         public void RegisterCourse(Course course)
//         {
//             Courses.Add(course);
//             Console.WriteLine($"Registered for course: {course.Name}");
//         }
//     }
// }

// 15. Vehicle Management System (OOP Focus) Create a base class Vehicle:

// -   Properties: Brand, Speed
// -   Method: Move() Create derived classes:
// -   Car
// -   Bike Override Move() method.

namespace VehicleManagementApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Car car = new Car() { Brand = "Toyota", Speed = 120 };
            Bike bike = new Bike() { Brand = "Tvs", Speed = 80 };

            car.Move();
            bike.Move();
        }
    }

    public class Vehicle
    {
        public string Brand { get; set; }
        public int Speed { get; set; }

        public virtual void Move()
        {
            Console.WriteLine($"The {Brand} is moving at {Speed} km/h.");
        }
    }

    public class Car : Vehicle
    {
        public override void Move()
        {
            Console.WriteLine($"The car {Brand} is driving at {Speed} km/h.");
        }
    }

    public class Bike : Vehicle
    {
        public override void Move()
        {
            Console.WriteLine($"The bike {Brand} is riding at {Speed} km/h.");
        }
    }
}