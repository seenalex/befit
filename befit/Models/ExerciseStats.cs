using System.ComponentModel.DataAnnotations;

namespace befit.Models
{
    public class ExerciseStats
    {
        [Display(Name = "Typ ćwiczenia")]
        public string ExerciseTypeName { get; set; } = string.Empty;

        [Display(Name = "Liczba wykonań")]
        public int Count { get; set; }

        [Display(Name = "Łączna liczba powtórzeń")]
        public int TotalReps { get; set; }

        [Display(Name = "Średnie obciążenie (kg)")]
        public double AverageWeight { get; set; }

        [Display(Name = "Maksymalne obciążenie (kg)")]
        public double MaxWeight { get; set; }
    }
}
