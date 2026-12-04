using Biblioteca.Models;
using Biblioteca.Views;

namespace Biblioteca.Controllers;

public class MenuController
{
    private readonly IView _view;
    private readonly List<(string Texto, Action Acao)> _opcoes;

    public MenuController(IView view, AcervoController acervo, AlunoController alunos,
        EmprestimoController emprestimos)
    {
        _view = view;
        _opcoes = new()
        {
            ("Cadastrar autor", acervo.CadastrarAutor),
            ("Cadastrar livro", acervo.CadastrarLivro),
            ("Listar livros", acervo.ListarLivros),
            ("Consultar livros por autor", acervo.LivrosPorAutor),
            ("Cadastrar aluno", alunos.Cadastrar),
            ("Listar alunos", alunos.Listar),
            ("Registrar empréstimo", emprestimos.Emprestar),
            ("Registrar devolução", emprestimos.Devolver),
            ("Listar empréstimos ativos", emprestimos.ListarAtivos),
            ("Listar empréstimos atrasados", emprestimos.ListarAtrasados)
        };
    }

    public void Executar()
    {
        while (true)
        {
            _view.Mostrar("\n=== Biblioteca Escolar ===");
            for (var i = 0; i < _opcoes.Count; i++)
                _view.Mostrar($"{i + 1}. {_opcoes[i].Texto}");
            _view.Mostrar("0. Sair");

            var escolha = _view.Perguntar("Opção");
            if (escolha == "0") return;

            if (!int.TryParse(escolha, out var n) || n < 1 || n > _opcoes.Count)
            {
                _view.Mostrar("Opção inválida.");
                continue;
            }

            try
            {
                _opcoes[n - 1].Acao();
            }
            catch (RegraNegocioException ex)
            {
                _view.Mostrar("Atenção: " + ex.Message);
            }
        }
    }
}
