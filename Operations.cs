namespace MultiApp;

public class Operations
{
    public void somar()
    {

        Console.WriteLine("Digite o primeiro número para operar");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite um segundo número para operar");
        double num2 = Convert.ToDouble(Console.ReadLine());

        double resultado = num1 + num2;
        Console.WriteLine("======================================================================================");
        Console.WriteLine($"A soma de {num1} + {num2} = {resultado}");
        Console.ReadKey();
    }

    public void subtrair()
    {
        Console.WriteLine("Digite o primeiro número para operar");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite um segundo número para operar");
        double num2 = Convert.ToDouble(Console.ReadLine());

        double resultado = num1 - num2;
        Console.WriteLine("======================================================================================");
        Console.WriteLine($"A subtração de {num1} - {num2} = {resultado}");
        Console.ReadKey();
    }

    public void multiplicar()
    {
        Console.WriteLine("[Digite o primeiro número para operar]");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("[Digite um segundo número para operar]");
        double num2 = Convert.ToDouble(Console.ReadLine());

        double resultado = num1 * num2;
        Console.WriteLine("======================================================================================");
        Console.WriteLine($"A multiplicação de {num1} x {num2} = {resultado}");
        Console.ReadKey();
    }

    public void dividir()
    {
        Console.WriteLine("[Digite o primeiro número para operar]");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("[Digite um segundo número para operar]");
        double num2 = Convert.ToDouble(Console.ReadLine());

        double resultado = num1 / num2;
        Console.WriteLine("======================================================================================");
        Console.WriteLine($"A divisão de {num1} / {num2} = {resultado}");
        Console.ReadKey();
    }

    public void elevar()
    {
        Console.WriteLine("[Digite o primeiro número para operar]");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("[Digite um segundo número para operar]");
        double num2 = Convert.ToDouble(Console.ReadLine());

        double resultado = Math.Pow(num1,num2);
        Console.WriteLine("======================================================================================");
        Console.WriteLine($"O resultado de {num1} elevado a {num2} = {resultado}");
        Console.ReadKey();
    }
}