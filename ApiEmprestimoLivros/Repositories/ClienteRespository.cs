using ApiEmprestimoLivros.Context;
using ApiEmprestimoLivros.Interfaces;
using ApiEmprestimoLivros.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ApiEmprestimoLivros.Repositories
{
    public class ClienteRespository : IClienteRepository
    {

        private readonly BibliotecaContext _context;

        public ClienteRespository(BibliotecaContext context)
        {
            _context = context;
        }

        public void Alterar(Cliente cliente)
        {
           _context.Entry(cliente).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

        }

        public void Excluir(Cliente cliente)
        { 
            _context.Clientes.Remove(cliente);
        }

        public void Incluir(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
        }

        public async Task<bool> SaveAllAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Cliente> SelecinarByPk(int id)
        {
            return await _context.Clientes.Where(x => x.Id == id).FirstOrDefaultAsync();



        }

        public async Task<IEnumerable<Cliente>> SelecinarTodos()
        {
            return await _context.Clientes.ToListAsync();
        }
    }
}
