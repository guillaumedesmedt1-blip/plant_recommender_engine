using System.ComponentModel.DataAnnotations;
namespace PlantRecommender.Models
{
    public class UserProfile
    {
        [Range(0, int.MaxValue)]//data annotation, geeft aan welke waarden toegestaan zijn voor deze property
        public int? AvailableLux { get; set; }

        [Range(-50.0, 60.0)]
        public double? Temperature { get; set; }

        [Range(0, 100)]
        public int? Humidity { get; set; }

        [Range(1, int.MaxValue)]
        public int? PreferredWateringDays { get; set; }

        public bool? HasCat { get; set; }
        public bool? HasDog { get; set; }
    }
}