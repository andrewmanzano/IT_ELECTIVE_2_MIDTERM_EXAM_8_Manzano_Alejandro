namespace Manzano_Conference_Attendee_Monitoring_System.Models
{
    public static class Data
    {
        public static List<Account> Account = new List<Account>()
        {
            new Account { Id = 1, FirstName = "Andrew", LastName = "Manzano", Email = "andrwemanzano@mail.com", Username = "Drew", Password = "Dew" }
        };

        public static List<Attendee> Attendee = new List<Attendee>()
        {
            new Attendee {
                Id = 1,
                TicketNumber = "1800-24",
                FirstName = "Andrew",
                LastName = "Manzano",
                Organization = "Lyceum Alabang",
                ContactNumber = "09XX XXX XXXX",
                Email = "andrewmanzano@mail.com",
                EventName = "IT Summit",
                CheckInTime = DateTime.Now,
                Status = "Present",
                Notes = "Early attendee"
            }
        };
    }
}