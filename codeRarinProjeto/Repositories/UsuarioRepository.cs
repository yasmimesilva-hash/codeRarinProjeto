using codeRarinProjeto.Context;
using codeRarinProjeto.Domains;
using codeRarinProjeto.Interfaces;
using codeRarinProjeto.ViewModels;

namespace codeRarinProjeto.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {

        private readonly CodeRarinContext _context;

        public UsuarioRepository(CodeRarinContext context)
        {
            _context = context;
        }
        public Task<Usuario?> ValidarEmailSenhaAsync(LoginViewModel login)
        {
            throw new NotImplementedException();
        }
    }
}
