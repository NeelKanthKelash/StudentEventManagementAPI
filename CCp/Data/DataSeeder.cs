using CCp.Models.Entities;

namespace CCp.Data
{
    public static class DataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.Students.Any())
            {
                context.Students.AddRange(
                    new Student { Name = "Alice", Email = "alice@example.com" },
                    new Student { Name = "Bob", Email = "bob@example.com" }
                );
            }

            if (!context.Events.Any())
            {
                context.Events.AddRange(
                    new Event { Name = "Coding Workshop", Venue = "Room A", EventDate = DateTime.Now.AddDays(2), Description = "Learn C# basics" },
                    new Event { Name = "Math Competition", Venue = "Auditorium", EventDate = DateTime.Now.AddDays(5), Description = "Fun math contest" }
                );
            }

            context.SaveChanges();
        }
    }
}
