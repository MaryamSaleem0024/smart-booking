using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartSolution.Domain.Entities
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        [Required]
        [ForeignKey("Flight")]
        public int FlightId { get; set; }
        [ValidateNever]
        public Flight Flight { get; set; }

        [Required]
        [ForeignKey("FlightTicket")]
        public int TicketId { get; set; }
        [ValidateNever]
        public FlightTicket FlightTicket { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string CNIC_Passport { get; set; }
        [Required]
        public string Email { get; set; }
        public string? Phone { get; set; }
        [Required]
        public int TotalFare { get; set; }
        public string? Status { get; set; }
        [Required]
        public DateTime BookingDate { get; set; }
        [Required]
        public DateTime DepartureDT { get; set; }
        [Required]
        public DateTime ArrivalDT { get; set; }
        public bool IsPaymentSuccessful { get; set; }
        public DateTime PaymentDT { get; set; }
        public string? StripeSessionId { get; set; }
        public string? StripePaymentIntentId { get; set; }
        public DateTime ActualIssueBooking { get; set; }
        public DateTime ActualCompleteBooking { get; set; }
        public int TicketNumber { get; set; }
    }
}
