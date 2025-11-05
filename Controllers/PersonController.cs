using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieBackend.Data;
using MovieBackend.DTOs;

namespace MovieBackend.Controllers
{
    [ApiController]
    [Route("api/persons")]
    public class PersonController : ControllerBase
    {
        private readonly AppDbContext _context;


        public PersonController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTitles()
        {
            // Call the database function using FromSqlRaw
            var persons = await _context.Persons.Take(10).ToListAsync();

            // var result = titles.Select(t => new MovieDto
            // {
            //     Title = t.PrimaryTitle,

            // }).ToList();

            return Ok(persons);
        }

        [HttpGet("{id}")]
         public async Task<IActionResult> GetTitleById(string id)
        {
            // Call the database function using FromSqlRaw
            var person = await _context.Persons.FirstOrDefaultAsync(x => x.PersonId == id);

            if(person == null)
            {
                return NotFound();
            }

            // var result = titles.Select(t => new MovieDto
            // {
            //     Title = t.PrimaryTitle,

            // }).ToList();

            return Ok(person);
        }
    }
}

//         [HttpGet]
//         public async Task<IActionResult> GetMovies([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
//         {
//             var totalMovies = await _context.Movies.CountAsync();

//             var movies = await _context.Movies
//                 .OrderBy(m => m.title_id) 
//                 .Skip((page - 1) * pageSize)
//                 .Take(pageSize)
//                 .Select(m => new MovieDto 
//                 {
//                     Title = m.primary_title,
//                     Url = $"/api/movies/{m.title_id}"
//                 })
//                 .ToListAsync();
            
//             return Ok(new 
//             {
//                 Page = page,
//                 PageSize = pageSize,
//                 TotalPages = (int)Math.Ceiling(totalMovies / (double)pageSize),
//                 TotalMovies = totalMovies,
//                 Data = movies
//             });
//         }

//         [HttpGet("{id}")]
//         public async Task<IActionResult> GetMovie(string id)
//         {
//             var movie = await _context.Movies
//                 .FirstOrDefaultAsync(m => m.title_id == id);

//             if (movie == null)
//             {
//                 return NotFound();
//             }

//             var genres = await _context.TitleGenres
//                 .Where(tg => tg.title_id == id)
//                 .Join(_context.Genres,
//                     tg => tg.genre_id,
//                     g => g.genre_id,
//                     (tg, g) => g.genre_id)
//                 .ToListAsync();

//             var cast = await _context.Castings
//                 .Where(c => c.title_id == id)
//                 .Join(_context.Actors,
//                     c => c.person_id,
//                     a => a.person_id,
//                     (c, a) => new ActorDto // Map to the ActorDto
//                     {
//                         Name = a.name,
//                         Url = $"/api/actors/{a.person_id}"
//                     })
//                 .ToListAsync();

//             var movieDetailDto = new MovieDetailDto
//             {
//                 Title = movie.primary_title,
//                 Url = $"/api/movies/{movie.title_id}",
//                 OriginalTitle = movie.original_title,
//                 IsAdult = movie.is_adult,
//                 Year = movie.start_year,
//                 EndYear = movie.end_year,
//                 RuntimeMinutes = movie.runtime_minutes,
                
//                 Genres = genres, 
//                 Cast = cast      
//             };

//             return Ok(movieDetailDto);
//         }
//     }
// }