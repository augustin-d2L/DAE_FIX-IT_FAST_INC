using MainApp.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MainApp.Models
{
    public class Ticket: IDisposable
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public int Level { get; set; }
        public bool IsEdited { get; set; }


        public int ClientId { get; set; }
        public Client Client { get; set; }

        public TicketStatus TicketStatus { get; set; } = TicketStatus.OPEN;
        public int TicketUrgencyId { get; set; }
        public TicketUrgency TicketUrgency { get; set; }

        public int DistrictId { get; set; }
        public District District { get; set; }

        public string? AssignedToId { get; set; }
        public User? AssignedTo { get; set; }

        public List<Comment> Comments { get; set; } = new List<Comment>();
        public List<TicketHistory> Histories { get; set; } = new();
        public List<TicketImage> Images { get; set; } = new();
        public string? CreatedById { get; set; }
        public User? CreatedBy { get; set; }

        public TicketReferee? TicketReferee { get; set; }
        public List<TicketRelated> TicketRelated { get; set; } = new List<TicketRelated>();

        [NotMapped]
        private bool _disposed = true;

        public static Ticket DeepCopy(Ticket ticket)
        {
            Ticket newTicket = new Ticket();

            newTicket.Id = ticket.Id;
            newTicket.Title = ticket.Title;
            newTicket.Description = ticket.Description;
            newTicket.CreatedAt = ticket.CreatedAt;
            newTicket.UpdatedAt = ticket.UpdatedAt;
            newTicket.Level = ticket.Level;
            newTicket.IsEdited = ticket.IsEdited;

            newTicket.ClientId = ticket.ClientId;
            newTicket.TicketStatus = ticket.TicketStatus;
            newTicket.TicketUrgencyId = ticket.TicketUrgencyId;
            newTicket.DistrictId = ticket.DistrictId;
            newTicket.AssignedToId = ticket.AssignedToId;
            newTicket.CreatedById = ticket.CreatedById;

            newTicket.Client = new Client()
            {
                Id = ticket.Client.Id,
                Name = ticket.Client.Name,
                Email = ticket.Client.Email,
                CompanyId = ticket.Client.CompanyId

            };

            newTicket.TicketUrgency = new TicketUrgency()
            {
                Id = ticket.TicketUrgency.Id,
                Name = ticket.TicketUrgency.Name,
                Priority = ticket.TicketUrgency.Priority
            };

            newTicket.District = new District()
            {
                Id = ticket.District.Id,
                Name = ticket.District.Name
            };

            if (ticket.AssignedTo != null)
            {
                newTicket.AssignedTo = new User()
                {
                    Id = ticket.AssignedTo.Id,
                    UserName = ticket.AssignedTo.UserName,
                    Email = ticket.AssignedTo.Email,
                    IsAdmin = ticket.AssignedTo.IsAdmin,
                    RoleId = ticket.AssignedTo.RoleId
                };
            }

            newTicket.CreatedBy = new User()
            {
                IsAdmin = ticket.CreatedBy.IsAdmin,
                RoleId = ticket.CreatedBy?.RoleId
            };

            foreach (Comment comment in ticket.Comments)
            {
                newTicket.Comments.Add(comment);
            }

            return newTicket;
        }

        public void Dispose()
        {
            if( !_disposed)
            {
                _disposed = true;
                GC.SuppressFinalize(this);
            }
        }
    }
}
