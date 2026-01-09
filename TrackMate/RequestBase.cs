using Newtonsoft.Json; // You might need to install Newtonsoft.Json if not present, or just omit the attribute if using System.Text.Json

namespace TrackMate.Models
{
    public class RequestBase
    {
        // This holds the Firebase ID (e.g., "-Ngd76s...")
        // We will fill this automatically in the Service
        [JsonIgnore]
        public string Key { get; set; }

        public string StudentEmail { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";
        public string PriorityLevel { get; set; } = "Normal";
    }
}