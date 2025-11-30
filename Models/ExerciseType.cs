using System.ComponentModel.DataAnnotations;
using BeFit.Models; 
namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Display(Name = "Nazwa ćwiczenia")]
        [Required(ErrorMessage = "Nazwa jest wymagana")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 5 znaków")]
        public string Name { get; set; }

        public virtual ICollection<SessionExercise>? SessionExercises { get; set; }

   
        public string? UserId { get; set; }
        public virtual AppUser? User { get; set; }
    }
}