namespace JogoDeMatematica;

public class Metodos
{
    private Operaçoes operacao;
    private Random random;

    public int Pontos { get; private set; }
    public int Vidas { get; private set; }

    public double Numero1 { get; private set; }
    public double Numero2 { get; private set; }
    public string Operador { get; private set; }

    public Metodos()
    {
        operacao = new Operaçoes();
        random = new Random();

        Pontos = 0;
        Vidas = 5;

        GerarPergunta();
    }

    public void GerarPergunta()
    {
        Numero1 = random.Next(1, 20);
        Numero2 = random.Next(1, 20);

        string[] operadores = { "+", "-", "*", "/" };

        Operador = operadores[random.Next(operadores.Length)];

       
        if (Operador == "/")
        {
            
            Numero2 = random.Next(1, 10);
            double resultado = random.Next(1, 10);

            Numero1 = Numero2 * resultado;
        }
    }

    public double CalcularRespostaCorreta()
    {
        switch (Operador)
        {
            case "+":
                return operacao.Somar(Numero1, Numero2);

            case "-":
                return operacao.Subtrair(Numero1, Numero2);

            case "*":
                return operacao.Multiplicar(Numero1, Numero2);

            case "/":
                return operacao.Dividir(Numero1, Numero2);

            default:
                throw new Exception("Operação inválida.");
        }
    }

    public bool Responder(double resposta)
    {
        double respostaCorreta = CalcularRespostaCorreta();

        if (resposta == respostaCorreta)
        {
            Pontos++;
            return true;
        }

        Vidas--;
        return false;
    }

    public bool Venceu()
    {
        return Pontos >= 10;
    }

    public bool Perdeu()
    {
        return Vidas <= 0;
    }

    public bool Terminou()
    {
        return Venceu() || Perdeu();
    }
}