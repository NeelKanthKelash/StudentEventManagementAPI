namespace CCp.Models.Entities
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Venue { get; set; }
        public DateTime EventDate { get; set; }
        public string Description { get; set; }

        public ICollection<Registration> Registrations { get; set; }
        public ICollection<Feedback> Feedbacks { get; set; }
    }
}
