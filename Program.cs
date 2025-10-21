using System;

class Program
{
    static void Main(string[] args)
    {
        Apresentar();
        VerificarCilindros();
    }

    public static void VerificarCilindros()
    {
        Console.WriteLine("Digite o diâmetro do primeiro cilindro:");
        double diametro1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite a altura do primeiro cilindro:");
        double altura1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite o diâmetro do segundo cilindro:");
        double diametro2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite a altura do segundo cilindro:");
        double altura2 = Convert.ToDouble(Console.ReadLine());

        double volume1 = CalcularVolume(diametro1, altura1);
        double volume2 = CalcularVolume(diametro2, altura2);

        Console.WriteLine($"O primeiro cilindro tem volume de {volume1:F6}");
        Console.WriteLine($"O segundo cilindro tem volume de {volume2:F6}");

        if (volume1 <= volume2)
        {
            Console.WriteLine("É possível transferir o primeiro para o segundo? true");
        }
        else
        {
            Console.WriteLine("É possível transferir o primeiro para o segundo? false");
        }
    }

    public static double CalcularVolume(double diametro, double altura)
    {
        double pi = 3.1416; 
        double raio = diametro / 2;
        double volume = pi * raio * raio * altura;
        return volume;
    }

    public static void Apresentar()
    {
        Console.WriteLine("-----------------------------");
        Console.WriteLine("PROGRAMA DE VOLUME CILINDROS");
        Console.WriteLine("-----------------------------");
    }
}
