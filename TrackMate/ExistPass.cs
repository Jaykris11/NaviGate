using System;

namespace TrackMate.Models
{
    public class ExitPass
    {
        public string Key { get; set; }
        public string StudentEmail { get; set; }
        public string ReasonCategory { get; set; }
        public string PriorityLevel { get; set; }
        public string SpecificReason { get; set; }
        public string ExitMode { get; set; }

        // *** THIS MUST BE HERE FOR TEACHER TO SEE IT ***
        public string ImageUrl { get; set; }
        public bool HasImage => !string.IsNullOrEmpty(ImageUrl);

        public string Status { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime RequestDate { get; set; }
    }
}