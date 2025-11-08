using AutoMapper;
using AutoMapper.QueryableExtensions;
using BusinessObjects.Models;
using FPolyLibrary.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

namespace FPolyLibrary.Controllers
{    
    public class BooksController : ODataController
    {
        private readonly Fa25Prn232Context dbContext;
        private readonly IMapper mapper;

        public BooksController(Fa25Prn232Context dbContext, IMapper mapper)
        {
            this.dbContext = dbContext;
            this.mapper = mapper;
        }

        [EnableQuery]
        public IQueryable<Book> Get()
        {
            return dbContext.Books;
        }

        [EnableQuery]
        public async Task<IActionResult> Get(int key)
        {
            var book = await dbContext.Books.FirstOrDefaultAsync(x => x.BookId == key);
            if (book == null) return NotFound();
            return Ok(mapper.Map<BookDTO>(book));
        }
        public async Task<IActionResult> Post([FromBody] AddBookRequestDTO addBookRequestDTO)
        {
            var user = HttpContext.Session.GetInt32("UserId");
            if (user == null) return Unauthorized();

            var book = mapper.Map<Book>(addBookRequestDTO);
            book.LibrarianId = user.Value;
            await dbContext.Books.AddAsync(book);
            await dbContext.SaveChangesAsync();
            return Ok(mapper.Map<BookDTO>(book));
        }
        public async Task<IActionResult> Put(int key, [FromBody] UpdateRequestDTO updateRequestDTO)
        {
            var user = HttpContext.Session.GetInt32("UserId");
            if (user == null) return Unauthorized();
            var book = await dbContext.Books.FirstOrDefaultAsync(x => x.BookId == key);
            if (book == null) return NotFound();
            book.Title = updateRequestDTO.Title;
            book.Author = updateRequestDTO.Author;
            book.Isbn = updateRequestDTO.Isbn;
            book.PublishedYear = updateRequestDTO.PublishedYear;
            //vehicle.UserId = user.Value;
            await dbContext.SaveChangesAsync();
            return Ok(mapper.Map<BookDTO>(book));
        }

        public async Task<IActionResult> Delete(int key)
        {
            var book = await dbContext.Books.FirstOrDefaultAsync(x => x.BookId == key);
            if (book == null) return NotFound();
            dbContext.Books.Remove(book);
            await dbContext.SaveChangesAsync();
            return Ok(mapper.Map<BookDTO>(book));
        }
    }
}
