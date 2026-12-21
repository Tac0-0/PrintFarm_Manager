using Microsoft.AspNetCore.Identity;

namespace Data_PrintFarm_Manager.Entities;

public class User : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public ICollection<PrintJob> PrintJobs { get; set; } = new List<PrintJob>();
}
