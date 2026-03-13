using ApiEmprestimoLivros.Models;
using ApiEmprestimoLivros.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiEmprestimoLivros.Controllers

{
    [ApiController]
    [Route("Api/[controller]")]

    public class ClienteController : Controller
    {
        public readonly ClienteRespository _clienteRespository;

        public ClienteController(ClienteRespository clienteRepository)
        {
            _clienteRespository = clienteRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetCliente()
        {
            return Ok(await _clienteRespository.SelecinarTodos());
        }

        [HttpPost]
        public async Task<ActionResult> CadastrarCliente(Cliente cliente)
        {
            _clienteRespository.Incluir(cliente);
            if (await _clienteRespository.SaveAllAsync())
            {
                return Ok("Cliente cadastrado com sucesso!");
            }
            return BadRequest("Ocorreu um erro ao salvar o cliente.");
        }

        [HttpPut]
        public async Task<ActionResult> AlteraCliente([FromBody] Cliente cliente)
        {
            _clienteRespository.Alterar(cliente);
            if (await _clienteRespository.SaveAllAsync())
            {
                return Ok("Cliente alterado com sucesso!");
            }
            return BadRequest("Ocorreu um erro ao editar cliente.");

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> ExcluirCliente(int id)

        {
          var cliente = await  _clienteRespository.SelecinarByPk(id);
            if(cliente == null)
            {
                return NotFound("cliente nao encontrado");
            }

            _clienteRespository.Excluir(cliente);

            if(await _clienteRespository.SaveAllAsync())
            {
                return Ok("Cliente Excluido com Sucesso!");
            }
            return BadRequest("Error ao Excluir Cliente");
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> ListarPorId( int id)
        {
            var cliente = await _clienteRespository.SelecinarByPk(id);
            if(cliente == null)
            {
                return NotFound("Cliente nao Encontado!");

            }
            return Ok(cliente);
        }
    }
}
