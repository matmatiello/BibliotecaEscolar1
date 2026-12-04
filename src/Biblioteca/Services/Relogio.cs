namespace Biblioteca.Services;

public interface IRelogio
{
    DateTime Hoje { get; }
}

public class RelogioSistema : IRelogio
{
    public DateTime Hoje => DateTime.Today;
}
