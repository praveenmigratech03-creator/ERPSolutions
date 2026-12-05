// using System;

// namespace ERPSolutions.Models
// {
//     public class TransportSetup
//     {
//     }

//     public class Route
//     {
//         public int RouteId { get; set; }
//         public string RouteName { get; set; }
//     }

//  public class Vehicle
//     {
//         public int VehicleId { get; set; }

//         // Vehicle Details
//         public string VehicleNo { get; set; }
//         public string BusName { get; set; }
//         public string VehicleModel { get; set; }
//         public string YearModel { get; set; }
//         public string RegistrationNo { get; set; }
//         public int SeatingCapacity { get; set; }
//         public string VehicleType { get; set; } // Bus / Van

//         public IFormFile VehiclePhotoFile { get; set; }
//         public string VehiclePhotoPath { get; set; }

//         // Driver Details
//         public string DriverName { get; set; }
//         public string DriverLicence { get; set; }
//         public string DriverContact { get; set; }
//         public IFormFile DriverAadharFile { get; set; }
//         public string DriverAadharPath { get; set; }

//         // Helper Details
//         public string HelperName { get; set; }
//         public string HelperContact { get; set; }
//         public IFormFile HelperAadharFile { get; set; }
//         public string HelperAadharPath { get; set; }

//         // Documents
//         public IFormFile PollutionCertificateFile { get; set; }
//         public string PollutionCertificatePath { get; set; }
//         public DateTime? PollutionExpiryDate { get; set; }

//         public IFormFile FitnessCertificateFile { get; set; }
//         public string FitnessCertificatePath { get; set; }
//         public DateTime? FitnessExpiryDate { get; set; }

//         public IFormFile InsuranceCertificateFile { get; set; }
//         public string InsuranceCertificatePath { get; set; }
//         public DateTime? InsuranceExpiryDate { get; set; }
//     }
// }




using System;
using Microsoft.AspNetCore.Http;

namespace ERPSolutions.Models
{
    public class TransportSetup
    {
    }

    public class Route
    {
        public int RouteId { get; set; }
        public string RouteName { get; set; }
    }

    public class Vehicle
    {
        public int VehicleId { get; set; }

        // Vehicle Details
        public string VehicleNo { get; set; }
        public string BusName { get; set; }
        public string VehicleModel { get; set; }
        public string YearModel { get; set; }
        public string RegistrationNo { get; set; }
        public int SeatingCapacity { get; set; }
        public string VehicleType { get; set; } // Bus / Van

        public IFormFile VehiclePhotoFile { get; set; }
        public string VehiclePhotoPath { get; set; }

        // Driver Details
        public string DriverName { get; set; }
        public string DriverLicence { get; set; }
        public string DriverContact { get; set; }
        public IFormFile DriverAadharFile { get; set; }
        public string DriverAadharPath { get; set; }

        // Driver Licence upload (PNG/JPG/JPEG/PDF)
        public IFormFile DriverLicenceFile { get; set; }
        public string DriverLicenceDocPath { get; set; }

        // Draft workflow: vehicle saved as draft when documents are not proper
        public bool IsDraft { get; set; }
        public string DraftReason { get; set; }

        // Helper Details
        public string HelperName { get; set; }
        public string HelperContact { get; set; }
        public IFormFile HelperAadharFile { get; set; }
        public string HelperAadharPath { get; set; }

        // Documents
        public IFormFile PollutionCertificateFile { get; set; }
        public string PollutionCertificatePath { get; set; }
        public DateTime? PollutionExpiryDate { get; set; }

        public IFormFile FitnessCertificateFile { get; set; }
        public string FitnessCertificatePath { get; set; }
        public DateTime? FitnessExpiryDate { get; set; }

        public IFormFile InsuranceCertificateFile { get; set; }
        public string InsuranceCertificatePath { get; set; }
        public DateTime? InsuranceExpiryDate { get; set; }
    }

    public class TransportStop
    {
        public int StopId { get; set; }
        public string StopName { get; set; }
        public TimeSpan PickupTime { get; set; }
        public TimeSpan DropTime { get; set; }
        public string GOBAddress { get; set; }
        public int RouteId { get; set; }
        public string RouteName { get; set; }
    }

    public class VehicleDocument
    {
        public int VehicleDocumentId { get; set; }
        public int VehicleId { get; set; }
        public string VehicleNo { get; set; }
        public string BusName { get; set; }
        public int SchoolId { get; set; }

        // Metadata stored in the database
        public string DocumentType { get; set; }
        public string DocumentName { get; set; }
        public string FilePath { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        // Uploaded file (not persisted)
        public IFormFile File { get; set; }

        // Computed values for the UI
        public int DaysToExpiry { get; set; }
        public bool Notified { get; set; }
        public string ExpiryStatus { get; set; } // Valid / ExpiringSoon / Expired
    }
}