namespace PlantRecommender.Models
{
    public class FloraPlant
    {
        public int Id { get; set; }//alle properties
        public string ScientificName { get; set; } = "";
        public string CommonName { get; set; } = "";
        public string Family { get; set; } = "";

        public string LightRequirement { get; set; } = "";
        public int MinLux { get; set; }
        public int MaxLux { get; set; }

        public int WateringFrequencyDays { get; set; }

        public int MinTemperature { get; set; }
        public int MaxTemperature { get; set; }

        public int IdealHumidity { get; set; }

        public bool? IsToxicToDogs { get; set; }//nullable bool zodat ook een null waarde kan
        public bool? IsToxicToCats { get; set; }//same same
        public string ToxicityStatus { get; set; } = "";
        public string ToxicitySymptoms { get; set; } = "";

        public string CareConfidence { get; set; } = "";
        public string ImageUrl { get; set; } = "";
    }
}