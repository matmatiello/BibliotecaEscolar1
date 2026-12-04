using Biblioteca.Models;
using Biblioteca.Repositories;
using Biblioteca.Services;
using Xunit;

namespace Biblioteca.Tests;

public class RelogioFalso : IRelogio
{
    public DateTime Hoje { get; set; } = new(2026, 3, 1);
}

public class RegrasTests
{
    private readonly RelogioFalso _relogio = new();
    private readonly AcervoService _acervo;
    private readonly AlunoService _alunos;
    private readonly EmprestimoService _emprestimos;
    private readonly Autor _autor;
    private readonly Aluno _aluno;

    public RegrasTests()
    {
        var livros = new RepositorioMemoria<Livro>();
        var alunos = new RepositorioMemoria<Aluno>();
        _acervo = new AcervoService(livros, new RepositorioMemoria<Autor>(),
            new RepositorioMemoria<LivroAutor>());
        _alunos = new AlunoService(alunos);
        _emprestimos = new EmprestimoService(new RepositorioMemoria<Emprestimo>(), livros, alunos,
            new IRegraEmprestimo[]
            {
                new RegraExemplarDisponivel(), new RegraLimitePorAluno(),
                new RegraSemAtraso(), new RegraSemLivroRepetido()
            }, _relogio);
        _autor = _acervo.CadastrarAutor("Autor A");
        _aluno = _alunos.Cadastrar("Aluno Teste", "001", "3A");
    }

    private Livro NovoLivro(string isbn, int quantidade = 1) =>
        _acervo.CadastrarLivro("Livro " + isbn, isbn, quantidade, new[] { _autor.Id });

    [Fact]
    public void LivroEAutorSeRelacionamMuitosParaMuitos()
    {
        var outro = _acervo.CadastrarAutor("Autor B");
        var primeiro = _acervo.CadastrarLivro("Um", "1", 1, new[] { _autor.Id, outro.Id });
        NovoLivro("2");

        Assert.Equal(2, _acervo.AutoresDoLivro(primeiro.Id).Count);
        Assert.Equal(2, _acervo.LivrosDoAutor(_autor.Id).Count);
    }

    [Fact]
    public void LivroSemAutorERecusado() =>
        Assert.Throws<RegraNegocioException>(() =>
            _acervo.CadastrarLivro("Sem autor", "9", 1, Array.Empty<int>()));

    [Fact]
    public void IsbnRepetidoERecusado()
    {
        NovoLivro("1");
        Assert.Throws<RegraNegocioException>(() => NovoLivro("1"));
    }

    [Fact]
    public void MatriculaRepetidaERecusada() =>
        Assert.Throws<RegraNegocioException>(() => _alunos.Cadastrar("Outro", "001", "3B"));

    [Fact]
    public void PrazoDeDevolucaoEDeQuatorzeDias()
    {
        var emprestimo = _emprestimos.Emprestar(NovoLivro("1").Id, _aluno.Id);
        Assert.Equal(new DateTime(2026, 3, 15), emprestimo.DataPrevista);
    }

    [Fact]
    public void SemExemplarDisponivelNaoEmpresta()
    {
        var livro = NovoLivro("1");
        _emprestimos.Emprestar(livro.Id, _aluno.Id);
        var outro = _alunos.Cadastrar("Outro", "002", "3B");

        Assert.Throws<RegraNegocioException>(() => _emprestimos.Emprestar(livro.Id, outro.Id));
    }

    [Fact]
    public void AlunoNaoPegaOMesmoLivroDuasVezes()
    {
        var livro = NovoLivro("1", 2);
        _emprestimos.Emprestar(livro.Id, _aluno.Id);

        Assert.Throws<RegraNegocioException>(() => _emprestimos.Emprestar(livro.Id, _aluno.Id));
    }

    [Fact]
    public void QuartoEmprestimoERecusado()
    {
        foreach (var isbn in new[] { "1", "2", "3" })
            _emprestimos.Emprestar(NovoLivro(isbn).Id, _aluno.Id);
        var quarto = NovoLivro("4");

        Assert.Throws<RegraNegocioException>(() => _emprestimos.Emprestar(quarto.Id, _aluno.Id));
    }

    [Fact]
    public void AlunoComAtrasoNaoPegaOutroLivro()
    {
        _emprestimos.Emprestar(NovoLivro("1").Id, _aluno.Id);
        _relogio.Hoje = _relogio.Hoje.AddDays(15);
        var segundo = NovoLivro("2");

        Assert.Single(_emprestimos.ListarAtrasados());
        Assert.Throws<RegraNegocioException>(() => _emprestimos.Emprestar(segundo.Id, _aluno.Id));
    }

    [Fact]
    public void DevolucaoLiberaOExemplarENaoPodeSerRepetida()
    {
        var livro = NovoLivro("1");
        var emprestimo = _emprestimos.Emprestar(livro.Id, _aluno.Id);
        _emprestimos.Devolver(emprestimo.Id);

        Assert.Throws<RegraNegocioException>(() => _emprestimos.Devolver(emprestimo.Id));
        _emprestimos.Emprestar(livro.Id, _aluno.Id);
        Assert.Single(_emprestimos.ListarAtivos());
    }
}
