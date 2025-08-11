using System.ComponentModel.DataAnnotations;

namespace Timesheet_Management_System.Models.Entities
{
    public class Client
    {
        [Key] 
        public int Client_ID { get; set; }
        public string Client_Name { get; set; }
        public List<TSEntry> ClientEntries { get; set; } = new();

       
    }
}
