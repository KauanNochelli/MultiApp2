using System.Net.Sockets;

namespace MultiApp;

public class Area
{
    public void Quadrado()
    {
        Console.Clear();
        Console.WriteLine("[Qual o tamanho do lado do quadrado?]");
        double lado = Convert.ToDouble(Console.ReadLine());

        double area = lado * lado; // A = l * l

        Console.WriteLine("======================================================================================");
        Console.WriteLine($"Área do quadrado: {area:F2}");
        Console.ReadKey();
    }

    public void Retangulo()
    {
        Console.Clear();
        Console.WriteLine("[Qual o tamanho da base do retângulo?]");
        double Base = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("[Qual a altura do retângulo?]");
        double altura = Convert.ToDouble(Console.ReadLine());

        double area = Base * altura; // A = b * h

        Console.WriteLine("======================================================================================");
        Console.WriteLine($"Área do retângulo: {area:F2}");
        Console.ReadKey();
    }

    public void Circulo()
    {
        Console.Clear();
        Console.WriteLine("[Qual o raio do círculo?]");
        double raio = Convert.ToDouble(Console.ReadLine());
        double pi = 3.14159;

        double area = pi * Math.Pow(raio,2);  // A = π * r²

        Console.WriteLine("======================================================================================");
        Console.WriteLine($"Área do Círculo: {area:F2}");
        Console.ReadKey();
    }

    public void Triangulo()
    {
        Console.Clear();
        Console.WriteLine("[Qual o tamanho da base do triângulo?]");
        double Base = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("[Qual a altura do triângulo?]");
        double altura = Convert.ToDouble(Console.ReadLine());

        double area = (Base * altura) / 2; // A = (b * h) / 2

        Console.WriteLine("======================================================================================");
        Console.WriteLine($"Área do triângulo: {area:F2}");
        Console.ReadKey();
    }

    public void Trapezio()
    {
        Console.Clear();
        Console.WriteLine("[Qual o tamanho da base MENOR do trapézio?]");
        double baseMenor = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("[Qual o tamanho da base MAIOR do trapézio?]");
        double baseMaior = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("[Qual a altura do trapézio?]");
        double altura = Convert.ToDouble(Console.ReadLine());

        double area = ((baseMaior + baseMenor) * altura) / 2; // ((B + b) * h) / 2

        Console.WriteLine("======================================================================================");
        Console.WriteLine($"Área do trapézio: {area:F2}");
        Console.ReadKey();
    }
}