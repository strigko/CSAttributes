using System;
using System.IO;
namespace CSAttributes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Fraction[] fractions = Array.Empty<Fraction>();
            byte[] serialized = Array.Empty<byte>();
            string filePath = "fractions.bin";

            while (true) {
                Console.WriteLine("||| MENU |||");
                Console.WriteLine("1. Input fractions");
                Console.WriteLine("2. Serialize to bytes");
                Console.WriteLine("3. Save bytes to file");
                Console.WriteLine("4. Load bytes from file and deserialize");
                Console.WriteLine("5. Show fractions");
                Console.WriteLine("6. Leave");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        fractions = inputFractions();
                        serialized = Array.Empty<byte>();
                        break;
                    case 2:
                        serialized = FractionStorage.serializeFractions(fractions);
                        Console.WriteLine($"Serialized bytes: {serialized.Length}");
                        break;
                    case 3:
                        if(serialized.Length == 0)
                            serialized = FractionStorage.serializeFractions(fractions);

                        FractionStorage.saveBytesToFile(filePath, serialized);
                        Console.WriteLine($"Saved to:{filePath}");
                        break;
                    case 4:
                        serialized = FractionStorage.loadFromFile(filePath);
                        Console.WriteLine($"Loaded bytes:{serialized.Length}");

                        fractions = FractionStorage.deserializeFractions(serialized);
                        Console.WriteLine("Deserialized successfully");
                        break;
                    case 5:
                        showFractions(fractions);
                        break;
                    case 6:
                        Console.WriteLine("Ty for using!");
                        return;
                }
            }
        }

        static Fraction[] inputFractions()
        {
            Console.WriteLine("How many fractions?");
            int n = int.Parse(Console.ReadLine());

            if (n < 0) n = 0;

            Fraction[] fractions = new Fraction[n];

            for(int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nFraction {i+1}. ");
                Console.WriteLine("numerator:");
                int numerator = int.Parse(Console.ReadLine());
                int denominator;
                while (true)
                {
                    Console.WriteLine("denominator: ");
                    denominator = int.Parse(Console.ReadLine());
                    if(denominator != 0) break;
                    Console.WriteLine("Denominator can`t be 0");
                }
                fractions[i] = new Fraction(numerator, denominator);
            }
            return fractions;
        }

        static void showFractions(Fraction[] fractions)
        {
            if (fractions == null || fractions.Length == 0)
            {
                Console.WriteLine("No fractions exists");
                return;
            }

            Console.WriteLine("\nFractions:");
            for (int i = 0; i < fractions.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {fractions[i]}");
            }
        }
    }
}
