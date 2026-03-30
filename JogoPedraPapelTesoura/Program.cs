class Program
{

    public int Jogar(int jogador1, int jogador2, int escolha, Random random)
    {
        int verificaJogador = escolha;

        if (escolha == 3)
        {
            return 3;
        }

        do
        {
            Console.WriteLine("\nEscolha uma opção:");
            Console.WriteLine("1 - Pedra");
            Console.WriteLine("2 - Papel");
            Console.WriteLine("3 - Tesoura");
            Console.WriteLine("4 - Voltar");
            Console.Write("\nDigite: ");
            escolha = (int)char.GetNumericValue(Console.ReadKey(true).KeyChar);
            Console.Clear();
        } while (escolha < 1 || escolha > 4);

        if (escolha == 4)
        {
            return 3;
        }

        jogador1 = escolha;

        if (verificaJogador == 1)
        {
            jogador2 = random.Next(1, 4);
        }
        else
        {
            do
            {
                Console.WriteLine("Jogador 2, escolha uma opção:");
                Console.WriteLine("1 - Pedra");
                Console.WriteLine("2 - Papel");
                Console.WriteLine("3 - Tesoura");
                Console.WriteLine("4 - Voltar");
                Console.Write("\nDigite: ");
                jogador2 = (int)char.GetNumericValue(Console.ReadKey(true).KeyChar);
                Console.Clear();
            } while (jogador2 < 1 || jogador2 > 4);

            if (escolha == 4)
            {
                return 3;
            }

        }

        if(jogador1 == jogador2)
        {
            Console.WriteLine("Empate!");
        }
        else if ((jogador1 == 1 && jogador2 == 3) || (jogador1 == 2 && jogador2 == 1) || (jogador1 == 3 && jogador2 == 2))
        {
            Console.WriteLine("Jogador 1 venceu!");
        }
        else
        {
            Console.WriteLine("Jogador 2 venceu!");
        }

        return 1;
    }
    static void Main(string[] args)
    {
        int jogador1 = 0, jogador2 = 0, escolha = 0;
        bool verifica = true;
        Random random = new Random();

        Console.WriteLine("Bem-vindo ao jogo Pedra, Papel e Tesoura!");

        while (verifica == true)
        {
            do
            {
                Console.WriteLine("\nEscolha uma opção:");
                Console.WriteLine("1 - Jogar com o computador");
                Console.WriteLine("2 - Jogar com outro jogador");
                Console.WriteLine("3 - Sair");
                Console.Write("\nDigite: ");
                escolha = (int)char.GetNumericValue(Console.ReadKey(true).KeyChar);
                Console.Clear();
            } while (escolha < 1 || escolha > 3);

            escolha = new Program().Jogar(jogador1, jogador2, escolha, random);

            if (escolha == 3)
            {
                Console.WriteLine("Obrigado por jogar!");
                verifica = false;
            }

        }

    }

}
