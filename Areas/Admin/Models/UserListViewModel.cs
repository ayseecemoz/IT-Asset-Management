using Entities.Models;

namespace StoreApp.Areas.Admin.Models;

public class UserListViewModel
{
    public AppUser User { get; set; } = null!;

    public string Role { get; set; } = string.Empty;
}