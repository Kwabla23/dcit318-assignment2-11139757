using System;

namespace InheritanceAndOverriding
{
    class Program
    {
        static void Main(string[] args)
        {
            Animal genericAnimal = new Animal();
            Animal dog = new Dog();
            Animal cat = new Cat();

            genericAnimal.MakeSound(); // Output: Some generic sound
            dog.MakeSound();            // Output: Bark
            cat.MakeSound();            // Output: Meow

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
