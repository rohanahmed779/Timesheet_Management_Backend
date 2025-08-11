using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Timesheet_Management_System.DTO;
using Timesheet_Management_System.Models.Application;
using Timesheet_Management_System.Models.Entities;

namespace Timesheet_Management_System.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class FreelancerContoller : ControllerBase
    {
        private readonly FreelanceAPP FreelanceApp;

        public FreelancerContoller(FreelanceAPP FreelanceApp)
        {
            this.FreelanceApp = FreelanceApp;
        }

        [HttpPost]
        public async Task<IActionResult> Post(UserDTO dto)
        {
            return await FreelanceApp.AddFreelancers(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, UserDTO dto)
        {
            return await FreelanceApp.UpdateFreelancers(id, dto);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await FreelanceApp.GetFreelancers();
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(string Id)
        {
            return await FreelanceApp.DeleteFreelancers(Id);
        }
    }
}