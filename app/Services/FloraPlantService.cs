using Microsoft.VisualBasic.FileIO;
using PlantRecommender.Models;

namespace PlantRecommender.Services
{
    public class FloraPlantService
    {
        private readonly List<FloraPlant> plants;

        public FloraPlantService()
        {
            plants = LoadPlants();
        }

        private List<FloraPlant> LoadPlants()
        {
            var plants = new List<FloraPlant>();

            string path = Path.Combine(
                AppContext.BaseDirectory,//geeft pad terug naar de basismap van uitgevoerde applicatie
                "Data",
                "floradb_sample.csv"
            );

            using var parser = new TextFieldParser(path);//opent en lees het bestand. 'Using' dient om resource automatisch op te ruimen zodra niet meer nodig is

            parser.TextFieldType = FieldType.Delimited;//instellen dat velden uit csv met delimiter worden gescheiden
            parser.SetDelimiters(",");//hier verduidelijken we welke delimiter juist
            parser.HasFieldsEnclosedInQuotes = true;//hiermee geven we aan dat velden tussen dubbele aanhalingsteken kunnen staan

            // Read the column names
            var headers = parser.ReadFields();//even de headers inlezen, opslaan in array van strings (later zal readfiels automatisch opschuiven naar 2e rij)
            if(headers == null)
            {
                throw new InvalidDataException("Missing CSV headers.");
            }
            

            var columns = new Dictionary<string, int>();

            for (int i = 0; i < headers.Length; i++)
            {
                columns.Add(headers[i], i);//gewoon ff alles van headers in een dictionary zetten met kolomnummer dabij
            }

            // Read the plant data
            while (!parser.EndOfData)
            {
                var values = parser.ReadFields();//een rij inlezen

                if (values == null)
                    continue;

                var plant = new FloraPlant
                {
                    Id = int.Parse(values[columns["plant_id"]]),
                    ScientificName = values[columns["scientific_name"]],
                    CommonName = values[columns["common_name"]],
                    Family = values[columns["family"]],

                    LightRequirement = values[columns["light_requirement_level"]],
                    MinLux = int.Parse(values[columns["min_lux"]]),//int.parse om van string naar int om te zetten
                    MaxLux = int.Parse(values[columns["max_lux"]]),

                    WateringFrequencyDays = int.Parse(values[columns["watering_frequency_days"]]),

                    MinTemperature = int.Parse(values[columns["min_temp_celsius"]]),
                    MaxTemperature = int.Parse(values[columns["max_temp_celsius"]]),
                    IdealHumidity = int.Parse(values[columns["ideal_humidity_percent"]]),

                    IsToxicToDogs = ParseToxicity(values[columns["is_toxic_to_dogs"]]),
                    IsToxicToCats = ParseToxicity(values[columns["is_toxic_to_cats"]]),
                    ToxicityStatus = values[columns["toxicity_status"]],
                    ToxicitySymptoms = values[columns["toxicity_symptoms"]],

                    CareConfidence = values[columns["care_confidence"]],
                    ImageUrl = values[columns["image_url"]]
                };

                plants.Add(plant);// en opslaan
            }

            return plants;
        }

        private bool? ParseToxicity(string value)
        {
            return value switch
            {
                "1" => true,
                "0" => false,
                _ => null
            };
        }

        public IReadOnlyList<FloraPlant> GetPlants()
        {
            return plants;
        }
    }
}