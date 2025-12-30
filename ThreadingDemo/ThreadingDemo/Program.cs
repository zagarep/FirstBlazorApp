using System;
using System.Threading;

namespace MultiThreadingAssignment
{
    class Program
    {
        // Lock object for synchronized console output
        private static readonly object consoleLock = new object();

        static void Main(string[] args)
        {
            // Create threads
            Thread numberThread = new Thread(PrintNumbers)
            {
                Name = "Number Thread"
            };

            Thread alphabetThread = new Thread(PrintAlphabets)
            {
                Name = "Alphabet Thread"
            };

            Thread randomThread = new Thread(PrintRandomNumbers)
            {
                Name = "Random Number Thread"
            };

            // Start threads
            numberThread.Start();
            alphabetThread.Start();
            randomThread.Start();

            // Wait for all threads to complete
            numberThread.Join();
            alphabetThread.Join();
            randomThread.Join();

            lock (consoleLock)
            {
                Console.WriteLine("All threads have completed their tasks. Exiting...");
            }
          

        }

        // Task 1: Print numbers 1 to 10
        static void PrintNumbers()
        {
            try
            {
                for (int i = 1; i <= 10; i++)
                {
                    lock (consoleLock)
                    {
                        Console.WriteLine($"{Thread.CurrentThread.Name}: Number {i}");
                    }
                    Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                lock (consoleLock)
                {
                    Console.WriteLine($"{Thread.CurrentThread.Name}: Error - {ex.Message}");
                }
            }
        }

        // Task 2: Print A to Z
        static void PrintAlphabets()
        {
            try
            {
                for (char ch = 'A'; ch <= 'Z'; ch++)
                {
                    lock (consoleLock)
                    {
                        Console.WriteLine($"{Thread.CurrentThread.Name}: {ch}");
                    }
                    Thread.Sleep(500);
                }
            }
            catch (Exception ex)
            {
                lock (consoleLock)
                {
                    Console.WriteLine($"{Thread.CurrentThread.Name}: Error - {ex.Message}");
                }
            }
        }

        // Task 3: Print random numbers for 5 seconds
        static void PrintRandomNumbers()
        {
            try
            {
                Random rand = new Random();
                DateTime endTime = DateTime.Now.AddSeconds(5);

                while (DateTime.Now < endTime)
                {
                    int randomNumber = rand.Next(1, 101);
                    lock (consoleLock)
                    {
                        Console.WriteLine($"{Thread.CurrentThread.Name}: Random Number: {randomNumber}");
                    }
                    Thread.Sleep(200); // Add a short sleep to avoid excessive output
                }
            }
            catch (Exception ex)
            {
                lock (consoleLock)
                {
                    Console.WriteLine($"{Thread.CurrentThread.Name}: Error - {ex.Message}");
                }
            }
         
        }
      
    }
}