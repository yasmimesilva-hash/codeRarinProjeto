using codeRarinProjeto.Domains;
using codeRarinProjeto.Interfaces;
using codeRarinProjeto.Repositories;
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
                return StatusCode(500, new {mensagem ="Erro ao atualizar a roupa", erro = ex.Message});
            }
        }


        [HttpPost]

        public async Task<IActionResult> Post(RarinRequestViewModel request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var roupa = await _rarinRepository.CadastrarAsync(request);
                return CreatedAtAction(nameof(GetById), new {id = roupa.Id},roupa);
            }
            catch (ArgumentException ex)
            {

               return BadRequest(new {mansagem = ex.Message});
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { mensagem = "Erro ao cadastrar a roupa", erro = ex.Message });
            }
        }



        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var resultado = await _rarinRepository.RemoverAsync(id);

                if (!resultado)
                    return NotFound(new { mensagem = " Roupa não encontrada" });

                return Ok(new { mensagem = "Roupa deletada com sucesso" });
            }
            catch (Exception ex)
            {

              return StatusCode(500, new { mensagem = "Erro ao excluir o bolo", erro = ex.Message});
            }
        }   



        }
    }

