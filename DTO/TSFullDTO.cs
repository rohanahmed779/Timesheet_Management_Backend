namespace Timesheet_Management_System.DTO
{
    public class TSFullDTO
    {
        
            public int Timesheet_ID { get; set; }
            public DateOnly Date { get; set; }
            public int Total_Hours { get; set; }
            public string? Comments { get; set; }

            public string FreelancerId { get; set; }
            public string FreelancerName { get; set; }

         
            public List<TSentryFullDTO> Entries { get; set; } 
        

    }
}
