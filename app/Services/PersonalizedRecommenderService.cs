using PlantRecommender.Models;

namespace PlantRecommender.Services
{
    public class PersonalizedRecommenderService
    {
        private readonly FloraPlantService floraPlantService;//we declareren een veld Hiermee zeggen we: onze klasse heeft een veld van het type FloraPlantService, maar we kennen er nog geen waarde aan toe.
        public PersonalizedRecommenderService(
            FloraPlantService floraPlantService)// hiermee zeggenwe: wanneer iemand een personalizedRecommenderService aanmaakt moet er FloraPlantService-object meegegeven worden
        {
            this.floraPlantService = floraPlantService;//we kennen de ontvangen waarde toe aan ons veld
        }

        public List<FloraPlant> FilterPlants(UserProfile profile)
        {
            var filteredPlants = new List<FloraPlant>();

            foreach (var plant in floraPlantService.GetPlants())
            {
                // Temperature filter
                if (profile.Temperature.HasValue)
                {
                    if (profile.Temperature.Value < plant.MinTemperature || profile.Temperature.Value > plant.MaxTemperature)
                    {
                        continue;//als geen temp in profiel of als temp van plant hoger dan max temp of min temp van plant is slaan we ook over
                    }
                }

                // Cat toxicity filter
                if (profile.HasCat == true)
                {
                    if (plant.IsToxicToCats != false || plant.ToxicityStatus != "aspca_verified")
                    {
                        continue;//continue om plant (iteratie) over te slaan maar niet de hele loop
                    }
                }

                // Dog toxicity filter
                if (profile.HasDog == true)
                {
                    if (plant.IsToxicToDogs != false || plant.ToxicityStatus != "aspca_verified")
                    {
                        continue;
                    }
                }

                filteredPlants.Add(plant);
            }

            return filteredPlants;
        }
        private double CalculateLightScore(FloraPlant plant, int availableLux)
        {
            if (availableLux < plant.MinLux)
            {
                return (double)availableLux / plant.MinLux;
            }

            if (availableLux > plant.MaxLux)
            {
                return (double)plant.MaxLux / availableLux;
            }

            return 1.0;
        }
        private double CalculateWateringScore(FloraPlant plant, int preferredDays)
        {
            return (double)Math.Min(plant.WateringFrequencyDays, preferredDays)/ Math.Max(plant.WateringFrequencyDays, preferredDays);
        }
        private double CalculateHumidityScore(FloraPlant plant, int humidity)
        {
            double difference = Math.Abs(humidity - plant.IdealHumidity);
            return Math.Max(0, 1 - difference / 30.0);
        }
        public double CalculateMatchScore(FloraPlant plant, UserProfile profile)
        {
            var userVector = new List<double>();
            var plantVector = new List<double>();

            if (profile.AvailableLux.HasValue)
            {
                double score = CalculateLightScore(plant, profile.AvailableLux.Value);
                AddFeature(userVector, plantVector, score);
            }
            if (profile.PreferredWateringDays.HasValue)
            {
                double score = CalculateWateringScore(plant, profile.PreferredWateringDays.Value);
                AddFeature(userVector, plantVector, score);
            }
            if (profile.Humidity.HasValue)
            {
                double score = CalculateHumidityScore(plant, profile.Humidity.Value);
                AddFeature(userVector, plantVector, score);
            }
            // No preferences provided
            if (userVector.Count == 0)
            {
                return 0;
            }

            return SimilarityService.CosineSimilarity(userVector.ToArray(), plantVector.ToArray());
        }
        private void AddFeature(List<double> userVector, List<double> plantVector, double score)
        {
            userVector.Add(1);
            userVector.Add(0);

            plantVector.Add(score);
            plantVector.Add(Math.Sqrt(1 - score * score));
        }
        public List<Recommendation> Recommend(UserProfile profile, int topN = 5)
        {
            var suitablePlants = FilterPlants(profile);

            var recommendations = new List<Recommendation>();

            foreach (var plant in suitablePlants)
            {
                double score = CalculateMatchScore(plant, profile);

                var recommendation = new Recommendation
                {
                    Plant = plant,
                    MatchScore = score
                };

                recommendations.Add(recommendation);
            }

            return recommendations.OrderByDescending(r => r.MatchScore).Take(topN).ToList();// linq + lambda
        }
    }
}