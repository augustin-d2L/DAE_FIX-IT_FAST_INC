namespace MainApp.Models
{
    /// <summary>
    /// Represents an employee row in the administration view.
    /// </summary>
    public record EmployeeListItem(
        string Id,
        string UserName,
        string Email,
        string RoleName,
        string DistrictsText,
        bool IsAdmin = false);
}