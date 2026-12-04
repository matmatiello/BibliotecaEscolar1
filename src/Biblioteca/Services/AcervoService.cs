using Biblioteca.Models;
using Biblioteca.Repositories;

namespace Biblioteca.Services;

public class AcervoService
{
    private readonly IRepositorio<Livro> _livros;
    private readonly IRepositorio<Autor> _autores;
    private readonly IRepositorio<LivroAutor> _vinculos;

    public AcervoService(IRepositorio<Livro> livros, IRepositorio<Autor> autores,
        IRepositorio<LivroAutor> vinculos)
    {
        _livros = livros;
        _autores = autores;
        _vinculos = vinculos;
    }

    public Autor CadastrarAutor(string nome)
    {
        Validacao.Obrigatorio(nome, "nome");
        var autor = new Autor { Nome = nome.Trim() };
        _autores.Adicionar(autor);
        return autor;
    }

    public Livro CadastrarLivro(string titulo, string isbn, int quantidade, IEnumerable<int> autorIds)
    {
        Validacao.Obrigatorio(titulo, "título");
        Validacao.Obrigatorio(isbn, "ISBN");
        if (quantidade < 1)
            throw new RegraNegocioException("A quantidade deve ser maior que zero.");
        if (_livros.Listar().Any(l => l.Isbn == isbn.Trim()))
            throw new RegraNegocioException("Já existe um livro com este ISBN.");

        var ids = autorIds.Distinct().ToList();
        if (ids.Count == 0)
            throw new RegraNegocioException("O livro precisa de pelo menos um autor.");
        if (ids.Any(id => _autores.BuscarPorId(id) is null))
            throw new RegraNegocioException("Autor não encontrado.");

        var livro = new Livro { Titulo = titulo.Trim(), Isbn = isbn.Trim(), Quantidade = quantidade };
        _livros.Adicionar(livro);
        foreach (var autorId in ids)
            _vinculos.Adicionar(new LivroAutor { LivroId = livro.Id, AutorId = autorId });
        return livro;
    }

    public IReadOnlyList<Autor> ListarAutores() => _autores.Listar();

    public IReadOnlyList<Livro> ListarLivros() => _livros.Listar();

    public IReadOnlyList<Autor> AutoresDoLivro(int livroId) =>
        _vinculos.Listar().Where(v => v.LivroId == livroId)
            .Select(v => _autores.BuscarPorId(v.AutorId)!).ToList();

    public IReadOnlyList<Livro> LivrosDoAutor(int autorId) =>
        _vinculos.Listar().Where(v => v.AutorId == autorId)
            .Select(v => _livros.BuscarPorId(v.LivroId)!).ToList();
}
