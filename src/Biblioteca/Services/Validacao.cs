using Biblioteca.Models;

namespace Biblioteca.Services;

internal static class Validacao
{
    public static void Obrigatorio(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new RegraNegocioException($"O campo {campo} é obrigatório.");
    }
}
