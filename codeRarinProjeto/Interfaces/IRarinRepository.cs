using codeRarinProjeto.ViewModels;

namespace codeRarinProjeto.Interfaces
{
    public interface IRarinRepository
    {

        Task<IEnumerable<RarinResponseViewModel>> ListarTodosAsync();
        Task<RarinResponseViewModel?> BuscarPorIdAsync(int id);

        Task<RarinResponseViewModel> CadastrarAsync(RarinRequestViewModel rarin);

        Task<bool> AtualizarAsync(int id, RarinRequestViewModel rarin);

        Task <bool> RemoverAsync(int id);
    }
}
