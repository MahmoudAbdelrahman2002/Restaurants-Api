using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Domain.Interfaces;

public interface IBlobStorageService
{
    Task<string> UploadToBlobAsync(Stream data, string fileName);
    Task<string> UploadDishPhotoAsync(Stream data, string fileName);
}
