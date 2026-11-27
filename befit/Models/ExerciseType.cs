using System.ComponentModel.DataAnnotations;

namespace befit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Display(Name = "Nazwa ćwiczenia")]
        [Required(ErrorMessage = "Podaj nazwę ćwiczenia.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Nazwa musi mieć od 2 do 100 znaków.")]
        public string Name { get; set; } = string.Empty;
    }
}
