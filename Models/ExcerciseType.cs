using System.ComponentModel.DataAnnotations;

namespace Befit.Models
{
    public class ExcerciseType
    {
        public int Id { get; set; }

        [Display(Name = "Typ ćwiczenia")]
        [MaxLength(50)]
        public string? Name { get; set; }
    }
}
