using System;

namespace Csharp_Assignment2_Group15   // <-- change 15 to your group number if needed
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("=== C# Assignment 2 - Methods Demo ===");
			Console.WriteLine();

			// 1. Concatenate first and last name
			Console.Write("Enter your first name: ");
			string firstName = Console.ReadLine();

			Console.Write("Enter your last name: ");
			string lastName = Console.ReadLine();

			PrintFullName(firstName, lastName);

			Console.WriteLine(); // blank line

			// 2. Convert from Celsius to Fahrenheit
			Console.WriteLine("--- Celsius to Fahrenheit ---");
			Console.Write("Enter temperature in Celsius: ");
			double celsiusValue = double.Parse(Console.ReadLine());

			double fahrenheitResult = ConvertCtoF(celsiusValue);
			Console.WriteLine(celsiusValue + " °C = " + fahrenheitResult + " °F");

			// Optional if-else example
			if (celsiusValue <= 0)
			{
				Console.WriteLine("It is at or below the freezing point in Celsius.");
			}
			else
			{
				Console.WriteLine("It is above the freezing point in Celsius.");
			}

			Console.WriteLine();

			// 3. Convert from Fahrenheit to Celsius
			Console.WriteLine("--- Fahrenheit to Celsius ---");
			Console.Write("Enter temperature in Fahrenheit: ");
			double fahrenheitValue = double.Parse(Console.ReadLine());

			double celsiusResult = ConvertFtoC(fahrenheitValue);
			Console.WriteLine(fahrenheitValue + " °F = " + celsiusResult + " °C");

			Console.WriteLine();

			// 4. Extra method: Area of a rectangle
			Console.WriteLine("--- Area of a Rectangle ---");
			Console.Write("Enter the width: ");
			double width = double.Parse(Console.ReadLine());

			Console.Write("Enter the height: ");
			double height = double.Parse(Console.ReadLine());

			double area = CalculateRectangleArea(width, height);
			Console.WriteLine("The area of the rectangle is: " + area);

			if (area > 100)
			{
				Console.WriteLine("This is a large rectangle.");
			}
			else
			{
				Console.WriteLine("This is a small or medium rectangle.");
			}

			Console.WriteLine();
			Console.WriteLine("Program finished. Press any key to exit...");
			Console.ReadKey();
		}

		// 1) Concatenating first and last name (no return, just printing)
		static void PrintFullName(string firstName, string lastName)
		{
			string fullName = firstName + " " + lastName;   // string concatenation
			Console.WriteLine("Your full name is: " + fullName);
		}

		// 2) Converting from C to F (returns double)
		static double ConvertCtoF(double celsius)
		{
			double fahrenheit = (celsius * 9.0 / 5.0) + 32.0;
			return fahrenheit;
		}

		// 3) Converting from F to C (returns double)
		static double ConvertFtoC(double fahrenheit)
		{
			double celsius = (fahrenheit - 32.0) * 5.0 / 9.0;
			return celsius;
		}

		// 4) Any useful method: area of rectangle (returns double)
		static double CalculateRectangleArea(double width, double height)
		{
			double area = width * height;
			return area;
		}
	}
}
