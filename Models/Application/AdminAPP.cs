using Timesheet_Management_System.Data;

namespace Timesheet_Management_System.Models.Application
{
    public class AdminAPP
    {
        DBtimesheet DB;
        public AdminAPP(DBtimesheet DB) 
        {
            this.DB = DB;   
        }
    }
}
