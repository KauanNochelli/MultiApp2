namespace MultiApp;

public class Menus
{
    Games game = new Games();
    Area areas = new Area();
    Operations operations = new Operations();

    public void StartMenu()
    {
        Console.Clear();
        while (true)
        {
            Console.Clear();
            Console.WriteLine("======================================================================================");
            Console.WriteLine("[Bem vindo ao MultiApp! Um programa de multiplas funções! Vamos lá! O que quer fazer?]");
            Console.WriteLine("[1] - Calculadora");
            Console.WriteLine("[2] - Calculadora de IMC");
            Console.WriteLine("[3] - Calculadora de Área");
            Console.WriteLine("[4] - JoKenPo");
            Console.WriteLine("[5] - Slot-Machine");
            Console.WriteLine("[6] - RPG Simples");
            Console.WriteLine("[7] - Sair");
            Console.WriteLine("======================================================================================");

            string? option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.Clear();
                    CalculatorMenu();
                    break;

                case "2":
                    Console.Clear();
                    IMC calculoImc = new IMC();
                    calculoImc.ImcCalculator();
                    break;

                case "3":
                    Console.Clear();
                    AreaMenu();
                    break;

                case "4":
                    Console.Clear();
                    game.jokenpo();
                    break;

                case "5":
                    Console.Clear();
                    game.slotMachine();
                    break;

                case "6":
                    Console.Clear();
                    game.rpg();
                    break;

                case "7":
                    Console.WriteLine("Obrigado por usar o MultiApp!");
                    return;

                default:
                    Console.WriteLine("Opção Invalida. Tente Novamente.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    public void CalculatorMenu()
    {
        Console.Clear();
        while (true)
        {
            Console.Clear();
            Console.WriteLine("======================================================================================");
            Console.WriteLine("[Bem vindo a Calculadora. Que tipo de operação quer realizar?]");
            Console.WriteLine("[1] - Soma          ");
            Console.WriteLine("[2] - Subtração     ");
            Console.WriteLine("[3] - Multiplicação ");
            Console.WriteLine("[4] - Divisão       ");
            Console.WriteLine("[5] - Potenciação   ");
            Console.WriteLine("[6] - Sair          ");
            Console.WriteLine("======================================================================================");

            string? option = Console.ReadLine();

            Console.Clear();
            
            switch (option)
            {
                case "1":
                operations.somar();
                break;

                case "2":
                operations.subtrair();
                break;

                case "3":
                operations.multiplicar();
                break;

                case "4":
                operations.dividir();
                break;

                case "5":
                operations.elevar();
                break;

                case "6":
                return;
                
                default:
                Console.WriteLine("Opção invalida! Tente Novamente");
                Thread.Sleep(2000);
                break;
            }

        }
    }

    public void AreaMenu()
    {
        while (true)
        {

        Console.Clear();
        Console.WriteLine("======================================================================================");
        Console.WriteLine("[Bem-vindo à Calculadora de Área! O que você gostaria de calcular?]");
        Console.WriteLine("[1] - Área do Quadrado  ");
        Console.WriteLine("[2] - Área do Retângulo ");
        Console.WriteLine("[3] - Área do Círculo   ");
        Console.WriteLine("[4] - Área do Triângulo ");
        Console.WriteLine("[5] - Área do Trapézio  ");
        Console.WriteLine("[6] - Voltar            ");
        Console.WriteLine("======================================================================================");

        string? option = Console.ReadLine();

        switch (option)
        {
            case "1":
            areas.Quadrado();
            break;

            case "2":
            areas.Retangulo();
            break;

            case "3":
            areas.Circulo();
            break;

            case "4":
            areas.Triangulo();
            break;

            case "5":
            areas.Trapezio();
            break;

            case "6":
            return;

            default:
                Console.WriteLine("Opção invalida! Tente Novamente");
                Thread.Sleep(2000);
                break;
        }
        }
    }
}