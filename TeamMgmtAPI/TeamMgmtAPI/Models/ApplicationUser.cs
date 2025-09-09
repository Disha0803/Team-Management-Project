using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }  // Optional additional property
                                           // Example: in User or ApplicationUser class
   

}
