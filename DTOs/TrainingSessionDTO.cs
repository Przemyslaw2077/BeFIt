using System.ComponentModel.DataAnnotations;

namespace Befit.DTOs
{
    public class TrainingSessionDTO
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Start")]
        public DateTime Start { get; set; }

        [Required]
        [Display(Name = "Koniec")]
        public DateTime End { get; set; }

  
    }
}
