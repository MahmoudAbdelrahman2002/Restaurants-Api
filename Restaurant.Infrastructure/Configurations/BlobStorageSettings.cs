using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Infrastructure.Configurations;

public class BlobStorageSettings
{
    public string ConnectionString { get; set; } = default!;
    public string LogosContainerName { get; set; } = default!;
    public string DishesContainerName { get; set; } = default!;
}
