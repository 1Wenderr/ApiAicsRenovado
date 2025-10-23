using ApiAics.Models;

namespace ApiAics.Repositorios.Interfaces
{
    public interface IUsuarioJuriRepositorio
    {
        Task<UsuarioJuriModel> Adicionar(UsuarioJuriModel usuariojuriModel);
        Task<bool> Apagar(int id);
        Task<UsuarioJuriModel> Atualizar(UsuarioJuriModel usuariojuriModel, int id);
        Task<UsuarioJuriModel> BuscarPorId(int id);
        Task<List<UsuarioJuriModel>> BuscarTodosUsuariosJuri();
    }
}
