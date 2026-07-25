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
        while (true)
        {
            
        Random random = new Random();

        int slot1 = 0,slot2 = 0, slot3 = 0;

        Console.Clear();
        Console.WriteLine("[Bem vindo ao Slot-Machine]\n[Pressione para começar!]");

        Console.ReadKey();

        for (int i = 0; i < 5; i++)
        {

         slot1 = random.Next(1,6);
        Thread.Sleep(200);
        Console.Clear();
        Console.Write(slot1 + " ");

        }

        for (int i = 0; i < 5; i++)
        {

            slot2 = random.Next(1,6);
            Thread.Sleep(300);
            Console.Clear();
            Console.Write(slot1 + " ");
            Console.Write(slot2 + " ");

        }

        for (int i = 0; i < 5; i++)
        {

            slot3 = random.Next(1,6);
            Thread.Sleep(300);
            Console.Clear();
            Console.Write(slot1 + " ");
            Console.Write(slot2 + " ");
            Console.Write(slot3);

        }

        Thread.Sleep(900);


        if (slot1 == slot2 && slot2 == slot3 || slot1 == slot2 - 1 && slot3 == slot2 +  1 || slot1 == slot2 + 1 && slot3 == slot2 - 1)
        {
            Console.WriteLine("\nJACKPOT!");
        }

        else
        {
            Console.WriteLine("\nVocê Perdeu!");
        }
        Thread.Sleep(1300);
        
        Console.WriteLine("[Tentar de novo?]");
        Console.WriteLine("[1] - Jogar Novamente");
        Console.WriteLine("[2] - Sair");
        int option = Convert.ToInt32(Console.ReadLine());

            switch (option)
            {
                case 1:
                break;

                case 2:
                return;

                default:
                Console.WriteLine("[Opção Invalida! Pressione para sair]");
                Console.ReadKey();
                return;
            }
        }
}

    public void rpg()
    {
        while (true)
        {
            Random random = new Random();
            int monsterlife = 10;
            int playerlife = 10;
            int attack = random.Next(1, 5);


            Console.WriteLine("[Bem vindo a um rpg de turno simples. Pressione para começar!]");
            Console.ReadKey();

            do
            {
                attack = random.Next(1, 5);
                Console.Clear();
                Console.WriteLine("Monster Life: " + monsterlife);
                Console.WriteLine("Player Life: " + playerlife);
                Console.WriteLine(" ");

                Thread.Sleep(3000);
                Console.WriteLine("Doing a attack...");
                Thread.Sleep(3000);
                monsterlife -= attack;
                Console.WriteLine("Monster Life: " + monsterlife);
                Console.WriteLine(" ");
        
                if (monsterlife > 0)
                {
                    attack = random.Next(1, 5);
                    Thread.Sleep(3000);
                    Console.WriteLine("Monster is attacking...");
                    Thread.Sleep(3000);
                    playerlife -= attack;
                    Console.WriteLine("Player Life: " + playerlife);
                    Thread.Sleep(3000);
                    Console.WriteLine(" ");
                }
                else if (monsterlife <= 0)
                {
                    Console.WriteLine("Monster is dead!");
            
                }
                else if (playerlife <= 0)
                {
                    Console.WriteLine("Player is dead!");
            
                }

    
            } while (monsterlife > 0 && playerlife > 0);

            Console.ReadKey();
            Console.WriteLine("[Jogar Novamente?]");
            Console.WriteLine("[1] - Sim");
            Console.WriteLine("[2] - Sair");

            int opcao = Convert.ToInt32(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                break;

                case 2:
                return;

                default:
                Console.WriteLine("Opção Invalida. Pressione para sair.");
                Console.ReadKey();
                return;
            }
        }
    }
}
