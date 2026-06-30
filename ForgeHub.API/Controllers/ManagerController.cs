using ForgeHub.Application.DTO;
using ForgeHub.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ForgeHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManagerController : ControllerBase
    {
        IManagerRepo repo;
        public ManagerController(IManagerRepo repo) {
            this.repo = repo;
        
        }

        [HttpPost("Addman")]
        public IActionResult AddManager(ManagerDTO dto)
        {
            repo.AddManager(dto);
            return Ok("Added Sucess");
        }

        [HttpGet("FetchMan")]
        public IActionResult FetchManager()
        {

            var data = repo.FetchManager();
            return Ok(data);
        }

        [HttpPut("updatet")]
        public IActionResult updateManager(ManagerDTO dto)
        {
            repo.UpdateManager(dto);
            return Ok("Update");

        }
    }
}
