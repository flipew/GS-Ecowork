using GS.EcoWork.Data;
using GS.EcoWork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GS.EcoWork.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EstacaoTrabalhoController : ControllerBase
    {
        private readonly EcoWorkContext _context;

        public EstacaoTrabalhoController(EcoWorkContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstacaoTrabalho>>> GetEstacoes()
        {
            return await _context.Estacoes.Include(e => e.Reservas).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<EstacaoTrabalho>> PostEstacao(EstacaoTrabalho estacao)
        {
            _context.Estacoes.Add(estacao);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetEstacoes), new { id = estacao.Id }, estacao);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEstacao(int id)
        {
            var estacao = await _context.Estacoes.FindAsync(id);
            if (estacao == null) return NotFound();

            _context.Estacoes.Remove(estacao);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}