using System;
using AnimalsApp.Models;

namespace AnimalsApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal[] animals = new Animal[]
            {
                new Dog(),
                new Cat()
            };

            foreach (Animal animal in animals)
            {
                Console.WriteLine(animal.Speak());
            }
        }
    }
}
