using System.ComponentModel.DataAnnotations;

namespace VetAppointmentMvc.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "ПІБ обов'язкове")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Телефон обов'язковий")]
        [Phone]
        public string Phone { get; set; } = null!;

        public List<Pet> Pets { get; set; } = new();
    }
}