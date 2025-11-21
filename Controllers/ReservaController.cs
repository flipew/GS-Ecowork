using GS.EcoWork.Data;
using GS.EcoWork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GS.EcoWork.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReservaController : ControllerBase
    {
        private readonly EcoWorkContext _context;

        public ReservaController(EcoWorkContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reserva>>> GetReservas()
        {
            return await _context.Reservas.Include(r => r.EstacaoTrabalho).ToListAsync();
        }


        [HttpPost]
        public async Task<ActionResult<Reserva>> PostReserva(Reserva reserva)
        {
            //A estação existe?
            var estacao = await _context.Estacoes.FindAsync(reserva.EstacaoTrabalhoId);
            if (estacao == null)
            {
                return BadRequest("Estação de trabalho não encontrada.");
            }

            //A estação está disponível? (1 = Sim, 0 = Não)
            if (estacao.Disponivel == 0)
            {
                return BadRequest("Esta estação não está disponível para uso.");
            }

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetReservas), new { id = reserva.Id }, reserva);
        }
    }
}