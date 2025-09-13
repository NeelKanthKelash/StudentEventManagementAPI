namespace CCp.Models.Entities
{
    public class Feedback
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; }

        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime SubmittedAt { get; set; }
    }
}
