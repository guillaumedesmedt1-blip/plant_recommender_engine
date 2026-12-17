using System;
using PlantRecommender.Models;

namespace PlantRecommender.Services
{
    public static class SimilarityService
    {
        public static double CosineSimilarity(double[] a, double[] b)
        {
            if (a.Length != b.Length)
            {
                throw new ArgumentException("Vectors must have the same length.");
            }

            double dotProduct = 0;
            double normA = 0;
            double normB = 0;

            for (int i = 0; i < a.Length; i++)
            {
                dotProduct += a[i] * b[i];

                normA += a[i] * a[i];
                normB += b[i] * b[i];
            }

            normA = Math.Sqrt(normA);
            normB = Math.Sqrt(normB);

            if (normA == 0 || normB == 0)
            {
                return 0;
            }
            return dotProduct / (normA * normB);
        }
    }
}