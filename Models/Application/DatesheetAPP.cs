using Timesheet_Management_System.Data;
using Timesheet_Management_System.Models.Entities;

namespace Timesheet_Management_System.Models.Application
{
    public class DatesheetAPP
    {
        DBtimesheet DB;
        public DatesheetAPP(DBtimesheet DB)
        {
            this.DB = DB;
        }
        public void PostDatesheet()
        {

        }
        public List<Timesheet> GetDatesheet()
        {
            return null;

        }
        public void UpdateDatesheet()
        {


        }
    }
}
