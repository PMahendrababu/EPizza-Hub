using AutoMapper;
using EPizza.Domain.Interfaces.Repository;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Infrastructure.Repositories
{
    public class OrderRepository : BaseRepository, IOrderRepository
    {
        public OrderRepository(
            EPizzaDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
        {
        }

        public async Task AddOrderAsync(OrderDomain orderDomain)
        {

            var order = _mapper.Map<Order>(orderDomain);

            _dbContext.Orders.AddAsync(order);
        }
    }
}
