using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ERPSolutions.Services
{
    /// <summary>
    /// Free distance calculation for the Transport module.
    ///
    ///  - Address -> latitude/longitude: OpenStreetMap Nominatim
    ///    (https://nominatim.org/) - no API key, fair-use policy.
    ///  - Driving distance: OSRM public demo server
    ///    (https://project-osrm.org/) - no API key, fair-use policy.
    ///
    /// Both calls are only made when an administrator clicks "Calculate", so the
    /// public services are never hammered by page loads or background jobs.
    /// The providers can be replaced here without touching the controllers.
    /// </summary>
    public static class TransportDistanceService
    {
        private const string UserAgent = "ERPSolutions-SchoolERP/1.0 (transport distance)";

        private static readonly HttpClient Client = CreateClient();

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            return client;
        }

        public sealed class GeoPoint
        {
            public double Latitude { get; set; }
            public double Longitude { get; set; }
            public string DisplayName { get; set; } = string.Empty;
        }

        /// <summary>Finds the best matching place for an address.</summary>
        public static async Task<GeoPoint> GeocodeAsync(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Please enter an address to locate.");

            string url = "https://nominatim.openstreetmap.org/search?format=json&limit=1&addressdetails=0&q="
                         + Uri.EscapeDataString(address.Trim());

            using var response = await Client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException("The address lookup service is not reachable right now. Please try again.");

            string body = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);
            JsonElement root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
                throw new InvalidOperationException("This address could not be found. Please add the city / locality and try again.");

            JsonElement first = root[0];
            return new GeoPoint
            {
                Latitude = double.Parse(first.GetProperty("lat").GetString() ?? "0", CultureInfo.InvariantCulture),
                Longitude = double.Parse(first.GetProperty("lon").GetString() ?? "0", CultureInfo.InvariantCulture),
                DisplayName = first.TryGetProperty("display_name", out var display) ? (display.GetString() ?? address.Trim()) : address.Trim()
            };
        }

        /// <summary>Driving distance in kilometers between two coordinates (OSRM).</summary>
        public static async Task<double> DrivingDistanceKmAsync(double fromLat, double fromLon, double toLat, double toLon)
        {
            string url = string.Format(
                CultureInfo.InvariantCulture,
                "https://router.project-osrm.org/route/v1/driving/{0},{1};{2},{3}?overview=false",
                fromLon, fromLat, toLon, toLat);

            using var response = await Client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException("The distance service is not reachable right now. Please try again.");

            string body = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);
            JsonElement root = doc.RootElement;

            if (!root.TryGetProperty("code", out var code) || code.GetString() != "Ok")
                throw new InvalidOperationException("A driving route between the school and this pickup point could not be found.");

            if (!root.TryGetProperty("routes", out var routes) || routes.GetArrayLength() == 0)
                throw new InvalidOperationException("A driving route between the school and this pickup point could not be found.");

            double meters = routes[0].GetProperty("distance").GetDouble();
            return Math.Round(meters / 1000.0, 2);
        }
    }
}
