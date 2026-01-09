namespace TrackMate.Models
{
    public class GatePass : RequestBase
    {
        // Added these to match your new form requirements
        public string ItemsToBring { get; set; }
        public DateTime DateNeeded { get; set; }

        // Mapped "Reason" from the form to "Purpose" here
        public string Purpose { get; set; }

        // Optional: Keep this if you want to track return time
        public TimeSpan ExpectedReturnTime { get; set; }
    }
}