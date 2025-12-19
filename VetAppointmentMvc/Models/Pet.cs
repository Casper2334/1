using System.ComponentModel.DataAnnotations;

namespace VetAppointmentMvc.Models
{
    public class Pet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Кличка обов'язкова")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Вид обов'язковий")]
        public string Species { get; set; } = null!;

        public int Age { get; set; }

        [Required(ErrorMessage = "Власник обов'язковий")]
        public int ClientId { get; set; }

        public Client Client { get; set; } = null!;

        public List<Appointment> Appointments { get; set; } = new();
    }
}