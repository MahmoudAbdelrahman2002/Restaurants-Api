using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repository;
using Restaurants.Infrastructure.persistence;

namespace Restaurants.Infrastructure.Repository;

public class CategoryRepository(RestaurantDbContext dbContext) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetAllAsync() =>
        await dbContext.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

    public async Task<Category?> GetByIdAsync(int id) =>
        await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var normalized = name.Trim();
        return await dbContext.Categories.AnyAsync(c =>
            c.Name.ToLower() == normalized.ToLower()
            && (excludeId == null || c.Id != excludeId));
    }

    public async Task<int> CreateAsync(Category category)
    {
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();
        return category.Id;
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        var existing = await dbContext.Categories.FindAsync(category.Id);
        if (existing is null)
        {
            return false;
        }

        existing.Name = category.Name.Trim();
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await dbContext.Categories.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        dbContext.Categories.Remove(existing);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> HasRestaurantsAsync(int categoryId) =>
        await dbContext.Restaurants.AnyAsync(r => r.CategoryId == categoryId);
}
