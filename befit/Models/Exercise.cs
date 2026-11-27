using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace befit.Models
{
    public class Exercise
    {
        public int Id { get; set; }

        [Display(Name = "Sesja treningowa")]
        [Required(ErrorMessage = "Wybierz sesję treningową.")]
        public int TrainingSessionId { get; set; }

        [Display(Name = "Sesja treningowa")]
        public TrainingSession? TrainingSession { get; set; }

        [Display(Name = "Typ ćwiczenia")]
        [Required(ErrorMessage = "Wybierz typ ćwiczenia.")]
        public int ExerciseTypeId { get; set; }

        [Display(Name = "Typ ćwiczenia")]
        public ExerciseType? ExerciseType { get; set; }

        [Display(Name = "Obciążenie (kg)")]
        [Range(0, 1000, ErrorMessage = "Obciążenie musi mieścić się w zakresie 0–1000 kg.")]
        public double Weight { get; set; }

        [Display(Name = "Liczba serii")]
        [Range(1, 100, ErrorMessage = "Liczba serii musi mieścić się w zakresie 1–100.")]
        public int Sets { get; set; }

        [Display(Name = "Liczba powtórzeń w serii")]
        [Range(1, 1000, ErrorMessage = "Liczba powtórzeń musi mieścić się w zakresie 1–1000.")]
        public int Reps { get; set; }

        [ValidateNever]
        public string UserId { get; set; } = string.Empty;
    }
}
