using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseStatsViewModel
    {
        [Display(Name = "Nazwa ćwiczenia")]
        public string ExerciseName { get; set; }

        [Display(Name = "Treningi (ost. 4 tyg.)")]
        public int FrequencyLast4Weeks { get; set; } 

        [Display(Name = "Łącznie powtórzeń")]
        public int TotalReps { get; set; } 

        [Display(Name = "Średnie obciążenie (kg)")]
        public double AvgWeight { get; set; }

        [Display(Name = "Maks. obciążenie (kg)")]
        public double MaxWeight { get; set; }
    }
}