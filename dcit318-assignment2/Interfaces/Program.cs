using System;

namespace Interfaces
{
    class Program
    {
        static void Main(string[] args)
        {
            IMovable car = new Car();
            IMovable bicycle = new Bicycle();

            car.Move();       // Output: Car is moving
            bicycle.Move();   // Output: Bicycle is moving

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
