using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempConverter
{
    public delegate double Converter(double input);

    class Program
    {
        static double CelsiusToFahrenheit(double c) => (c * 9 / 5) + 32;
        static double FahrenheitToCelsius(double f) => (f - 32) * 5 / 9;

        static void Main()
        {
            Console.Write("Enter a temperature: ");
            double temp = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Choose conversion:\n1 -> Celsius to Fahrenheit\n2 -> Fahrenheit to Celsius");
            string choice = Console.ReadLine();

            Converter convertDel;

            if (choice == "1")
            {
                convertDel = CelsiusToFahrenheit;
            }
            else
            {
                convertDel = FahrenheitToCelsius;
            }

            double result = convertDel(temp);
            Console.WriteLine($"Result: {result}");
        }
    }
}