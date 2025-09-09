using System.ComponentModel.DataAnnotations;

namespace TeamMgmtAPI.Models.DTOs
{
    public class UpdateCoachDTO
    {
        [Required] public string UserName { get; set; } = default!;
        [Required][EmailAddress] public string Email { get; set; } = default!;
        public int? AssignGameId { get; set; }      // optional assign/unassign
    }
}
