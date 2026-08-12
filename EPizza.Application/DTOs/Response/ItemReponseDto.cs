using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Application.DTOs.Response
{
    public class ItemReponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal UnitPrice { get; set; }

        public string ImageUrl { get; set; } = null!;

    }
}
