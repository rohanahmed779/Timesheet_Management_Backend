using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Timesheet_Management_System.Data;
using Timesheet_Management_System.DTO;
using Timesheet_Management_System.Models.Entities;

namespace Timesheet_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimesheetController : ControllerBase
    {
        public UserManager<ApplicationUser> usermanager;
       public DBtimesheet db;

        public TimesheetController(UserManager<ApplicationUser> usermanager, DBtimesheet db)
        {
            this.usermanager = usermanager;
            this.db = db;
        }



        [HttpPost]
        [Authorize(Roles = "Freelancer")]
        public async Task<IActionResult> PostTimesheet(TSdto dto)
        {
            var user = await usermanager.GetUserAsync(User);

            var existingSheet = await db.Timesheets
                .Include(t => t.Entries)
                .FirstOrDefaultAsync(t => t.FreelancerId == user.Id && t.Date == dto.Date);

            if (existingSheet != null)
            {
                foreach (var e in dto.Entries)
                {
                    existingSheet.Entries.Add(new TSEntry
                    {
                        Client_ID = e.Client_ID,
                        HourType_ID = e.HourType_ID,
                        HoursWorked = e.HoursWorked
                    });
                }

                existingSheet.Total_Hours = existingSheet.Entries.Sum(e => e.HoursWorked);
                await db.SaveChangesAsync();
                return Ok("Timesheet updated with new entries for existing date.");
            }

            var timesheet = new Timesheet
            {
                Date = dto.Date,
                Comments = dto.Comments,
                Total_Hours = dto.Entries.Sum(e => e.HoursWorked),
                FreelancerId = user.Id,
                Freelancer = user,
                Entries = dto.Entries.Select(e => new TSEntry
                {
                    Client_ID = e.Client_ID,
                    HourType_ID = e.HourType_ID,
                    HoursWorked = e.HoursWorked
                }).ToList()
            };

            db.Timesheets.Add(timesheet);
            await db.SaveChangesAsync();
            return Ok("Timesheet Created!");
        }


        [HttpGet]
        [Authorize(Roles = "Freelancer")]
        public async Task<IActionResult> GetTimesheet()
        {
            var user = await usermanager.GetUserAsync(User);
            var sheets = await db.Timesheets
                .Include(t => t.Entries)
                    .ThenInclude(e => e.Client_Nav)
                .Include(t => t.Entries)
                    .ThenInclude(e => e.HourType_Nav)
                .Where(t => t.FreelancerId == user.Id)
                .ToListAsync();

            var result = sheets.Select(t => new TSFullDTO
            {
                Timesheet_ID = t.Timesheet_ID,
                Date = t.Date,
                Total_Hours = t.Total_Hours,
                Comments = t.Comments,
                FreelancerId = t.FreelancerId,
                FreelancerName = t.Freelancer.Name,
                Entries = t.Entries.Select(e => new TSentryFullDTO
                {
                    TimesheetEntry_ID=e.TimesheetEntry_ID,
                    Client_ID = e.Client_ID,
                    Client_Name = e.Client_Nav.Client_Name,
                    HourType_ID = e.HourType_ID,
                    HourType_Name = e.HourType_Nav.HourType_Name,
                    HoursWorked = e.HoursWorked
                }).ToList()
            }).ToList();

            return Ok(result);
        }




        [HttpPut]
        [Authorize(Roles = "Freelancer")]
        public async Task<IActionResult> UpdateTimesheet(TSdto dto)
        {
            var user = await usermanager.GetUserAsync(User);

            var existingSheet = await db.Timesheets
                .Include(t => t.Entries)
                .FirstOrDefaultAsync(t => t.FreelancerId == user.Id && t.Date == dto.Date);

            if (existingSheet == null)
            {
                return NotFound("No timesheet found for the given date to update.");
            }

           
            existingSheet.Entries.Clear();

            foreach (var e in dto.Entries)
            {
                existingSheet.Entries.Add(new TSEntry
                {
                    Client_ID = e.Client_ID,
                    HourType_ID = e.HourType_ID,
                    HoursWorked = e.HoursWorked
                });
            }

            existingSheet.Comments = dto.Comments;  

            existingSheet.Total_Hours = existingSheet.Entries.Sum(e => e.HoursWorked);

            await db.SaveChangesAsync();

            return Ok("Timesheet updated successfully.");
        }



        [HttpGet("Summary")]
        [Authorize(Roles = "Freelancer")]
        public async Task<IActionResult> GetMonthlySummary(int year, int month)
        {
            var user = await usermanager.GetUserAsync(User);

            var entries = await db.TSEntries
                .Include(e => e.Timesheet_Nav)
                .Include(e => e.HourType_Nav)
                .Where(e => e.Timesheet_Nav.FreelancerId == user.Id &&
                            e.Timesheet_Nav.Date.Year == year &&
                            e.Timesheet_Nav.Date.Month == month)
                .ToListAsync();

            var summary = new
            {
                TotalHours = entries.Sum(e => e.HoursWorked),
                TotalRegularHours = entries.Where(e => e.HourType_Nav.HourType_Name == "Regular").Sum(e => e.HoursWorked),
                TotalOvertimeHours = entries.Where(e => e.HourType_Nav.HourType_Name == "Overtime").Sum(e => e.HoursWorked)
            };

            return Ok(summary);
        }





    }
}
