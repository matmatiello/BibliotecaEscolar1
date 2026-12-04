using System.Text.Json;
using Biblioteca.Models;

namespace Biblioteca.Repositories;

public interface IRepositorio<T> where T : Entidade
{
    void Adicionar(T item);
    void Atualizar(T item);
    T? BuscarPorId(int id);
    IReadOnlyList<T> Listar();
}

public class RepositorioMemoria<T> : IRepositorio<T> where T : Entidade
{
    protected List<T> Itens = new();

    public virtual void Adicionar(T item)
    {
        item.Id = Itens.Count == 0 ? 1 : Itens.Max(i => i.Id) + 1;
        Itens.Add(item);
    }

    public virtual void Atualizar(T item)
    {
        var posicao = Itens.FindIndex(i => i.Id == item.Id);
        if (posicao < 0) throw new RegraNegocioException("Registro não encontrado.");
        Itens[posicao] = item;
    }

    public T? BuscarPorId(int id) => Itens.FirstOrDefault(i => i.Id == id);

    public IReadOnlyList<T> Listar() => Itens.ToList();
}

public class RepositorioJson<T> : RepositorioMemoria<T> where T : Entidade
{
    private readonly string _arquivo;

    public RepositorioJson(string arquivo)
    {
        _arquivo = arquivo;
        if (File.Exists(arquivo))
            Itens = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(arquivo)) ?? new();
    }

    public override void Adicionar(T item)
    {
        base.Adicionar(item);
        Salvar();
    }

    public override void Atualizar(T item)
    {
        base.Atualizar(item);
        Salvar();
    }

    private void Salvar()
    {
        var pasta = Path.GetDirectoryName(_arquivo);
        if (!string.IsNullOrEmpty(pasta)) Directory.CreateDirectory(pasta);
        var opcoes = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(_arquivo, JsonSerializer.Serialize(Itens, opcoes));
    }
}
