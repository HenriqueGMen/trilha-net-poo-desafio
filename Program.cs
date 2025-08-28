using System;
using DesafioPOO.Models;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("### Testando Smartphones ###\n");

        Smartphone nokia = new Nokia("12335", "Nokia 1100", "000123", 12);
        nokia.Ligar();
        nokia.ReceberLigacao();
        nokia.InstalarAplicativo("Whatsapp");

        Smartphone iphone = new Iphone("118888888", "iPhone 14", "987654321", 128);
        iphone.Ligar();
        iphone.ReceberLigacao();
        iphone.InstalarAplicativo("Instagram");


        Console.WriteLine("\n### Fim dos testes ###");
    }
}
