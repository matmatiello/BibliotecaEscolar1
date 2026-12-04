using Biblioteca.Models;
using Biblioteca.Repositories;

namespace Biblioteca.Services;

public class AlunoService
{
    private readonly IRepositorio<Aluno> _alunos;

    public AlunoService(IRepositorio<Aluno> alunos) => _alunos = alunos;

    public Aluno Cadastrar(string nome, string matricula, string turma)
    {
        Validacao.Obrigatorio(nome, "nome");
        Validacao.Obrigatorio(matricula, "matrícula");
        Validacao.Obrigatorio(turma, "turma");
        if (_alunos.Listar().Any(a => a.Matricula == matricula.Trim()))
            throw new RegraNegocioException("Matrícula já cadastrada.");

        var aluno = new Aluno { Nome = nome.Trim(), Matricula = matricula.Trim(), Turma = turma.Trim() };
        _alunos.Adicionar(aluno);
        return aluno;
    }

    public IReadOnlyList<Aluno> Listar() => _alunos.Listar();
}
