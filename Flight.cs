using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartSolution.Domain.Entities
{
    public class Flight
    {
        public int Id { get; set; }
        [AllowedValues("International","Umrah","Domestic")]
        public string Catogary { get; set; }
        public required string Airline { get; set; }
        public required string FlightNumber { get; set; }
        [AllowedValues("Admin","Agency alpha","Agency beta")]
        public required string FlightProvider { get; set; }
        [AllowedValues("Islamabad","Karachi","Lahore","DG Khan","Faisalabad","Gawadar","Multan",
            "Peshawar","Quetta","Rahim Yar Khan","Sialkot","Sukkur","Turbat","Skardu","Bannu",
            "Bahawalpur","Chilas","Chitral","DI Khan","Gilgit","Hyderabad","Jacobabad","Lahore",
            "Mangla","Muzafarabad","Rawalkot","Sibi","Zhob","Mansehra","Jeddah","Madinah","Dubai","Sharjah","Toronto")]
        public required string FromCity { get; set; }
        [AllowedValues("Islamabad","Karachi","Lahore","DG Khan","Faisalabad","Gawadar","Multan",
            "Peshawar","Quetta","Rahim Yar Khan","Sialkot","Sukkur","Turbat","Skardu","Bannu",
            "Bahawalpur","Chilas","Chitral","DI Khan","Gilgit","Hyderabad","Jacobabad","Lahore",
            "Mangla","Muzafarabad","Rawalkot","Sibi","Zhob","Mansehra","Jeddah", "Madinah", "Dubai", "Sharjah", "Toronto")]
        public required string ToCity { get; set; }
        public required DateTime Departure { get; set; }
        public required DateTime Arrival { get; set; }
        public TimeOnly Duration { get; set; }
        public int NumberOfAvailableTickets { get; set; }
        [NotMapped]
        public bool IsAvailable { get; set; }
    }
}


