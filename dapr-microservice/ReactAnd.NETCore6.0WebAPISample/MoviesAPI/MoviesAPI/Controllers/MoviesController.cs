using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAPI.Models;

namespace MoviesAPI.Controllers
{

	[Route("api/[controller]")]
	[ApiController]
	public class MoviesController : ControllerBase
	{

		private readonly MovieContext _movieContext;
		public MoviesController(MovieContext movieContext)
		{
			_movieContext = movieContext;
		}

		[HttpPost]
		public async Task<ActionResult<Movie>> AddMovie(Movie movie)
		{
			// IDはサーバーで決める。
			movie.Id = Guid.NewGuid();
			_movieContext.MoviesList.Add(movie);
			await _movieContext.SaveChangesAsync();
			return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
		}


		[HttpGet]
		public async Task<ActionResult<IEnumerable<Movie>>> GetMovies()
		{
			return await _movieContext.MoviesList.ToListAsync();
		}

		//GET : api/movies/id
		[HttpGet("{id}")]
		public async Task<ActionResult<Movie>> GetMovie(Guid id)
		{

			var movie = await _movieContext.MoviesList.FindAsync(id);
			if (movie == null)
			{
				return NotFound();
			}
			return movie;
		}

		[HttpPut("{id}")]
		public async Task<ActionResult<Movie>> UpdateMovie(Guid id, Movie movie)
		{
			if (movie.Id != id)
			{
				return BadRequest();
			}
			var current = await _movieContext.MoviesList.FindAsync(id);
			if (current == null)
			{
				return NotFound();
			}
			_movieContext.Entry(current).CurrentValues.SetValues(movie);
			try
			{
				await _movieContext.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				// 取得した後に、ほかの要求が削除した。
				return NotFound();
			}
			return current;
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteMovie(Guid id)
		{
			// 1回のSQLで削除する。取得してから削除すると、同時に削除されたときにエラーになる。
			var count = await _movieContext.MoviesList.Where(m => m.Id == id).ExecuteDeleteAsync();
			return count == 0 ? NotFound() : NoContent();
		}
	}
}
