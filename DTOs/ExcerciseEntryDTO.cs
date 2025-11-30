using System.ComponentModel.DataAnnotations;

namespace Befit.DTOs
{
    public class ExerciseEntryDTO
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }
       


        [Required]
        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }


        [Range(1, 500, ErrorMessage = "Maksymalna wartość to 500")]
        [Required]
        [Display(Name = "Serie")]
        public int Sets { get; set; }



        [Range(1, 500, ErrorMessage = "Maksymalna wartość to 500")]
        [Required]
        [Display(Name = "Powtórzenia w serii")]
        public int Repeat { get; set; }


        [Range(1, 500, ErrorMessage = "Maksymalna wartość to 500")]
        [Required]
        [Display(Name = "Ciężar")]
        public double Weight { get; set; }

 
    }
}
