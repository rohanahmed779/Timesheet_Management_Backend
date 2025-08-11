using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.ComponentModel.DataAnnotations;

namespace Timesheet_Management_System.Models.Entities
{
    public class HourType
    {
        [Key]
        public int HourType_ID { get; set; }
        public required string HourType_Name { get; set; }   
        public List<TSEntry> HourEntries { get; set; } =new ();
       
        
    }
}
