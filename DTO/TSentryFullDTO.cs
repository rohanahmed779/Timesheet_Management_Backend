using System.ComponentModel.DataAnnotations;

namespace Timesheet_Management_System.DTO
{
    public class TSentryFullDTO
    {

        [Key]
        public int TimesheetEntry_ID { get; set; }

            public int Client_ID { get; set; }
            public string Client_Name { get; set; }

            public int HourType_ID { get; set; }
            public string HourType_Name { get; set; }

            public int HoursWorked { get; set; }
        

    }
}
