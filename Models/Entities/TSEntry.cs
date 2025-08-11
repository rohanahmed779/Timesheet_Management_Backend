using System.ComponentModel.DataAnnotations;

namespace Timesheet_Management_System.Models.Entities
{
    public class TSEntry
    {

        [Key]
            public int TimesheetEntry_ID { get; set; }

            public int Timesheet_ID { get; set; }         
            public Timesheet Timesheet_Nav { get; set; }      

            public int Client_ID { get; set; }           
            public Client Client_Nav { get; set; }

            public int HourType_ID { get; set; }         
            public HourType HourType_Nav { get; set; }

            public int HoursWorked { get; set; }          
        

    }
}
