using JogoDeMatematica;

namespace JogoDeMatematica;

internal class Program
{
    static void Main(string[] args)
    {
        Jogo jogo = new Jogo();

        Console.WriteLine("=================================");
        Console.WriteLine("       JOGO DE MATEMÁTICA");
        Console.WriteLine("=================================");
        Console.WriteLine("Você tem 5 vidas.");
        Console.WriteLine("Faça 10 pontos para vencer!");
        Console.WriteLine();

        while (!jogo.Terminou())
        {
            Console.WriteLine("---------------------------------");

            Console.WriteLine(
                $"{jogo.Numero1} {jogo.Operador} {jogo.Numero2} = ?"
            );

            Console.Write("Resposta: ");

            string entrada = Console.ReadLine();

            double resposta;

           
            if (!double.TryParse(entrada, out resposta))
            {
                Console.WriteLine("Digite apenas números!");
                Console.WriteLine();
                continue;
            }

            bool acertou = jogo.Responder(resposta);

            if (acertou)
            {
                Console.WriteLine("ACERTOU! +1 ponto!");
            }
            else
            {
                Console.WriteLine("ERROU! -1 vida!");
            }

            Console.WriteLine($"Pontos: {jogo.Pontos}/10");
            Console.WriteLine($"Vidas: {jogo.Vidas}/5");

            
            if (!jogo.Terminou())
            {
                jogo.GerarPergunta();
            }

            Console.WriteLine();
        }

        Console.WriteLine("=================================");

        if (jogo.Venceu())
        {
            Console.WriteLine("VOCÊ VENCEU!");
            Console.WriteLine("Você conseguiu 10 pontos!");
        }
        else
        {
            Console.WriteLine("VOCÊ PERDEU!");
            Console.WriteLine("Suas 5 vidas acabaram.");
        }

        Console.WriteLine("=================================");

        Console.WriteLine("Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}