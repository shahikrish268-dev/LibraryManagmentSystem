using LMS.Models;
using LMS.Services;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_authorService.GetAuthors());

        [HttpGet("{id}")]
        public IActionResult GetById(int id) => Ok(_authorService.GetAuthorById(id));

        [HttpPost]
        public IActionResult Create(Author author)
        {
            _authorService.AddAuthor(author);
            return Ok("Author saved successfully");
        }

        [HttpPut]
        public IActionResult Update(Author author)
        {
            _authorService.UpdateAuthor(author);
            return Ok("Author updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _authorService.DeleteAuthor(id);
            return Ok("Author deleted successfully");
        }
    }
}