using Portfolio.Tabelas;

namespace Portfolio.Interfaces
{
    public interface IAdmin
    {
        Task<TabelaProblem<string>> DeletarUsuarios(string Email, CancellationToken cancellationToken);
        Task<TabelaProblem<string>> LogarAdm(string Email, string Senha, CancellationToken cancellationToken);
        Task<TabelaProblem<string>> Ban(Banimento banimento, CancellationToken cancellationToken);
    }
}
