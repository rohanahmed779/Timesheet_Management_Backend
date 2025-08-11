namespace Timesheet_Management_System.DTO
{
    public class TSdto
    {
        
            public DateOnly Date { get; set; }
        public required int Total_Hours { get; set; }

        public string? Comments { get; set; }

            public List<TSentryDTO> Entries { get; set; } = new();
        

    }
}
