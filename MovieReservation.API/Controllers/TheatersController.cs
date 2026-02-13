using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieReservation.Application.DTOs.Theater;
using MovieReservation.Application.Interfaces.Services;

namespace MovieReservation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TheatersController : ControllerBase
    {
        private readonly ITheaterService _theaterService;

        public TheatersController(ITheaterService theaterService)
        {
            _theaterService = theaterService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTheaters()
        {
            var result = await _theaterService.GetAllTheatersAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTheaterById(int id)
        {
            var result = await _theaterService.GetTheaterByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetTheaterDetails(int id)
        {
            var result = await _theaterService.GetTheaterDetailsAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpGet("city/{city}")]
        public async Task<IActionResult> GetTheatersByCity(string city)
        {
            var result = await _theaterService.GetTheatersByCityAsync(city);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        public async Task<IActionResult> CreateTheater([FromBody] CreateTheaterDto createTheaterDto)
        {
            var result = await _theaterService.CreateTheaterAsync(createTheaterDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return CreatedAtAction(nameof(GetTheaterById), new { id = result.Data!.Id }, result);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTheater(int id, [FromBody] UpdateTheaterDto updateTheaterDto)
        {
            var result = await _theaterService.UpdateTheaterAsync(id, updateTheaterDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTheater(int id)
        {
            var result = await _theaterService.DeleteTheaterAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
    }
}
