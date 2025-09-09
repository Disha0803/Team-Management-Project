namespace TeamMgmtAPI.Models.DTOs
{
    public class CreateGameDTO
    {
        public string Name { get; set; } = string.Empty;
        public string? CoachId { get; set; }
    }
}
