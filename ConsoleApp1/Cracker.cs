using System;
using System.Text;

public class Cracker
{
    public static char primeirochar = ' ';
    public static char ultimochar = '~';
    public static int tamanhoSenha = 8;
    public static long tentativas = 0;
    public static bool concluido = false;
    public static string password = "abc";

    // Método para determinar automaticamente o intervalo de caracteres
    public static void DefinirIntervaloCaracteres()
    {
        bool temMaiusculas = false;
        bool temMinusculas = false;
        bool temNumeros = false;

        foreach (char c in password)
        {
            if (char.IsUpper(c)) temMaiusculas = true;
            if (char.IsLower(c)) temMinusculas = true;
            if (char.IsDigit(c)) temNumeros = true;
        }

        // Definir intervalo baseado nos caracteres presentes na senha
        if (temMaiusculas && temMinusculas && temNumeros)
        {
            primeirochar = '0';
            ultimochar = 'z';
        }
        else if (temMaiusculas && temMinusculas)
        {
            primeirochar = 'A';
            ultimochar = 'z';
        }
        else if (temMaiusculas && temNumeros)
        {
            primeirochar = '0';
            ultimochar = 'Z';
        }
        else if (temMinusculas && temNumeros)
        {
            primeirochar = '0';
            ultimochar = 'z';
        }
        else if (temMaiusculas)
        {
            primeirochar = 'A';
            ultimochar = 'Z';
        }
        else if (temMinusculas)
        {
            primeirochar = 'a';
            ultimochar = 'z';
        }
        else if (temNumeros)
        {
            primeirochar = '0';
            ultimochar = '9';
        }
        else
        {
            // Padrão: todos os caracteres visíveis ASCII
            primeirochar = ' ';
            ultimochar = '~';
        }
    }

    public static void QuebraSenha(string chaves)
    {
        if (concluido) return;

        if (chaves == password)
        {
            concluido = true;
            return;
        }

        if (chaves.Length == tamanhoSenha)
        {
            return;
        }

        for (char c = primeirochar; c <= ultimochar; c++)
        {
            if (concluido) return;

            tentativas++;
            QuebraSenha(chaves + c);
        }
    }
}
