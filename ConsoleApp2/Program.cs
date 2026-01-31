using System;
using System.ComponentModel;
using System.Numerics;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter the first number");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter the second number");
        double b = Convert.ToDouble(Console.ReadLine());


        Console.WriteLine("Lotfan adade amalgare delkhah ra vared namaeid");
        Console.WriteLine("1=Jam");
        Console.WriteLine("2=Tafaazol");
        Console.WriteLine("3=Tafriq");
        Console.WriteLine("4 = Taqsim");
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice)
        {
            case 1:
                Console.WriteLine(Add(a, b)); break;
            case 2:
                Console.WriteLine(Multiply(a, b)); break;
            case 3:
                Console.WriteLine(Substract(a, b)); break;
            case 4:
                Console.WriteLine(Divide(a, b)); break;
            default:
                Console.WriteLine("Vorodi Eshtebahe!");
                break;

        } }
            static double Add(double a, double b)
            { return a + b; }
            static double Substract(double a, double b)
            { return a - b; }
            static double Multiply(double a, double b)
            { return a * b; }
            static double Divide(double a, double b)
            { return a / b; }

        } 
