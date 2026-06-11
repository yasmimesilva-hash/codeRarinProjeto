using codeRarinProjeto.Domains;
using codeRarinProjeto.ViewModels;

namespace codeRarinProjeto.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ValidarEmailSenhaAsync(LoginViewModel login);
    }
}
