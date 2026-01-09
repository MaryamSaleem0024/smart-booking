using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartSolution.Domain.Entities;

namespace Smartsolution.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Flight> Flights { get; set; }
        public DbSet<FlightTicket> FlightTickets { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers {  get; set; }
        public DbSet<Booking> Bookings { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); 
            modelBuilder.Entity<Flight>().HasData(
                new Flight
                {
                    Id = 1,
                    Catogary = "Domestic",
                    Airline = "PIA",
                    FlightNumber = "723",
                    FlightProvider = "Admin",
                    FromCity = "Lahore",
                    ToCity = "Islamabad",
                    Departure = DateTime.Parse("05/05/2024 ,12:00:00"),
                    Arrival = DateTime.Parse("06/05/2024 14:00:00"),
                    NumberOfAvailableTickets = 1,
                },
                new Flight
                {
                    Id = 2,
                    Catogary = "Domestic",
                    Airline = "SereneAir",
                    FlightNumber = "532",
                    FlightProvider = "Admin",
                    FromCity = "Lahore",
                    ToCity = "Peshawar",
                    Departure = DateTime.Parse("06/05/2024 17:00"),
                    Arrival = DateTime.Parse("06/05/2024 19:45"),
                    NumberOfAvailableTickets = 1,
                });

            modelBuilder.Entity<FlightTicket>().HasData(
                new FlightTicket
                {
                    Reference_Number = 1001,
                    FlightId = 1,
                    Description =  "This is Ticket",
                    TicketProvider = "Admin",
                    Price=10000,
                    CheckedBags = "1 Bag 20KG",
                    Meal = "Included",
                    Refundable = "No",
                    ImageUrl = "https://placehold.co/600*400",
                },
                new FlightTicket
                {
                    Reference_Number = 1002,
                    FlightId = 1,
                    Description = "This is Ticket",
                    TicketProvider = "Admin",
                    Price =20000,
                    CheckedBags = "1 Bag 30KG",
                    Meal = "Included",
                    Refundable = "No",
                    ImageUrl = "https://placehold.co/600*401",
                },
                new FlightTicket
                {
                    Reference_Number = 2001,
                    FlightId = 2,
                    Description = "This is Ticket",
                    TicketProvider = "Admin",
                    Price=15000,
                    CheckedBags = "2 Bag 20KG",
                    Meal = "Not Included",
                    Refundable = "No",
                    ImageUrl = "https://placehold.co/600*402",
                },
                new FlightTicket
                {
                    Reference_Number = 2002,
                    FlightId = 2,
                    Description = "This is Ticket",
                    TicketProvider = "Admin",
                    Price = 18000,
                    CheckedBags = "1 Bag 20KG",
                    Meal = "Included",
                    Refundable = "No",
                    ImageUrl = "https://placehold.co/600*403",
                },
                new FlightTicket
                {
                    Reference_Number = 2003,
                    FlightId = 2,
                    Description = "This is Ticket",
                    TicketProvider = "Admin",
                    Price = 15000,
                    CheckedBags = "Not Allowed",
                    Meal = "Included",
                    Refundable = "No",
                    ImageUrl = "https://placehold.co/600*404",
                },
                new FlightTicket
                {
                    Reference_Number = 2004,
                    FlightId = 2,
                    Description = "This is Ticket",
                    TicketProvider = "Admin",
                    Price = 25000,
                    CheckedBags = "1 Bag 30KG",
                    Meal = "Not Included",
                    Refundable = "Yes",
                    ImageUrl = "https://placehold.co/600*405",
                }
            );
        }
    }
}
