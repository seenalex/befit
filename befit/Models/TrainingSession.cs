using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace befit.Models
{
    public class TrainingSession : IValidatableObject
    {
        public int Id { get; set; }

        [Display(Name = "Rozpoczęcie (data i godzina)")]
        [Required(ErrorMessage = "Podaj datę i godzinę rozpoczęcia.")]
        public DateTime Start { get; set; }

        [Display(Name = "Zakończenie (data i godzina)")]
        [Required(ErrorMessage = "Podaj datę i godzinę zakończenia.")]
        public DateTime End { get; set; }

        [ValidateNever]
        public string UserId { get; set; } = string.Empty;

        public IdentityUser? User { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (End <= Start)
            {
                yield return new ValidationResult("Zakończenie musi być późniejsze niż rozpoczęcie.", new[] { nameof(End) });
            }
        }
    }
}
