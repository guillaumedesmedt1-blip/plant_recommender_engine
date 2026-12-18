using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.SemanticKernel;
using PlantRecommender.Models;
using PlantRecommender.Services;

namespace PlantRecommender.Agents
{
    public class PlantRecommendationPlugin
    {
        private readonly PersonalizedRecommenderService recommenderService;

        public PlantRecommendationPlugin(
            PersonalizedRecommenderService recommenderService)
        {
            this.recommenderService = recommenderService;
        }

        [KernelFunction("get_plant_recommendations")]
        [Description("Returns personalized houseplant recommendations based on the user's environment and preferences.")]
        public List<Recommendation> GetRecommendations(

            [Description("Available light in lux.")]
            int? availableLux = null,

            [Description("Room temperature in degrees Celsius.")]
            double? temperature = null,

            [Description("Relative humidity as a percentage.")]
            int? humidity = null,

            [Description("Preferred number of days between watering.")]
            int? preferredWateringDays = null,

            [Description("Whether the user has a cat. Null if unknown.")]
            bool? hasCat = null,

            [Description("Whether the user has a dog. Null if unknown.")]
            bool? hasDog = null)
        {
            var profile = new UserProfile
            {
                AvailableLux = availableLux,
                Temperature = temperature,
                Humidity = humidity,
                PreferredWateringDays = preferredWateringDays,
                HasCat = hasCat,
                HasDog = hasDog
            };

            Validator.ValidateObject(
                profile,
                new ValidationContext(profile),
                validateAllProperties: true);

            if (availableLux == null &&
                preferredWateringDays == null &&
                humidity == null)
            {
                throw new ArgumentException(
                    "At least one scoring preference is required.");
            }
            //Console.WriteLine("AI agent called de recommendation plugin");
            return recommenderService.Recommend(profile, 5);
        }
    }
}