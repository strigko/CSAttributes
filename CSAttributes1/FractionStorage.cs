using System;
using System.IO;

namespace CSAttributes
{
    public static class FractionStorage
    {
        public static byte[] serializeFractions(Fraction[] fractions)
        {
            if (fractions == null || fractions.Length == 0)
                return Array.Empty<byte>();

            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);

            bw.Write(fractions.Length);

            for (int i = 0; i < fractions.Length; i++)
            {
                bw.Write(fractions[i].numerator);
                bw.Write(fractions[i].denominator);
            }

            bw.Flush();
            return ms.ToArray();
        }
        public static Fraction[] deserializeFractions(byte[] data)
            {
                if (data == null || data.Length == 0)
                    return Array.Empty<Fraction>();

                using var ms = new MemoryStream(data);
                using var br = new BinaryReader(ms);

                int count = br.ReadInt32();
                if (count < 0) count = 0;

                Fraction[] fractions = new Fraction[count];

                for (int i = 0; i < count; i++)
                {
                    int numerator = br.ReadInt32();
                    int denominator = br.ReadInt32();

                    if (denominator == 0) denominator = 1;
                    fractions[i] = new Fraction(numerator, denominator);
                }

                return fractions;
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
