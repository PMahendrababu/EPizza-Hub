using EPizza.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Domain.Interfaces.Application
{
    public interface IItemService
    {
        Task<IEnumerable<ItemReponseDto>> GetItems();

    }
}
