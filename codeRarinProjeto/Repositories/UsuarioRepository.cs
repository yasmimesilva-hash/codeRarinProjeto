using codeRarinProjeto.Context;
using codeRarinProjeto.Domains;
using codeRarinProjeto.Interfaces;

using codeRarinProjeto.ViewModels;
using codeRarinProjeto.ViewModels.Utils;
using Microsoft.EntityFrameworkCore;

namespace codeRarinProjeto.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {

        private readonly CodeRarinContext _context;

        public UsuarioRepository(CodeRarinContext context)
        {
            _context = context;
        }



        public async Task<Usuario?> ValidarEmailSenhaAsync(LoginViewModel login)
        {
            var usuario = await _context.Usuarios
               .FirstOrDefaultAsync(u => u.Email == login.Email);

            if (usuario == null)
                return null;

            if (SenhaUtlis.EstaHashada(usuario.Senha))
            {
                if (SenhaUtlis.VerificarSenha(login.Senha, usuario.Senha))
                    return usuario;

                return null;
            }
            else
            {
                if (usuario.Senha == login.Senha)
                {
                    usuario.Senha = SenhaUtlis.HashSenha(login.Senha);
                    await _context.SaveChangesAsync();
                    return usuario;
                }

                return null;
            }
        }
    }
}







