using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GS.EcoWork.Models
{
    [Table("TB_GS_ESTACAO_TRABALHO")]
    public class EstacaoTrabalho
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome/código da estação é obrigatório")]
        public string Codigo { get; set; }

        // Mudamos de bool para int (0 = Não, 1 = Sim)
        public int TemComputador { get; set; }

        // Mudamos de bool para int (0 = Ocupado, 1 = Livre)
        public int Disponivel { get; set; } = 1;

        [JsonIgnore]
        public ICollection<Reserva>? Reservas { get; set; }
    }
}