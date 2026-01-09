using System;

namespace TrackMate.Models
{
    public class AdmissionSlip
    {
        public string Key { get; set; }
        public string StudentEmail { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? DateOfEntry { get; set; }

        // *** THIS MUST BE HERE ***
        public string ImageUrl { get; set; }
        public bool HasImage => !string.IsNullOrEmpty(ImageUrl);
    }
}