namespace MainApp.Models
{
    // lignes d'affichage des pages stats, pas des entités EF

    public record TechStatItem(
        int Rank,
        string Id,
        string UserName,
        int? Level,
        int InProgress,
        int Resolved,
        string AvgTime,
        string OnTime,
        int Escalated);

    public record AgedTicketItem(
        int Id,
        string Title,
        string Age,
        int Level,
        bool IsLate);

    public record ActivityItem(
        DateTime Date,
        int TicketId,
        string Text);
}
