using Microsoft.AspNetCore.Identity;

namespace Timesheet_Management_System.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public required string Name { get; set; }
        public string RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        public List<Timesheet>? CreateTS { get; set; } = new(); //For freelancer to create timesheet
    }
}
