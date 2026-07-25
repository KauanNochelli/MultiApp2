namespace MultiApp;

public class IMC
{
    public void ImcCalculator()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("======================================================================================");
            Console.WriteLine("[Bem-vindo à Calculadora de IMC! Aqui vamos ver se você está no peso ideal.]");
            Console.WriteLine("======================================================================================");

            Console.WriteLine("Digite seu peso: ");
            double peso = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("======================================================================================");
            Console.WriteLine("Agora a sua altura: ");
            double altura = Convert.ToDouble(Console.ReadLine());

            if (peso <= 0 || altura <= 0)
            {
                Console.WriteLine("Valor inválido. Tente novamente.");
                Console.ReadKey();
                continue;
            }
        
            double imc = peso / (altura * altura);

            if (imc <= 18.5)
            {
                Console.WriteLine($"Seu IMC é {imc:F2}. você está abaixo do peso ideal.");
            }
            else if (imc <= 24.9)
            {
                Console.WriteLine($"Seu IMC é {imc:F2}. você está no peso ideal.");
            }
            else if (imc <= 29.9)
            {
                Console.WriteLine($"Seu IMC é {imc:F2}. você está com sobrepeso.");
            }
            else if (imc <= 34.9)
            {
                Console.WriteLine($"Seu IMC é {imc:F2}. você está com obesidade grau 1.");
            }
            else if (imc <= 39.9)
            {
                Console.WriteLine($"Seu IMC é {imc:F2}. você está com obesidade grau 2.");
            }
            else
            {
                Console.WriteLine($"Seu IMC é {imc:F2}. você está com obesidade grau 3.");
            }
            Console.WriteLine("======================================================================================");
            Console.WriteLine("[O que Deseja Fazer?]");
            Console.WriteLine("[1] - Calcular Novamente");
            Console.WriteLine("[2] - Sair");

            string? option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    continue;

                case "2":
                    return;

                default:
                    Console.WriteLine("Opção Invalida. Voltando...");
                    return;
            }
        }
    }
}

