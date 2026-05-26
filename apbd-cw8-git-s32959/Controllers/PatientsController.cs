using apbd_cw8_git_s32959.DTOs;
using apbd_cw8_git_s32959.Exceptions;
using apbd_cw8_git_s32959.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw8_git_s32959.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly IDbService _dbService;
        
        public PatientsController(IDbService dbService)
        {
            _dbService = dbService;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllPatients([FromQuery] string? search)
        {
            var result = await _dbService.GetAllPatients(search);
            if (result.Count() == 0)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost]
        [Route("{pesel}/bedassignments")]
        public async Task<IActionResult> AddBedAssignment([FromBody] AddBedAssignmentDto dto, string pesel)
        {
            try
            {
               await _dbService.AddBedAssignment(dto, pesel);
            }
            catch (NoBedsAvailableException e)
            {
                return NotFound(e.Message);
            }
            return Created();
        }
    }
}
