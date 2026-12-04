using Biblioteca.Controllers;
using Biblioteca.Models;
using Biblioteca.Repositories;
using Biblioteca.Services;
using Biblioteca.Views;

// Único ponto que conhece as implementações concretas (inversão de dependência).
static IRepositorio<T> Repo<T>(string nome) where T : Entidade =>
    new RepositorioJson<T>(Path.Combine("dados", nome + ".json"));

var livros = Repo<Livro>("livros");
var autores = Repo<Autor>("autores");
var vinculos = Repo<LivroAutor>("livros_autores");
var alunos = Repo<Aluno>("alunos");
var emprestimos = Repo<Emprestimo>("emprestimos");

var regras = new IRegraEmprestimo[]
{
    new RegraExemplarDisponivel(),
    new RegraLimitePorAluno(),
    new RegraSemAtraso(),
    new RegraSemLivroRepetido()
};

var view = new ConsoleView();
var menu = new MenuController(
    view,
    new AcervoController(new AcervoService(livros, autores, vinculos), view),
    new AlunoController(new AlunoService(alunos), view),
    new EmprestimoController(
        new EmprestimoService(emprestimos, livros, alunos, regras, new RelogioSistema()), view));

menu.Executar();
