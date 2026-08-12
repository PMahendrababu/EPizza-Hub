using AutoMapper;
using EPizza.Application.DTOs.Response;
using EPizza.Domain.Interfaces.Application;
using EPizza.Domain.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;
        private readonly IMapper mapper;

        public ItemService(
            IItemRepository itemRepository,
            IMapper mapper)
        {
            _itemRepository = itemRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<ItemReponseDto>> GetItems()
        {
            var items =
                await _itemRepository.GetItems(); // domain layer object

            // domain layer ---> dto


            return mapper.Map<IEnumerable<ItemReponseDto>>(items);
        }
    }
}
