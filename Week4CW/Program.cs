using System;
using static System.Console;
namespace Week4CW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int first = 5;
            int second = 3;
            //if statement with nested if
            if (first == second)
            {
                WriteLine("These numbers are equal");
            }
            else
            {
                if (first > second)
                {
                    WriteLine("The first number is greater than the second");
                }
                else
                {
                    WriteLine("the second number is greater than the first");
                }
            }
            //sequence if
            char ch = 'i';
            if (ch == 'A' || ch == 'a')
            {
                WriteLine("Vowel");
            }
            else if (ch == 'E' || ch == 'e')
            {
                WriteLine("Vowel");
            }
            else if (ch == 'I' || ch == 'i')
            {
                WriteLine("Vowel");
            }
            else if (ch == 'O' || ch == 'o')
            {
                WriteLine("Vowel");
            }
            else if (ch == 'U' || ch == 'u')
            {
                WriteLine("Vowel");
            }
            else
            {
                WriteLine("Consonant");
            }
            //switch statement
            int option, a, b, total;
            WriteLine("PLease enter your first number");
            a = Convert.ToInt32(Console.ReadLine());
            WriteLine("Please enter your second number");
            b = Convert.ToInt32(ReadLine());
            WriteLine("1 - add numbers, 2 - substract, 3 - multiply, 4 - divide");
            option = Convert.ToInt32(ReadLine());
            switch (option)
            {
                case 1:
                    total = (a + b);
                    WriteLine("The numbers added are {0}", total);
                    break;
                case 2:
                    total = (a - b);
                    WriteLine("The nubers subtracted are {0}", total);
                    break;
                case 3:
                    total = (a * b);
                    WriteLine("The numbers multiplied are {0}", total);
                    break;
                case 4:
                    total = (a / b);
                    WriteLine("The numbers divided are {0}", total);
                    break;
                default:
                    WriteLine("You picked a wrong number");
                    break;
            }
            ReadKey();
        }
    }
}