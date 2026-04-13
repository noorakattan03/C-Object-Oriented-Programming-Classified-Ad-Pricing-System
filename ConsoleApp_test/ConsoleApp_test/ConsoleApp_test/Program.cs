using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double width;
            double height;
            double sqFeet;
            string userInputWidth;
            string userInputHeight;

            Console.Write("Enter the width wall: ");
            userInputWidth = Console.ReadLine();
            Console.Write("Enter the height wall: ");
            userInputHeight = Console.ReadLine();

            if (double.TryParse(userInputWidth, out width))
            {
                if (double.TryParse(userInputHeight, out height))
                {
                    sqFeet = width * height;
                    Console.WriteLine($"The square feet of the wall is: {sqFeet}");
                }

                Console.ReadKey();
            }


        }
    }
}
