using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Restaurants.Mvc.Models;

namespace Restaurants.Mvc.Services;

public class ApiResult
{
    public bool Success { get; init; }
    public HttpStatusCode StatusCode { get; init; }
    public string? ErrorMessage { get; init; }
    public string? Location { get; init; }

    public static ApiResult Ok(HttpStatusCode status = HttpStatusCode.OK, string? location = null) =>
        new() { Success = true, StatusCode = status, Location = location };

    public static ApiResult Fail(HttpStatusCode status, string? message) =>
        new() { Success = false, StatusCode = status, ErrorMessage = message };
}

public class ApiResult<T> : ApiResult
{
    public T? Data { get; init; }

    public static ApiResult<T> Ok(T data, HttpStatusCode status = HttpStatusCode.OK) =>
        new() { Success = true, StatusCode = status, Data = data };

    public new static ApiResult<T> Fail(HttpStatusCode status, string? message) =>
        new() { Success = false, StatusCode = status, ErrorMessage = message };
}

public static class ApiErrorParser
{
    public static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(body))
        {
            return response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "Please sign in.",
                HttpStatusCode.Forbidden => "Not allowed. You may not own this restaurant.",
                HttpStatusCode.NotFound => "Not found.",
                _ => $"Request failed ({(int)response.StatusCode})."
            };
        }

        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var messages = errors.EnumerateObject()
                    .SelectMany(p => p.Value.EnumerateArray().Select(e => e.GetString() ?? string.Empty))
                    .Where(m => m.Length > 0);
                return string.Join(" ", messages);
            }

            if (root.TryGetProperty("title", out var title))
            {
                return title.GetString() ?? body;
            }

            if (root.TryGetProperty("detail", out var detail))
            {
                return detail.GetString() ?? body;
            }
        }
        catch
        {
            // raw body
        }

        return body;
    }
}

public interface IAuthApiService
{
    Task<ApiResult> RegisterAsync(string email, string password);
    Task<ApiResult<LoginResponse>> LoginAsync(string email, string password);
    Task<ApiResult<LoginResponse>> RefreshAsync(string refreshToken);
}

public class AuthApiService(HttpClient http) : IAuthApiService
{
    public async Task<ApiResult> RegisterAsync(string email, string password)
    {
        var response = await http.PostAsJsonAsync("api/identity/register", new { email, password });
        if (response.IsSuccessStatusCode)
        {
            return ApiResult.Ok(response.StatusCode);
        }

        return ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }

    public async Task<ApiResult<LoginResponse>> LoginAsync(string email, string password)
    {
        var response = await http.PostAsJsonAsync("api/identity/login?useCookies=false", new { email, password });
        if (!response.IsSuccessStatusCode)
        {
            var message = response.StatusCode == HttpStatusCode.Unauthorized
                ? "Invalid email or password."
                : await ApiErrorParser.ReadErrorAsync(response);
            return ApiResult<LoginResponse>.Fail(response.StatusCode, message);
        }

        var data = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return data is null
            ? ApiResult<LoginResponse>.Fail(HttpStatusCode.BadRequest, "Empty login response.")
            : ApiResult<LoginResponse>.Ok(data);
    }

    /// <summary>
    /// Role claims are baked into the access token, so a refresh is needed to pick up role changes.
    /// </summary>
    public async Task<ApiResult<LoginResponse>> RefreshAsync(string refreshToken)
    {
        var response = await http.PostAsJsonAsync("api/identity/refresh", new { refreshToken });
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<LoginResponse>.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
        }

        var data = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return data is null || string.IsNullOrEmpty(data.AccessToken)
            ? ApiResult<LoginResponse>.Fail(HttpStatusCode.BadRequest, "Empty refresh response.")
            : ApiResult<LoginResponse>.Ok(data);
    }
}

public interface IRestaurantsApiService
{
    Task<ApiResult<List<RestaurantDto>>> ListAsync(string? searchPhrase = null);
    Task<ApiResult<RestaurantDto>> GetByIdAsync(int id);
    Task<ApiResult> CreateAsync(RestaurantPayload payload);
    Task<ApiResult> UpdateAsync(int id, RestaurantPayload payload);
    Task<ApiResult> DeleteAsync(int id);
    Task<ApiResult> UploadLogoAsync(int id, Stream fileStream, string fileName);
}

public class RestaurantsApiService(HttpClient http) : IRestaurantsApiService
{
    public async Task<ApiResult<List<RestaurantDto>>> ListAsync(string? searchPhrase = null)
    {
        var url = string.IsNullOrWhiteSpace(searchPhrase)
            ? "api/restaurants"
            : $"api/restaurants?searchPhrase={Uri.EscapeDataString(searchPhrase)}";
        var response = await http.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<List<RestaurantDto>>.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
        }

        var data = await response.Content.ReadFromJsonAsync<List<RestaurantDto>>() ?? [];
        return ApiResult<List<RestaurantDto>>.Ok(data);
    }

    public async Task<ApiResult<RestaurantDto>> GetByIdAsync(int id)
    {
        var response = await http.GetAsync($"api/restaurants/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<RestaurantDto>.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
        }

        var data = await response.Content.ReadFromJsonAsync<RestaurantDto>();
        return data is null
            ? ApiResult<RestaurantDto>.Fail(HttpStatusCode.NotFound, "Not found.")
            : ApiResult<RestaurantDto>.Ok(data);
    }

    public async Task<ApiResult> CreateAsync(RestaurantPayload payload)
    {
        var response = await http.PostAsJsonAsync("api/restaurants", payload);
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
        }

        return ApiResult.Ok(response.StatusCode, response.Headers.Location?.ToString());
    }

    public async Task<ApiResult> UpdateAsync(int id, RestaurantPayload payload)
    {
        payload.Id = id;
        var response = await http.PutAsJsonAsync($"api/restaurants/{id}", payload);
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }

    public async Task<ApiResult> DeleteAsync(int id)
    {
        var response = await http.DeleteAsync($"api/restaurants/{id}");
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }

    public async Task<ApiResult> UploadLogoAsync(int id, Stream fileStream, string fileName)
    {
        using var content = new MultipartFormDataContent();
        var streamContent = new StreamContent(fileStream);
        content.Add(streamContent, "file", fileName);
        var response = await http.PostAsync($"api/restaurants/{id}/logo", content);
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }
}

public interface IDishesApiService
{
    Task<ApiResult> CreateAsync(int restaurantId, DishFormViewModel dish);
    Task<ApiResult> UploadPhotoAsync(int restaurantId, int dishId, Stream fileStream, string fileName);
    Task<ApiResult> DeleteAsync(int restaurantId, int dishId);
    Task<ApiResult> DeleteAllAsync(int restaurantId);
}

public class DishesApiService(HttpClient http) : IDishesApiService
{
    public async Task<ApiResult> CreateAsync(int restaurantId, DishFormViewModel dish)
    {
        var body = new
        {
            dish.Name,
            dish.Description,
            dish.KiloCalories,
            dish.Price,
            RestaurantId = restaurantId
        };
        var response = await http.PostAsJsonAsync($"api/restaurants/{restaurantId}/dishes", body);
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
        }

        return ApiResult.Ok(response.StatusCode, response.Headers.Location?.ToString());
    }

    public async Task<ApiResult> UploadPhotoAsync(int restaurantId, int dishId, Stream fileStream, string fileName)
    {
        using var content = new MultipartFormDataContent();
        var streamContent = new StreamContent(fileStream);
        content.Add(streamContent, "file", fileName);
        var response = await http.PostAsync($"api/restaurants/{restaurantId}/dishes/{dishId}/photo", content);
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }

    public async Task<ApiResult> DeleteAsync(int restaurantId, int dishId)
    {
        var response = await http.DeleteAsync($"api/restaurants/{restaurantId}/dishes/{dishId}");
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }

    public async Task<ApiResult> DeleteAllAsync(int restaurantId)
    {
        var response = await http.DeleteAsync($"api/restaurants/{restaurantId}/dishes");
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }
}

public interface IIdentityApiService
{
    Task<ApiResult<CurrentUserDto>> GetCurrentUserAsync();
    Task<ApiResult<bool>> EnsureDefaultRoleAsync();
    Task<ApiResult> UpdateDetailsAsync(DateOnly? dateOfBirth, string? nationality);
    Task<ApiResult> AssignRoleAsync(string userEmail, string roleName);
    Task<ApiResult> UnassignRoleAsync(string userEmail, string roleName);
}

public class IdentityApiService(HttpClient http) : IIdentityApiService
{
    public async Task<ApiResult<CurrentUserDto>> GetCurrentUserAsync()
    {
        var response = await http.GetAsync("api/identity/me");
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<CurrentUserDto>.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
        }

        var data = await response.Content.ReadFromJsonAsync<CurrentUserDto>();
        return data is null
            ? ApiResult<CurrentUserDto>.Fail(HttpStatusCode.BadRequest, "Empty identity response.")
            : ApiResult<CurrentUserDto>.Ok(data);
    }

    public async Task<ApiResult<bool>> EnsureDefaultRoleAsync()
    {
        var response = await http.PostAsync("api/identity/ensure-default-role", null);
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<bool>.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
        }

        var body = await response.Content.ReadFromJsonAsync<EnsureDefaultRoleResponse>();
        return ApiResult<bool>.Ok(body?.Assigned ?? false);
    }

    public async Task<ApiResult> UpdateDetailsAsync(DateOnly? dateOfBirth, string? nationality)
    {
        var response = await http.PatchAsJsonAsync("api/identity/update-details", new
        {
            DateOfBirth = dateOfBirth,
            Nationality = nationality
        });
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }

    public async Task<ApiResult> AssignRoleAsync(string userEmail, string roleName)
    {
        var response = await http.PostAsJsonAsync("api/identity/assign-role", new { userEmail, roleName });
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }

    public async Task<ApiResult> UnassignRoleAsync(string userEmail, string roleName)
    {
        var response = await http.PostAsJsonAsync("api/identity/unassign-role", new { userEmail, roleName });
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }
}

public interface ICategoriesApiService
{
    Task<ApiResult<List<CategoryDto>>> ListAsync();
    Task<ApiResult<CategoryDto>> GetByIdAsync(int id);
    Task<ApiResult> CreateAsync(string name);
    Task<ApiResult> UpdateAsync(int id, string name);
    Task<ApiResult> DeleteAsync(int id);
}

public class CategoriesApiService(HttpClient http) : ICategoriesApiService
{
    public async Task<ApiResult<List<CategoryDto>>> ListAsync()
    {
        var response = await http.GetAsync("api/categories");
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<List<CategoryDto>>.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
        }

        var data = await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? [];
        return ApiResult<List<CategoryDto>>.Ok(data);
    }

    public async Task<ApiResult<CategoryDto>> GetByIdAsync(int id)
    {
        var response = await http.GetAsync($"api/categories/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<CategoryDto>.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
        }

        var data = await response.Content.ReadFromJsonAsync<CategoryDto>();
        return data is null
            ? ApiResult<CategoryDto>.Fail(HttpStatusCode.NotFound, "Not found.")
            : ApiResult<CategoryDto>.Ok(data);
    }

    public async Task<ApiResult> CreateAsync(string name)
    {
        var response = await http.PostAsJsonAsync("api/categories", new { name });
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode, response.Headers.Location?.ToString())
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }

    public async Task<ApiResult> UpdateAsync(int id, string name)
    {
        var response = await http.PutAsJsonAsync($"api/categories/{id}", new { id, name });
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }

    public async Task<ApiResult> DeleteAsync(int id)
    {
        var response = await http.DeleteAsync($"api/categories/{id}");
        return response.IsSuccessStatusCode
            ? ApiResult.Ok(response.StatusCode)
            : ApiResult.Fail(response.StatusCode, await ApiErrorParser.ReadErrorAsync(response));
    }
}

