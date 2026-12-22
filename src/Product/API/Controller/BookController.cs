using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Product.Application.DTOs;
using Product.Application.DTOs.Common;
using Product.Application.Interfaces;

namespace Product.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private IBookService _service;
        public BookController(IBookService service)
        {
            this._service = service;
        }

        [HttpPost("get")]
        public async Task<TableResponse<BookDTO>> Get(QueryParams? queryParams)
        {
            return await this._service.Get(queryParams);
        }
        [HttpGet("get/{id:guid}")]
        public async Task<ActionResult<BookDetailDTO>> Get([FromRoute] Guid id)
        {
            var book = await _service.Get(id);
            if (book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }
        [HttpPost("create")]
        [Authorize]
        public async Task Add(BookCreateDTO dto)
        {
            await _service.Add(dto);
        }
        [HttpPost("update-stock")]
        [Authorize]
        public async Task UpdateStock(BookInventoryDTO dto, CancellationToken cancellationToken)
        {
            await _service.AddStock(dto, cancellationToken);
        }
        [HttpPost("update-count")]
        public async Task UpdateCount([FromBody] Guid bookId, CancellationToken cancellationToken = default)
        {
            await _service.UpdateCount(bookId, cancellationToken);
        }
    }
}
