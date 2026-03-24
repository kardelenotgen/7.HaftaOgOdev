using System;

namespace statikMatematik
{
    class Matematik
    {
        // Toplama işlemi yapan statik metot
        public static double Topla(double sayi1, double sayi2)
        {
            return sayi1 + sayi2;
        }

        // Çıkarma işlemi yapan statik metot
        public static double Cikar(double sayi1, double sayi2)
        {
            return sayi1 - sayi2;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Statik metotlar doğrudan SinifAdi.Metot() şeklinde kullanılır
            double sonucToplama = Matematik.Topla(15.5, 4.5);
            double sonucCikarma = Matematik.Cikar(20, 7.5);

            Console.WriteLine("Toplama Sonucu: " + sonucToplama);
            Console.WriteLine("Çıkarma Sonucu: " + sonucCikarma);

            Console.Read();
        }
    }
}