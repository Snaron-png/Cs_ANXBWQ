namespace Cs_ANXBWQ.Algorithms
{
    public static class GeoMath
    {
        private const double EarthRadiusKm = 6371.0;

        public static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
        {
            double phi1 = ToRadians(lat1);
            double phi2 = ToRadians(lat2);
            double dPhi = ToRadians(lat2 - lat1);
            double dLambda = ToRadians(lon2 - lon1);

            double a = Math.Pow(Math.Sin(dPhi / 2), 2) + Math.Cos(phi1) * Math.Cos(phi2) * Math.Pow(Math.Sin(dLambda / 2), 2);

            return 2 * EarthRadiusKm * Math.Asin(Math.Sqrt(a));
        }

        private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
    }
}
