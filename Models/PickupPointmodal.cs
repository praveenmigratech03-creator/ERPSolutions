// ============================================================
// Add this class inside namespace ERPSolutions.Models
// (paste into your existing Models file, e.g. TransportSetup.cs)
// ============================================================

using System;

namespace ERPSolutions.Models
{
    public class PickupPoint
    {
        public int PickupPointId { get; set; }
        public int RouteId { get; set; }
        public string RouteName { get; set; }
        public string PickupPointName { get; set; }
        public int VehicleId { get; set; }
        public string VehicleName { get; set; }
        public decimal Distance { get; set; }
        public decimal TransportFees { get; set; }
        // Address is geocoded by OpenStreetMap Nominatim; the coordinates are
        // kept so the OSRM driving distance does not geocode the same place twice.
        public string Address { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public TimeSpan PickupTime { get; set; }
        public string DropTime { get; set; }
    }

    public class PickupPointFee
    {
        public int PickupPointFeeId { get; set; }
        public int PickupPointId { get; set; }
        public int SchoolId { get; set; }
        public int FeeMonth { get; set; } // 1 = January ... 12 = December
        public decimal TransportFees { get; set; }
    }

    // Transport -> Per Km Charges: the rate an admin sets for the school.
    // Pickup Point Master uses it as: Transport Fees = Distance (Km) * RatePerKm.
    public class TransportKmRate
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public decimal RatePerKm { get; set; }
        public string EnteredBy { get; set; }
        public string ModifyBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
