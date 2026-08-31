using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Command.UploadRestaurantLogo
{
    public class UploadRestaurantLogoCommand : IRequest
    {
        public int RestaurantId { get; set; }
        public string FileName { get; set; } = default!;
        public Stream File { get; set; } = default!;
    }
}
