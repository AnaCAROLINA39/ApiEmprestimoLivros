using ApiEmprestimoLivros.Models;

namespace ApiEmprestimoLivros.Interfaces
{
    public interface IClienteRepository
    {
        void Incluir(Cliente cliente);
        void Alterar (Cliente cliente);
        void Excluir (Cliente cliente);

        Task<Cliente> SelecinarByPk (int id);
       Task<IEnumerable<Cliente>> SelecinarTodos ();
        Task<bool> SaveAllAsync();
    }
}
