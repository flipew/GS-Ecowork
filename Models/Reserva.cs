using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GS.EcoWork.Models
{
    [Table("TB_GS_RESERVA")]
    public class Reserva
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NomeColaborador { get; set; }

        [Required]
        public DateTime DataReserva { get; set; }

        // Qual estação foi reservada?
        public int EstacaoTrabalhoId { get; set; }

        [ForeignKey("EstacaoTrabalhoId")]
        public EstacaoTrabalho? EstacaoTrabalho { get; set; }
    }
}