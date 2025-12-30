using System;

namespace n4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите математическую операцию(+, -, *, /, %): ");
            string op = Console.ReadLine();

            Console.Write("Введите первое число: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите второе число: ");
            int b = Convert.ToInt32(Console.ReadLine());

            switch (op)
            {
                case "+":
                    {
                        Console.WriteLine("Результат сложения: " + sum(a, b));
                        break;
                    }
                case "-":
                    {
                        Console.WriteLine("Результат вычитания: " + sub(a, b));
                        break;
                    }
                case "*":
                    {
                        Console.WriteLine("Результат умножения: " + multi(a, b));
                        break;
                    }
                case "/":
                    {
                        if (b == 0)
                        {
                            Console.WriteLine("Делить на ноль нельзя.");
                        }
                        else
                        {
                            Console.WriteLine("Результат деления: " + div(a, b));
                        }
                        break;
                    }
                case "%":
                    {
                        if (b == 0)
                        {
                            Console.WriteLine("Делить на ноль нельзя.");
                        }
                        else
                        {
                            Console.WriteLine("Результат деления с остатком: " + div_rem(a, b));
                        }
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Введите правильную операцию!");
                        break;
                    }
            }
        }

        static int sum(int a, int b)
        {
            int res = a + b;
            return res;
        }
        static int sub(int a, int b)
        {
            int res = a - b;
            return res;
        }
        static int multi(int a, int b)
        {
            return (b == 0) ? 0 : a + multi(a, b - 1);
        }
        static int div(int a, int b)
        {
            int res = a / b;
            return res;
        }
        static int div_rem(int a, int b)
        {
            int res = a % b;
            return res;
        }
    }
}