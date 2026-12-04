using Biblioteca.Models;
using Biblioteca.Services;
using Biblioteca.Views;

namespace Biblioteca.Controllers;

internal static class Entrada
{
    public static int Numero(string texto) =>
        int.TryParse(texto, out var numero)
            ? numero
            : throw new RegraNegocioException("Digite um número válido.");
}

public class AcervoController
{
    private readonly AcervoService _acervo;
    private readonly IView _view;

    public AcervoController(AcervoService acervo, IView view)
    {
        _acervo = acervo;
        _view = view;
    }

    public void CadastrarAutor()
    {
        var autor = _acervo.CadastrarAutor(_view.Perguntar("Nome do autor"));
        _view.Mostrar($"Autor cadastrado com o código {autor.Id}.");
    }

    public void CadastrarLivro()
    {
        ListarAutores();
        var titulo = _view.Perguntar("Título");
        var isbn = _view.Perguntar("ISBN");
        var quantidade = Entrada.Numero(_view.Perguntar("Quantidade de exemplares"));
        var autores = _view.Perguntar("Códigos dos autores, separados por vírgula")
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(Entrada.Numero)
            .ToList();

        var livro = _acervo.CadastrarLivro(titulo, isbn, quantidade, autores);
        _view.Mostrar($"Livro cadastrado com o código {livro.Id}.");
    }

    public void ListarAutores()
    {
        foreach (var a in _acervo.ListarAutores())
            _view.Mostrar($"{a.Id} - {a.Nome}");
    }

    public void ListarLivros()
    {
        foreach (var l in _acervo.ListarLivros())
        {
            var autores = string.Join(", ", _acervo.AutoresDoLivro(l.Id).Select(a => a.Nome));
            _view.Mostrar($"{l.Id} - {l.Titulo} | {autores} | ISBN {l.Isbn} | {l.Quantidade} exemplar(es)");
        }
    }

    public void LivrosPorAutor()
    {
        ListarAutores();
        var id = Entrada.Numero(_view.Perguntar("Código do autor"));
        foreach (var l in _acervo.LivrosDoAutor(id))
            _view.Mostrar($"{l.Id} - {l.Titulo}");
    }
}

public class AlunoController
{
    private readonly AlunoService _alunos;
    private readonly IView _view;

    public AlunoController(AlunoService alunos, IView view)
    {
        _alunos = alunos;
        _view = view;
    }

    public void Cadastrar()
    {
        var aluno = _alunos.Cadastrar(
            _view.Perguntar("Nome"),
            _view.Perguntar("Matrícula"),
            _view.Perguntar("Turma"));
        _view.Mostrar($"Aluno cadastrado com o código {aluno.Id}.");
    }

    public void Listar()
    {
        foreach (var a in _alunos.Listar())
            _view.Mostrar($"{a.Id} - {a.Nome} | matrícula {a.Matricula} | turma {a.Turma}");
    }
}

public class EmprestimoController
{
    private readonly EmprestimoService _emprestimos;
    private readonly IView _view;

    public EmprestimoController(EmprestimoService emprestimos, IView view)
    {
        _emprestimos = emprestimos;
        _view = view;
    }

    public void Emprestar()
    {
        var livro = Entrada.Numero(_view.Perguntar("Código do livro"));
        var aluno = Entrada.Numero(_view.Perguntar("Código do aluno"));
        var e = _emprestimos.Emprestar(livro, aluno);
        _view.Mostrar($"Empréstimo {e.Id} registrado. Devolver até {e.DataPrevista:dd/MM/yyyy}.");
    }

    public void Devolver()
    {
        _emprestimos.Devolver(Entrada.Numero(_view.Perguntar("Código do empréstimo")));
        _view.Mostrar("Devolução registrada.");
    }

    public void ListarAtivos() => Listar(_emprestimos.ListarAtivos());

    public void ListarAtrasados() => Listar(_emprestimos.ListarAtrasados());

    private void Listar(IReadOnlyList<Emprestimo> lista)
    {
        if (lista.Count == 0) _view.Mostrar("Nenhum empréstimo encontrado.");
        foreach (var e in lista)
            _view.Mostrar($"{e.Id} - livro {e.LivroId} | aluno {e.AlunoId} | devolver até {e.DataPrevista:dd/MM/yyyy}");
    }
}
