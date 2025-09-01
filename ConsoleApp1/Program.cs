using System;
using System.Diagnostics;

namespace CShp_ForcaBruta
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Teste de Força Bruta com Suporte a Maiúsculas/Minúsculas");
            Console.Write("\nInforme uma senha > ");

            Cracker.password = Console.ReadLine();
            Console.WriteLine("\nAnalisando a senha...");

            // Analisar a senha para determinar o melhor intervalo de caracteres
            Cracker.DefinirIntervaloCaracteres();

            Console.WriteLine($"Intervalo de caracteres: '{Cracker.primeirochar}' a '{Cracker.ultimochar}'");
            Console.WriteLine("Quebrando a senha...");

            Stopwatch timer = Stopwatch.StartNew();

            Cracker.tamanhoSenha = Cracker.password.Length;
            Cracker.tentativas = 0;
            Cracker.concluido = false;
            Cracker.QuebraSenha(string.Empty);

            timer.Stop();
            double tempoGasto = timer.Elapsed.TotalSeconds;

            Console.WriteLine("\n\nResultados:");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Senha: {0}", Cracker.password);
            Console.WriteLine("Tamanho: {0}", Cracker.tamanhoSenha);
            Console.WriteLine("Tentativas: {0}", Cracker.tentativas);

            if (tempoGasto > 0)
            {
                string plural = Math.Abs(tempoGasto - 1) < 0.01 ? "segundo" : "segundos";
                Console.WriteLine("Tempo gasto: {0:F2} {1}", tempoGasto, plural);
                Console.WriteLine("Velocidade: {0:F0} tentativas/segundo",
                                 Cracker.tentativas / tempoGasto);
            }
            else
            {
                Console.WriteLine("Tempo: menos de 0.01 segundos");
            }

            Console.WriteLine(Cracker.concluido ? "✅ Senha encontrada com sucesso!" : "❌ Senha não encontrada");
            Console.ReadKey();
        }
    }
}