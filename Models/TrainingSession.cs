using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Display(Name = "Początek treningu")]
        public DateTime StartDateTime { get; set; } 

        [Display(Name = "Koniec treningu")]
        public DateTime EndDateTime { get; set; }   

        public virtual ICollection<SessionExercise>? SessionExercises { get; set; }

        public string? UserId { get; set; }
        public virtual AppUser? User { get; set; }
    }
}