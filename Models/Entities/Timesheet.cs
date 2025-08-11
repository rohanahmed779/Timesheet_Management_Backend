using System.ComponentModel.DataAnnotations;

namespace Timesheet_Management_System.Models.Entities
{
    public class Timesheet
    {
        [Key]
        public int Timesheet_ID { get; set; }

        public required DateOnly Date { get; set; }
        public required int Total_Hours { get; set; }
        public string? Comments { get; set; }
        public required string FreelancerId { get; set; }
        public required ApplicationUser Freelancer { get; set; }
        public List<TSEntry> Entries { get; set; } = new();
       




    }
}
