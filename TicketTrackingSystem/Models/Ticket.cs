using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketTrackingSystem.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }

        // Foreign Key (nullable allowed)
        public int? CreatedBy { get; set; }
        public int? AssignedTo { get; set; }

        // Navigation properties
        [ForeignKey("CreatedBy")]
        public User CreatedByUser { get; set; }

        [ForeignKey("AssignedTo")]
        public User AssignedToUser { get; set; }

        public string Status { get; set; }

        public string Priority { get; set; }

        // New field for deadline
        public DateTime? DueDate { get; set; }
    }
}
