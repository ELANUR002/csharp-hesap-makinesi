using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("HESAP MAKINESI");

        Console.Write("1. sayi: ");
        double sayi1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("2. sayi: ");
        double sayi2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Islem (+, -, *, /): ");
        string islem = Console.ReadLine() ?? "";

        double sonuc = 0;

        switch (islem)
        {
            case "+":
                sonuc = sayi1 + sayi2;
                break;

            case "-":
                sonuc = sayi1 - sayi2;
                break;

            case "*":
                sonuc = sayi1 * sayi2;
                break;

            case "/":
                sonuc = sayi1 / sayi2;
                break;

            default:
                Console.WriteLine("Hatali islem!");
                return;
        }

        Console.WriteLine("Sonuc: " + sonuc);
    }
}
