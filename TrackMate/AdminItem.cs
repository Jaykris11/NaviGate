namespace TrackMate.Models
{
    public class AdminItem
    {
        public string Key { get; set; }          // Firebase ID (Required for updates)
        public string Type { get; set; }         // "GatePass", "AdmissionSlip", etc.
        public string Title { get; set; }        // e.g. "Gate Pass"
        public string Subtitle { get; set; }     // e.g. "Laptop, Camera"
        public string StudentEmail { get; set; } // e.g. "student@sti.edu"
        public string Status { get; set; }       // "Pending", "Approved", "Rejected"
        public DateTime Date { get; set; }       // Sorting date
    }
}