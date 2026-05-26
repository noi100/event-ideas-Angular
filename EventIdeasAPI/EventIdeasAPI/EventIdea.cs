namespace EventIdeasAPI
{
    public class EventIdea
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ActivityType { get; set; } = string.Empty;
        public string TargetAudience { get; set; } = string.Empty;
        public int Time { get; set; }
        public string Status { get; set; } = "ממתין לאישור";
    }
}