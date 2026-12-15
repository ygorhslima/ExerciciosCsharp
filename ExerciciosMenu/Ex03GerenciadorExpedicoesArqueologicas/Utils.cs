using System;
using System.Linq;

namespace Ex03GerenciadorExpedicoesArqueologicas;

public static class Utils
{
    public static void Linha(string tipoLinha, int quantidade)
    {
        Console.WriteLine(string.Concat(Enumerable.Repeat(tipoLinha, quantidade)));
    }
    public static void MensagemErro(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(mensagem);
        Console.ResetColor();
    }
    public static void MensagemAlerta(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(mensagem);
        Console.ResetColor();
    }
    public static void MensagemSucesso(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(mensagem);
        Console.ResetColor();
    }
}
