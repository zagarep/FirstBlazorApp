using System.Collections.Generic;

namespace TicketTrackingSystem.Models
{
    public class DashboardViewModel
    {
        public int MyTicketsCount { get; set; }
        public int AssignedTicketsCount { get; set; }

        public List<Ticket> MyTickets { get; set; }
        public List<Ticket> AssignedTickets { get; set; }
    }
}
