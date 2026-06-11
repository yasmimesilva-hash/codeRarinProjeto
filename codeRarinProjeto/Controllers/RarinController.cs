using codeRarinProjeto.Interfaces;
using codeRarinProjeto.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace codeRarinProjeto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RarinController : ControllerBase
    {
        private readonly IRarinRepository _rarinRepository;

        public RarinController(IRarinRepository rarinRepository)
        {
            _rarinRepository = rarinRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var roupas = await _rarinRepository.ListarTodosAsync(); 
                return Ok(roupas);  
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { mensagem = "Erro ao listar as roupas", erro = ex.Message });
            }


        }
        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var roupa = await _rarinRepository.BuscarPorIdAsync(id);

                if (roupa == null)
                    return NotFound(new { mensagem = "Roupa não encontrada" });

                return Ok(roupa);   

            }
            catch (Exception ex )
            {

                return StatusCode(500, new { mensagem = "Erro ao obter roupa", erro = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async  Task<IActionResult> Put(int id, RarinRequestViewModel request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultado = await _rarinRepository.AtualizarAsync(id, request);

                if (!resultado)
                    return NotFound(new { mensagem = "Roupa não encontrada" });
                return NoContent();
            }
            catch (ArgumentException ex)
            {

               return BadRequest(new {mensagem = ex.Message});
            }
            catch (Exception  ex)
            {
                return StatusCode(500, new {mensagem ="Erro ao atualizar o roupa", erro = ex.Message});
            }
        }
        }
    }

