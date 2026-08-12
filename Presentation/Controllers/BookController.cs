using Asp.Versioning;
using Entities.DataTransferObjects;
using Entities.RequestFeatures;
using Marvin.Cache.Headers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;
using Services.Contracts;
using System.Text.Json;

namespace Presentation.Controllers
{
    [ApiVersion("1.0")]
    [ServiceFilter(typeof(LogFilterAttribute))]
    [ApiController]
    [Route("api/books")]
    [ApiExplorerSettings(GroupName = "v1")]
    //[ResponseCache(CacheProfileName ="5mins")]
    //[HttpCacheExpiration(CacheLocation=CacheLocation.Public,MaxAge =80)]
    public class BooksController : ControllerBase
    {
        private readonly IServiceManager _manager;
        private readonly IBookLinks _bookLinks;

        public BooksController(
            IServiceManager manager,
            IBookLinks bookLinks)
        {
            _manager = manager;
            _bookLinks = bookLinks;
        }
        [Authorize(Roles ="User,Editor,Admin")]
        [HttpHead]
        [HttpGet(Name = "GetAllBooksAsync")]
        [ServiceFilter(typeof(ValidateMediaTypeAttribute))]

        //[ResponseCache(Duration = 60)]
        public async Task<IActionResult> GetAllBooksAsync(
    [FromQuery] BookParameters bookParameters)
        {
            var linkParameters = new LinkParameters(
                bookParameters,
                HttpContext);

            var result = await _manager
                .BookService
                .GetAllBooksAsync(linkParameters, false);

            Response.Headers.Append(
                "X-Pagination",
                JsonSerializer.Serialize(result.metaData));

            return result.linkResponse.HasLinks
                ? Ok(result.linkResponse.LinkedEntities)
                : Ok(result.linkResponse.ShapedEntities);
        }


        [HttpGet("{id:int}", Name = "GetBookById")]
        [Authorize(Roles ="User,Editor,Admin")]
        public async Task<IActionResult> GetOneBookById(int id)
        {
            var book = await _manager.BookService
                .GetOneBookByIdAsync(
                    id,
                    trackChanges: false
                );

            return Ok(book);
        }

        [HttpGet("details")]
        public async Task<IActionResult> GetAllBooksWithDetailsAsync()
        {
            return Ok(await _manager.BookService.GetAllBookWithDetailsAsync(false));
        }

        [Authorize(Roles = "Admin,Editor")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost(Name = "CreateBook")]
        public async Task<IActionResult> CreateOneBook(
            [FromBody] BookDtoForInsertion book)
        {

            var createdBook = await _manager.BookService
                .CreateOneBookAsync(book);

            return CreatedAtAction(
                nameof(GetOneBookById),
                new { id = createdBook.Id },
                createdBook
            );
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateOneBook(
            int id,
            [FromBody] BookDtoForUpdate updatedBook)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            await _manager.BookService.UpdateOneBookAsync(
                id,
                updatedBook,
                trackChanges: true
            );

            return NoContent();
        }

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> PartiallyUpdateOneBook(
            [FromRoute(Name = "id")] int id,
            [FromBody]
            JsonPatchDocument<BookDtoForUpdate> bookPatch)
        {
            if (bookPatch is null)
                return BadRequest();

            var result = await _manager.BookService
                .GetOneBookForPatchAsync(
                    id,
                    trackChanges: true
                );

            bookPatch.ApplyTo(
                result.bookDtoForUpdate,
                error =>
                {
                    ModelState.AddModelError(
                        error.AffectedObject?
                            .GetType()
                            .Name ?? "Book",
                        error.ErrorMessage
                    );
                }
            );

            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            if (!TryValidateModel(result.bookDtoForUpdate))
                return UnprocessableEntity(ModelState);

            await _manager.BookService
                .SaveChangesForPatchAsync(
                    result.bookDtoForUpdate,
                    result.book
                );

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOneBook(int id)
        {
            await _manager.BookService.DeleteOneBookAsync(
                id,
                trackChanges: false
            );

            return NoContent();
        }
        [HttpOptions]
        public IActionResult GetBookOptions()
        {
            Response.Headers.Append(
                "Allow",
                "GET, PUT, POST, PATCH, DELETE, HEAD, OPTIONS"
            );

            return Ok();
        }
    }
}
