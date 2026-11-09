namespace MainApp.Models
{
    /// <summary>
    /// Une ligne du tableau des employés (vue admin). Juste du display, pas une entité EF.
    /// </summary>
    public record EmployeeListItem(
        string Id,
        string UserName,
        string Email,
        string RoleName,
        string DistrictsText);
}
