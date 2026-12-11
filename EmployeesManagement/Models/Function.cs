using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
    public class Function
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Cargo é obrigatório.")]
        [StringLength(100)]
        public string Cargo { get; set; } = string.Empty;

        public bool Ativo { get; set; } = false;
    }
}