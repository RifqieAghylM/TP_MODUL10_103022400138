using Microsoft.AspNetCore.Mvc;
using TP_MODUL10_103022400138.Models;

namespace TP_MODUL10_NIM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private static List<Film> _films = new List<Film>
        {
            new Film("Inception", "Christopher Nolan", "2010", "Sci-Fi", "9.0"),
            new Film("Interstellar", "Christopher Nolan", "2014", "Sci-Fi", "8.7"),
            new Film("Parasite", "Bong Joon-ho", "2019", "Thriller", "8.6")
        };

        [HttpGet]
        public IEnumerable<Film> Get()
        {
            return _films;
        }

        [HttpGet("{id}")]
        public ActionResult<Film> Get(int id)
        {
            int index = id - 1;

            if (index < 0 || index >= _films.Count)
            {
                return NotFound("Film tidak ditemukan. Gunakan index mulai dari 1.");
            }
            return _films[index];
        }

        [HttpPost]
        public void Post([FromBody] Film newFilm)
        {
            _films.Add(newFilm);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int index = id - 1;

            if (index < 0 || index >= _films.Count)
            {
                return NotFound("Gagal menghapus. Index tidak valid.");
            }

            _films.RemoveAt(index);
            return Ok();
        }
    }
}