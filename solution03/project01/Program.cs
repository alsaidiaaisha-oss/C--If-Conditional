using System.ComponentModel.Design;

namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //task1//
            Console.WriteLine("Pleas Enter Your Number");
            int num1 = Convert.ToInt32(Console.ReadLine());
            if (num1 > 0)

            {
                Console.WriteLine("Postive");

            }
            else if (num1 < 0)
            {
                Console.WriteLine("Negative");
            }
            else 
                    {
                Console.WriteLine("Zero");

            }




            //Task2//
             Console.WriteLine("Pleas Enter Your Number");
            int integer = Convert.ToInt32(Console.ReadLine());
            if (integer %2== 0)

            {
                Console.WriteLine("Even");

            }

            else 
                    {
                Console.WriteLine("Odd");

            }
            //task3//

             Console.WriteLine("Pleas Enter Your score");
            int score = Convert.ToInt32(Console.ReadLine());
             if (score >=90 && score <= 100)

             {
                 Console.WriteLine("Excellent");

             }
             else if (score >= 75)
             {
                 Console.WriteLine("Very Good");
             }
             else if (score >= 60)
             {
                 Console.WriteLine("Good");

             }
             else if (score >= 50)
                   {
               Console.WriteLine("Pass");

            }
             else if(score >= 0)
             {
                 Console.WriteLine("Fail");
             }
             else
             {
                 Console.WriteLine("Invalid score");
             
            // task4
            Console.WriteLine("Please Enter Your Username:");
            string username = Console.ReadLine();

            Console.WriteLine("Please Enter Your Password:");
            string password = Console.ReadLine();

            if (username == "admin" && password == "1234")
            {
                Console.WriteLine("Login Successful");
            }
            else
            {
                Console.WriteLine("Invalid username or password");
            }


            //task5
            int balance = 1000;

             Console.WriteLine(" Enter Your withdrawal amount");
            int amount = Convert.ToInt32(Console.ReadLine());
            if (amount <= 0)

            {
                Console.WriteLine("Invalid amount");

            }
            else if (amount > balance)
            {
                Console.WriteLine("insufficient balance");
            }
            else
            {
                balance -= amount;

                Console.WriteLine("withdrawal successful");
                Console.WriteLine("remaining balance");
            }





            }
        }
}
