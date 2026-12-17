namespace PlantRecommender.Models
{
    public class Recommendation
    {
        public FloraPlant Plant { get; set; } = new FloraPlant();
        public double MatchScore { get; set; }
    }
}