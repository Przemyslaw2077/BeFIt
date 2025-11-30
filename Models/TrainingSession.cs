using System.ComponentModel.DataAnnotations;

namespace Befit.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }
        [Display(Name = "Początek")]
        public DateTime Start { get; set; }
        [Display(Name = "Koniec")]
        public DateTime End { get; set; }

        public string? CreatedById { get; set; }
        public AppUser? CreatedBy { get; set; }

    }
}
