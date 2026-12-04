using Biblioteca.Models;
using Biblioteca.Repositories;

namespace Biblioteca.Services;

public class EmprestimoService
{
    public const int PrazoEmDias = 14;

    private readonly IRepositorio<Emprestimo> _emprestimos;
    private readonly IRepositorio<Livro> _livros;
    private readonly IRepositorio<Aluno> _alunos;
    private readonly IEnumerable<IRegraEmprestimo> _regras;
    private readonly IRelogio _relogio;

    public EmprestimoService(IRepositorio<Emprestimo> emprestimos, IRepositorio<Livro> livros,
        IRepositorio<Aluno> alunos, IEnumerable<IRegraEmprestimo> regras, IRelogio relogio)
    {
        _emprestimos = emprestimos;
        _livros = livros;
        _alunos = alunos;
        _regras = regras;
        _relogio = relogio;
    }

    public Emprestimo Emprestar(int livroId, int alunoId)
    {
        var livro = _livros.BuscarPorId(livroId)
            ?? throw new RegraNegocioException("Livro não encontrado.");
        var aluno = _alunos.BuscarPorId(alunoId)
            ?? throw new RegraNegocioException("Aluno não encontrado.");

        var contexto = new ContextoEmprestimo(livro, aluno, _emprestimos.Listar(), _relogio.Hoje);
        foreach (var regra in _regras)
            regra.Validar(contexto);

        var emprestimo = new Emprestimo
        {
            LivroId = livroId,
            AlunoId = alunoId,
            DataEmprestimo = _relogio.Hoje,
            DataPrevista = _relogio.Hoje.AddDays(PrazoEmDias)
        };
        _emprestimos.Adicionar(emprestimo);
        return emprestimo;
    }

    public void Devolver(int emprestimoId)
    {
        var emprestimo = _emprestimos.BuscarPorId(emprestimoId)
            ?? throw new RegraNegocioException("Empréstimo não encontrado.");
        if (!emprestimo.Ativo)
            throw new RegraNegocioException("Este empréstimo já foi devolvido.");

        emprestimo.DataDevolucao = _relogio.Hoje;
        _emprestimos.Atualizar(emprestimo);
    }

    public IReadOnlyList<Emprestimo> ListarAtivos() =>
        _emprestimos.Listar().Where(e => e.Ativo).ToList();

    public IReadOnlyList<Emprestimo> ListarAtrasados() =>
        _emprestimos.Listar().Where(e => e.Atrasado(_relogio.Hoje)).ToList();
}
