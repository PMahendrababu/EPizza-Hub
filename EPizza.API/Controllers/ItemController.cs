using EPizza.Application.DTOs.Response;
using EPizza.Domain.Interfaces.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EPizza.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly IItemService _itemService;

        public ItemController(IItemService itemService)
        {
            this._itemService = itemService;
        }


        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ItemReponseDto>), 200)]
        [ProducesResponseType(typeof(ItemReponseDto), 401)]
        public async Task<IActionResult> Get()
        {
            var respone = await _itemService.GetItems();

            return Ok(respone);
        }

    }
}
