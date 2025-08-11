using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Timesheet_Management_System.Data;
using Timesheet_Management_System.DTO;
using Timesheet_Management_System.Models.Entities;

namespace Timesheet_Management_System.Models.Application
{
    public class FreelanceAPP
    {
        private readonly UserManager<ApplicationUser> usermanager;

        public FreelanceAPP(UserManager<ApplicationUser> userManager)
        {
            this.usermanager = userManager;
        }

        public async Task<IActionResult> AddFreelancers(UserDTO dto)
        {
            var freelancer = new ApplicationUser
            {
                UserName = dto.Email,
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.Contact
            };

            var result = await usermanager.CreateAsync(freelancer, dto.Password);

            if (!result.Succeeded)
                return new BadRequestObjectResult(result.Errors);

            await usermanager.AddToRoleAsync(freelancer, "Freelancer");

            return new OkObjectResult("Freelancer Created Successfully.");
        }

        public async Task<IActionResult> UpdateFreelancers(string id, UserDTO dto)
        {
            var freelancer = await usermanager.FindByIdAsync(id);
            if (freelancer == null)
                return new NotFoundObjectResult("Freelancer not found.");

            freelancer.Name = dto.Name;
            freelancer.Email = dto.Email;
            freelancer.UserName = dto.Email;
            freelancer.PhoneNumber = dto.Contact;

            var result = await usermanager.UpdateAsync(freelancer);

            return new OkObjectResult("Freelancer Updated.");
        }

        public async Task<IActionResult> GetFreelancers()
        {
            var allUsers = await usermanager.Users.ToListAsync();
            var freelancers = new List<ApplicationUser>();

            foreach (var user in allUsers)
            {
                if (await usermanager.IsInRoleAsync(user, "Freelancer"))
                    freelancers.Add(user);
            }

            return new OkObjectResult(freelancers);
        }

        public async Task<IActionResult> DeleteFreelancers(string Id)
        {
            var freelancer = await usermanager.FindByIdAsync(Id);

            if (freelancer == null)
                return new NotFoundObjectResult("Freelancer not found.");

            var result = await usermanager.DeleteAsync(freelancer);
            return new OkObjectResult("Freelancer Deleted.");
        }
    }
}
