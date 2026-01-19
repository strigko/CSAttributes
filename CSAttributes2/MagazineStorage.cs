using System;
using System.Collections.Generic;
using System.Text;

namespace CSAttributes2
{
    public static class MagazineStorage
    {
        public static byte[] serializeMagazine(Magazine magazine)
        {
            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);

            bw.Write(magazine.title ?? "");
            bw.Write(magazine.publisher ?? "");
            bw.Write(magazine.releaseDate.Ticks);
            bw.Write(magazine.pages);

            bw.Flush();
            return ms.ToArray();
        }

        public static Magazine deserializeMagazine(byte[] data)
        {
            if (data == null || data.Length == 0)
                return new Magazine("", "", DateTime.MinValue, 0);

            using var ms = new MemoryStream(data);
            using var br = new BinaryReader(ms);

            string title = br.ReadString();
            string publisher = br.ReadString();
            long ticks = br.ReadInt64();
            int pages = br.ReadInt32();

            return new Magazine(title, publisher, new DateTime(ticks), pages);
        }

        public static void saveBytesToFile(string filePath, byte[] data)
        {
            File.WriteAllBytes(filePath, data ?? Array.Empty<byte>());
        }

        public static byte[] loadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("No such file exists");
                return Array.Empty<byte>();
            }

            return File.ReadAllBytes(filePath);
        }
    }
}
