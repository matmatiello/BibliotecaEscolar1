using Biblioteca.Models;

namespace Biblioteca.Services;

/// <summary>Dados que as regras podem consultar antes de autorizar um empréstimo.</summary>
public record ContextoEmprestimo(
    Livro Livro,
    Aluno Aluno,
    IReadOnlyList<Emprestimo> Emprestimos,
    DateTime Hoje);

/// <summary>Novas regras são criadas sem alterar o serviço (princípio aberto/fechado).</summary>
public interface IRegraEmprestimo
{
    void Validar(ContextoEmprestimo contexto);
}

public class RegraExemplarDisponivel : IRegraEmprestimo
{
    public void Validar(ContextoEmprestimo c)
    {
        if (c.Emprestimos.Count(e => e.Ativo && e.LivroId == c.Livro.Id) >= c.Livro.Quantidade)
            throw new RegraNegocioException("Não há exemplar disponível.");
    }
}

public class RegraLimitePorAluno : IRegraEmprestimo
{
    public const int Limite = 3;

    public void Validar(ContextoEmprestimo c)
    {
        if (c.Emprestimos.Count(e => e.Ativo && e.AlunoId == c.Aluno.Id) >= Limite)
            throw new RegraNegocioException($"O aluno já possui {Limite} empréstimos ativos.");
    }
}

public class RegraSemAtraso : IRegraEmprestimo
{
    public void Validar(ContextoEmprestimo c)
    {
        if (c.Emprestimos.Any(e => e.AlunoId == c.Aluno.Id && e.Atrasado(c.Hoje)))
            throw new RegraNegocioException("O aluno possui devolução em atraso.");
    }
}

public class RegraSemLivroRepetido : IRegraEmprestimo
{
    public void Validar(ContextoEmprestimo c)
    {
        if (c.Emprestimos.Any(e => e.Ativo && e.AlunoId == c.Aluno.Id && e.LivroId == c.Livro.Id))
            throw new RegraNegocioException("O aluno já está com este livro.");
    }
}
