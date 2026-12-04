namespace Biblioteca.Models;

public abstract class Entidade
{
    public int Id { get; set; }
}

public class Livro : Entidade
{
    public string Titulo { get; set; } = "";
    public string Isbn { get; set; } = "";
    public int Quantidade { get; set; }
}

public class Autor : Entidade
{
    public string Nome { get; set; } = "";
}

/// <summary>Associação do relacionamento muitos para muitos entre Livro e Autor.</summary>
public class LivroAutor : Entidade
{
    public int LivroId { get; set; }
    public int AutorId { get; set; }
}

public class Aluno : Entidade
{
    public string Nome { get; set; } = "";
    public string Matricula { get; set; } = "";
    public string Turma { get; set; } = "";
}

/// <summary>Liga Aluno e Livro (n:n ao longo do tempo).</summary>
public class Emprestimo : Entidade
{
    public int LivroId { get; set; }
    public int AlunoId { get; set; }
    public DateTime DataEmprestimo { get; set; }
    public DateTime DataPrevista { get; set; }
    public DateTime? DataDevolucao { get; set; }

    public bool Ativo => DataDevolucao is null;
    public bool Atrasado(DateTime hoje) => Ativo && hoje.Date > DataPrevista.Date;
}

public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}
