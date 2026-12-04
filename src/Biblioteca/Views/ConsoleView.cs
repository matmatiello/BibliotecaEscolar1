namespace Biblioteca.Views;

public interface IView
{
    void Mostrar(string texto);
    string Perguntar(string pergunta);
}

public class ConsoleView : IView
{
    public void Mostrar(string texto) => Console.WriteLine(texto);

    public string Perguntar(string pergunta)
    {
        Console.Write(pergunta + ": ");
        // Fim da entrada (null) encerra o programa para não repetir o menu sem parar.
        var resposta = Console.ReadLine();
        if (resposta is null) Environment.Exit(0);
        return resposta.Trim();
    }
}
