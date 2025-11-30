namespace Befit.Models.VievModels
{
    public class ExerciseStats
    {
        public string? ExerciseName { get; set; }
        public int TotalTimes { get; set; }     
        public int TotalReps { get; set; }      
        public double AverageWeight { get; set; }
        public double MaxWeight { get; set; }
    }
}
