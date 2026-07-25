namespace MultiApp;

public class Games
{
    public void jokenpo()
    {
        while (true)
        {
        Console.Clear();
        Console.WriteLine("[Vamos Jogar JoKenPo!!]");
        Console.WriteLine("[Escolha]");
        Console.WriteLine("[1] - Pedra   ");
        Console.WriteLine("[2] - Papel   ");
        Console.WriteLine("[3] - Tesoura ");
        Console.WriteLine("[4] - Sair    ");

        int player = Convert.ToInt32(Console.ReadLine());

            switch (player)
            {
                case 4:
                return;

                case 1:
                break;

                case 2:
                break;

                case 3:
                break;

                default:
                Console.WriteLine("Opção Invalida! Pressione para sair.");
                Console.ReadKey();
                return;;

            }

        Random random = new Random();
        int bot = random.Next(1,4);

        Console.Clear();
        Console.Write("Jo.. ");
        Thread.Sleep(1000);
        Console.Write("Ken.. ");
        Thread.Sleep(1000);
        Console.Write("Po!!\n");
        Thread.Sleep(800);
        
        if (player == bot)
            {
                Console.WriteLine("Empate!");
                Console.ReadKey();
            }

            else if(player == 1 && bot == 2)
                {
                    
                    Console.WriteLine("Perdeu! A máquina escolheu PAPEL. Papel embrulha pedra!");
                    Console.ReadKey();
                }
            else if(player == 2 && bot == 1)
                {
                    
                    Console.WriteLine("Você Ganhou! A máquina escolheu PEDRA. Papel embrulha pedra!");
                    Console.ReadKey();
                }
            else if(player == 1 && bot == 3)
                {
                    
                    Console.WriteLine("Você Ganhou! A máquina escolheu TESOURA. Pedra quebra tesoura!");
                    Console.ReadKey();
                }
            else if(player == 2 && bot == 3)
                {
                    
                    Console.WriteLine("Você Perdeu! A máquina escolheu TESOURA. Tesoura corta Papel!");
                    Console.ReadKey();
                }
            else if(player == 3 && bot == 1)
                {
                    
                    Console.WriteLine("Você Perdeu! A máquina escolheu PEDRA. Pedra quebra tesoura!");
                    Console.ReadKey();
                }
            else if(player == 3 && bot == 2)
                {
                    
                    Console.WriteLine("Você Ganhou! A máquina escolheu PAPEL. Tesoura corta Papel!");
                    Console.ReadKey();
                }
        
        }
    }

    public void slotMachine()
    {
        
    }

    public void rpg()
    {
        
    }
}
