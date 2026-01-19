using System;
using System.IO;
namespace CSAttributes2
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Magazine magazine = new Magazine("", "", DateTime.MinValue, 0);
            byte[] serialized = Array.Empty<byte>();
            string filePath = "magazine.bin";
            bool hasMagazine = false;

            while (true)
            {
                Console.WriteLine(" ||| MENU ||| ");
                Console.WriteLine("1. Input magazine");
                Console.WriteLine("2. Show magazine");
                Console.WriteLine("3. Serialize to bytes");
                Console.WriteLine("4. Save bytes to file");
                Console.WriteLine("5. Load bytes from file and deserialize");
                Console.WriteLine("6. Leave");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        magazine = inputMagazine();
                        hasMagazine = true;
                        serialized = Array.Empty<byte>();
                        break;
                    case 2:
                        if (!hasMagazine)
                        {
                            Console.WriteLine("No magazine exists");
                            break;
                        }
                        Console.WriteLine("\n--- Magazine ---");
                        Console.WriteLine(magazine);
                        break;

                    case 3:
                        if (!hasMagazine)
                        {
                            Console.WriteLine("No magazine exists");
                            break;
                        }
                        serialized = MagazineStorage.serializeMagazine(magazine);
                        Console.WriteLine($"Serialized bytes: {serialized.Length}");
                        break;

                    case 4:
                        if (!hasMagazine)
                        {
                            Console.WriteLine("No magazine exists");
                            break;
                        }
                        if (serialized.Length == 0)
                            serialized = MagazineStorage.serializeMagazine(magazine);

                        MagazineStorage.saveBytesToFile(filePath, serialized);
                        Console.WriteLine($"Saved to: {filePath}");
                        break;

                    case 5:
                        serialized = MagazineStorage.loadFromFile(filePath);
                        Console.WriteLine($"Loaded bytes: {serialized.Length}");

                        magazine = MagazineStorage.deserializeMagazine(serialized);
                        hasMagazine = true;
                        Console.WriteLine("Deserialized successfully");
                        break;

                    case 6:
                        Console.WriteLine("Ty for using!");
                        return;
                }
            }
        }

        static Magazine inputMagazine()
        {
            Console.WriteLine("Title:");
            string title = Console.ReadLine();

            Console.WriteLine("Publisher:");
            string publisher = Console.ReadLine();

            Console.WriteLine("Release date (yyyy-MM-dd):");
            DateTime releaseDate = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Pages:");
            int pages = int.Parse(Console.ReadLine());

            return new Magazine(title, publisher, releaseDate, pages);
        }
    }
}