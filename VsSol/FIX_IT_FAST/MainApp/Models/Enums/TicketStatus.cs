using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models.Enums
{
    public enum TicketStatus
    {
        OPEN,
        IN_PROGRESS,
        RESOLVED,
        CLOSED
    }

    public static class TicketStatusExtensions
    {
        public static string String(this TicketStatus status)
        {
            return status switch
            {
                TicketStatus.OPEN => "Ouvert",
                TicketStatus.IN_PROGRESS => "En cours",
                TicketStatus.RESOLVED => "Résolu",
                TicketStatus.CLOSED => "Fermé",
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
            };
        }

        public static string ToColor(this TicketStatus status)
        {
            return status switch
            {
                TicketStatus.OPEN => "#DC2626",
                TicketStatus.IN_PROGRESS => "#D97706",
                TicketStatus.RESOLVED => "#16A34A",
                TicketStatus.CLOSED => "#64748B",
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
            };
        }


    }

}
