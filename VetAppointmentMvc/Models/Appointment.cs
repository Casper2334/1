using System.ComponentModel.DataAnnotations;

namespace VetAppointmentMvc.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public DateTime DateTime { get; set; }

        [Required]
        public string Reason { get; set; } = null!;

        [Required]
        public int PetId { get; set; }

        public Pet Pet { get; set; } = null!;
    }
}