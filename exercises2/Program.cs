using exercises2.Book_Class;
using exercises2.Student_Class;
using System.Xml.Linq;

namespace exercises2
{
    public class Program
    {
        static void Main(string[] args)
        {
            //======================================================= Task 2.1
            //var customer = new BankAccount();
            //Console.Write("Enter Account Name: ");
            //customer.Name = Console.ReadLine();
            //Console.Write("Enter Your Account Number: ");
            //customer.AccountNumber = Console.ReadLine();
            //Console.WriteLine($"Your Balance = {customer.Balance}");

            //Console.Write("Do You Want To Add a Deposit y/n ?");
            //string ans = Console.ReadLine();
            //if (ans == "y")
            //{
            //    Console.Write("Enter The Deposit: ");
            //    double deposit = int.Parse(Console.ReadLine());
            //    customer.Deposit(deposit);
            //    Console.WriteLine($"Your Balance = {customer.Balance}");
            //}
            //else
            //{
            //    Console.WriteLine($"Your Currant Balance = {customer.Balance}");
            //}

            //Console.Write("Do You Want To Do a Withdrawal y/n ?");
            //ans = Console.ReadLine();
            //if (ans == "y")
            //{
            //    Console.Write("Enter The Withdrawal: ");
            //    double withdrawal = int.Parse(Console.ReadLine());
            //    customer.Withdraw(withdrawal);
            //    Console.WriteLine($"Your Balance = {customer.Balance}");
            //}
            //else
            //{
            //    Console.WriteLine($"Your Currant Balance = {customer.Balance}");
            //}

            //======================================================= Task 2.2
            //var student = new Student();
            //Console.Write("Enter Student Name: ");
            //student.Name = Console.ReadLine();

            //Console.Write("Enter Student ID: ");
            //student.Id = int.Parse(Console.ReadLine());

            //Console.Write("Add First Grade For Student: ");
            //double grade = double.Parse(Console.ReadLine());
            //student.AddGrade(grade);

            //Console.Write("Add Second Grade For Student: ");
            //grade = double.Parse(Console.ReadLine());
            //student.AddGrade(grade);

            //Console.Write("Add theird Grade For Student: ");
            //grade = double.Parse(Console.ReadLine());
            //student.AddGrade(grade);

            //Console.WriteLine($"The Average Of Grades = {student.CalculateAverageGrade()}");

            //======================================================= Task 2.3
            LIbrary library1 = new LIbrary();
            library1.AddBook("Yossef", "Osama");
            library1.AddBook("Mohammed", "Yasser");
            library1.AddBook("Ahmed", "Bader");

            Console.Write("Ente The Book Title: ");
            string title = Console.ReadLine();
            library1.CheckOut(title);
            library1.Return(title);

            library1.DisplayInfo();

        }
    }
}
