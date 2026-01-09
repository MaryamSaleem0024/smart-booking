using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartSolution.Domain.Entities
{
    public class FlightTicket
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Reference_Number { get; set; }
        [ForeignKey("Flight")]
        public int FlightId { get; set; }
        [ValidateNever]
        public Flight Flight { get; set; }
        public string? Description { get; set; }
        public string TicketProvider { get; set; }
        public int Price { get; set; }
        public string CheckedBags { get; set; }
        public string Meal { get; set; }
        public string Refundable { get; set; }
        
        [NotMapped]
        public IFormFile? Image { get; set; }
        [Display(Name="Image Url")]
        public string? ImageUrl  { get; set; }
    }
}
