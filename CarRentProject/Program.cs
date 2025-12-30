using System;
using System.Collections.Generic;

namespace CarRentalSystem
{
    // Represents a single car in the rental system
    public class Car
    {
        // Private fields
        private string make;
        private string model;
        private decimal rentalPrice;
        private bool rented;

        // Constructor to initialize a Car
        public Car(string make, string model, decimal rentalPrice)
        {
            this.make = make;
            this.model = model;
            this.rentalPrice = rentalPrice;
            this.rented = false; // default to not rented
        }

        // Method to rent the car
        public bool Rent()
        {
            if (!rented)
            {
                rented = true;
                return true;
            }
            else
            {
                Console.WriteLine("Sorry, the selected car is not available for rent.");
                return false;
            }
        }

        // Method to return the car
        public bool Return()
        {
            if (rented)
            {
                rented = false;
                return true;
            }
            else
            {
                Console.WriteLine("This car was not rented.");
                return false;
            }
        }

        // Method to print car details
        public void PrintInfo(int id)
        {
            string status = rented ? "Rented" : "Available";
            Console.WriteLine($"{id}. {make} {model} (Rental price: {rentalPrice:C}/day) - {status}");
        }

        // Public getter for rented status
        public bool IsRented()
        {
            return rented;
        }

        // Public getter for car name
        public string GetCarName()
        {
            return $"{make} {model}";
        }

        // Public getter for price
        public decimal GetRentalPrice()
        {
            return rentalPrice;
        }
    }

    // Main program class
    class Program
    {
        static void Main(string[] args)
        {
            // Create a list of Car objects
            List<Car> cars = new List<Car>
            {
                new Car("Toyota", "Corolla", 50m),
                new Car("Honda", "Civic", 60m),
                new Car("Ford", "Mustang", 80m)
            };

            bool running = true;

            Console.WriteLine("Welcome to the car rental system!\n");

            while (running)
            {
                // Display the menu
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Rent a car");
                Console.WriteLine("2. Return a car");
                Console.WriteLine("3. View available cars");
                Console.WriteLine("4. Exit\n");
                Console.Write("Please enter your choice: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": // Rent a car
                        Console.WriteLine("Rent a Car:");
                        for (int i = 0; i < cars.Count; i++)
                        {
                            cars[i].PrintInfo(i + 1);
                        }

                        Console.Write("Please enter the ID of the car you want to rent: ");
                        if (int.TryParse(Console.ReadLine(), out int rentId) && rentId >= 1 && rentId <= cars.Count)
                        {
                            if (cars[rentId - 1].Rent())
                            {
                                Console.WriteLine($"\nRented the {cars[rentId - 1].GetCarName()} for {cars[rentId - 1].GetRentalPrice():C}/day.\n");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid car ID.\n");
                        }
                        break;

                    case "2": // Return a car
                        Console.WriteLine("Return a Car:");
                        for (int i = 0; i < cars.Count; i++)
                        {
                            cars[i].PrintInfo(i + 1);
                        }

                        Console.Write("Please enter the ID of the car you want to return: ");
                        if (int.TryParse(Console.ReadLine(), out int returnId) && returnId >= 1 && returnId <= cars.Count)
                        {
                            if (cars[returnId - 1].Return())
                            {
                                Console.WriteLine($"\nReturned the {cars[returnId - 1].GetCarName()}.\n");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid car ID.\n");
                        }
                        break;

                    case "3": // View available cars
                        Console.WriteLine("Available cars:");
                        for (int i = 0; i < cars.Count; i++)
                        {
                            if (!cars[i].IsRented())
                            {
                                cars[i].PrintInfo(i + 1);
                            }
                        }
                        Console.WriteLine();
                        break;

                    case "4": // Exit
                        Console.WriteLine("Thank you for using the car rental system!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.\n");
                        break;
                }
            }
        }
    }
}