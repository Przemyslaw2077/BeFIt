using System.ComponentModel.DataAnnotations;

namespace Befit.Models
{
    public class ExcerciseEntry

    {
        public int Id { get; set; }
        [Range(1, 500, ErrorMessage = "Maksymalna wartość to 500")]
        [Display(Name = "Obciążenie")]
        public double weight { get; set; }
        [Range(1, 500, ErrorMessage = "Maksymalna wartość to 500")]
        [Display(Name = "Serie")]
        public int sets { get; set; }
        [Display(Name = "Powtórzenia")]
        [Range(1, 500, ErrorMessage = "Maksymalna wartość to 500")]
        public int Repeat { get; set; }

        public int trainingSessionId { get; set; }
        [Display(Name = " Start Sesji")]
        public TrainingSession? TrainingSession { get; set; }

        public int excerciseTypeId { get; set; }
        [Display(Name = "Typ ćwiczeń")]
        public ExcerciseType? ExcerciseType { get; set; }
        public string? CreatedById { get; set; }
        public AppUser? CreatedBy { get; set; }
    }
}
