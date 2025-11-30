using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class SessionExercise
    {
        public int Id { get; set; }

        [Display(Name = "Obciążenie (kg)")]
        public double Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Display(Name = "Powtórzenia w serii")]
        public int Reps { get; set; }

        [Display(Name = "Ćwiczenie")]
        public int ExerciseTypeId { get; set; }
        public virtual ExerciseType? ExerciseType { get; set; }

        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }
        public virtual TrainingSession? TrainingSession { get; set; }


        public string? UserId { get; set; }
        public virtual AppUser? User { get; set; }
    }
}