using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieBackend.Data;
using MovieBackend.DTOs;
using MovieBackend.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MovieBackend.Controllers
{
    [ApiController]
    [Route("api/search")]
    public class SearchController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SearchController(AppDbContext context)
        {
            _context = context;
        }

        // Search movies by title
        [HttpGet("movies")]
        public async Task<IActionResult> SearchMovies([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search query cannot be empty.");
            }

            var movies = await _context.Titles
                .Where(t => t.PrimaryTitle.Contains(query) || t.OriginalTitle.Contains(query))
                .Take(10) // Limiting to top 10 results for simplicity
                .Select(t => new MovieDto
                {
                    TitleId = t.TitleId,
                    PrimaryTitle = t.PrimaryTitle,
                    OriginalTitle = t.OriginalTitle,
                    TitleTypeId = t.TitleTypeId,
                    IsAdult = t.IsAdult,
                    Url = $"/api/movies/{t.TitleId}"  // URL for each movie
                })
                .ToListAsync();

            return Ok(movies);
        }

        // Search persons by name
        [HttpGet("persons")]
        public async Task<IActionResult> SearchPersons([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search query cannot be empty.");
            }

            var persons = await _context.Persons
                .Where(p => p.PersonId.Contains(query)) // Search by PersonId for simplicity
                .Take(10)  // Limiting to top 10 results for simplicity
                .Select(p => new
                {
                    p.PersonId,
                    Url = $"/api/persons/{p.PersonId}"  // URL for each person
                })
                .ToListAsync();

            return Ok(persons);
        }

        // Search both movies and persons by a unified query
        [HttpGet("all")]
        public async Task<IActionResult> SearchAll([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search query cannot be empty.");
            }

            // Search for Movies
            var movies = await _context.Titles
                .Where(t => t.PrimaryTitle.Contains(query) || t.OriginalTitle.Contains(query))
                .Take(10)
                .Select(t => new MovieDto
                {
                    TitleId = t.TitleId,
                    PrimaryTitle = t.PrimaryTitle,
                    OriginalTitle = t.OriginalTitle,
                    TitleTypeId = t.TitleTypeId,
                    IsAdult = t.IsAdult,
                    Url = $"/api/movies/{t.TitleId}"
                })
                .ToListAsync();

            // Search for Persons
            var persons = await _context.Persons
                .Where(p => p.PersonId.Contains(query)) // Search by PersonId for simplicity
                .Take(10)
                .Select(p => new
                {
                    p.PersonId,
                    Url = $"/api/persons/{p.PersonId}"
                })
                .ToListAsync();

            // Combine results into one response
            var result = new
            {
                Movies = movies,
                Persons = persons
            };

            return Ok(result);
        }
    }
}