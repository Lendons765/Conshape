using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace conShape
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;
            double value;   // ONE numeric variable
            string color;

            do
            {
                Console.WriteLine("\n===== SHAPE MENU =====");
                Console.WriteLine("1. Shape");
                Console.WriteLine("2. Square");
                Console.WriteLine("3. Circle");
                Console.WriteLine("4. Rectangle");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice: ");
                choice = int.Parse(Console.ReadLine());

                if (choice == 5)
                {
                    Console.WriteLine("Program exited.");
                    break;
                }

                Console.Write("Enter color: ");
                color = Console.ReadLine();

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        Shape sh = new Shape("Shape", color, 0);
                        Console.WriteLine(sh);
                        break;

                    case 2:
                        Console.Write("Enter side length: ");
                        value = double.Parse(Console.ReadLine());

                        Square sq = new Square("Square", color, 4, value);
                        Console.WriteLine(sq);
                        break;

                    case 3:
                        Console.Write("Enter radius: ");
                        value = double.Parse(Console.ReadLine());

                        Circle c = new Circle("Circle", color, 0, value);
                        Console.WriteLine(c);
                        break;

                    case 4:
                        Console.Write("Enter length: ");
                        value = double.Parse(Console.ReadLine());
                        double length = value;

                        Console.Write("Enter width: ");
                        value = double.Parse(Console.ReadLine());
                        double width = value;

                        Rectangle r = new Rectangle("Rectangle", color, 4, length, width);
                        Console.WriteLine(r);
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }

            } while (true);
        }
    }
}
