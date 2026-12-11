using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O servico é obrigatório.")]
        [StringLength(100, MinimumLength = 3)]
        public string Serviço { get; set; } = string.Empty;

        [Required(ErrorMessage = "O ValorHora é obrigatório.")]
        public string ValorHora { get; set; } = "17,50€";

        public bool Activo { get; set; } = true;
    }
}