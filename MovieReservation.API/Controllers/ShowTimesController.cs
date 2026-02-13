using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieReservation.Application.DTOs.ShowTime;
using MovieReservation.Application.Interfaces.Services;

namespace MovieReservation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShowTimesController : ControllerBase
    {
        private readonly IShowTimeService _showTimeService;

        public ShowTimesController(IShowTimeService showTimeService)
        {
            _showTimeService = showTimeService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetShowTimeById(int id)
        {
            var result = await _showTimeService.GetShowTimeByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetShowTimeDetails(int id)
        {
            var result = await _showTimeService.GetShowTimeDetailsAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpGet("movie/{movieId}")]
        public async Task<IActionResult> GetShowTimesByMovie(int movieId)
        {
            var result = await _showTimeService.GetShowTimesByMovieAsync(movieId);
            return Ok(result);
        }

        [HttpGet("date")]
        public async Task<IActionResult> GetShowTimesByDate([FromQuery] DateTime date)
        {
            var result = await _showTimeService.GetShowTimesByDateAsync(date);
            return Ok(result);
        }

        [HttpGet("movie/{movieId}/date")]
        public async Task<IActionResult> GetShowTimesByMovieAndDate(int movieId, [FromQuery] DateTime date)
        {
            var result = await _showTimeService.GetShowTimesByMovieAndDateAsync(movieId, date);
            return Ok(result);
        }

        [HttpGet("{id}/seats")]
        public async Task<IActionResult> GetAvailableSeats(int id)
        {
            var result = await _showTimeService.GetAvailableSeatsAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        public async Task<IActionResult> CreateShowTime([FromBody] CreateShowTimeDto createShowTimeDto)
        {
            var result = await _showTimeService.CreateShowTimeAsync(createShowTimeDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return CreatedAtAction(nameof(GetShowTimeById), new { id = result.Data!.Id }, result);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShowTime(int id, [FromBody] UpdateShowTimeDto updateShowTimeDto)
        {
            var result = await _showTimeService.UpdateShowTimeAsync(id, updateShowTimeDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShowTime(int id)
        {
            var result = await _showTimeService.DeleteShowTimeAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
    }
}
