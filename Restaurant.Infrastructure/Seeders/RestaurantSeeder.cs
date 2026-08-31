using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Constans;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.persistence;

namespace Restaurants.Infrastructure.Seeders;

internal class RestaurantSeeder(
    RestaurantDbContext dbContext,
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager,
    IConfiguration configuration,
    ILogger<RestaurantSeeder> logger) : IRestaurantSeeder
{
    public async Task Seed()
    {
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            await dbContext.Database.MigrateAsync();
        }

        if (!await dbContext.Database.CanConnectAsync())
        {
            return;
        }

        await SeedRoles();

        var owner = await SeedUser("Owner", "mwahi@restaurants.com", "Owner@2026!", UserRoles.Owner);

        if (owner is null)
        {
            return;
        }

        var categories = await SeedCategories();
        await SeedRestaurants(owner, categories);
        await ClaimOwnerlessRestaurants(owner);
    }

    /// <summary>
    /// Adds demo restaurants that are not in the database yet, matched by name, so an
    /// existing database picks up new entries without duplicating the old ones.
    /// </summary>
    private async Task SeedRestaurants(User owner, IReadOnlyDictionary<string, int> categories)
    {
        var seeds = GetRestaurants(owner, categories).ToList();
        var seedNames = seeds.Select(r => r.Name).ToList();

        var existingNames = await dbContext.Restaurants
            .Where(r => seedNames.Contains(r.Name))
            .Select(r => r.Name)
            .ToListAsync();

        var missing = seeds
            .Where(r => !existingNames.Contains(r.Name))
            .ToList();

        if (missing.Count == 0)
        {
            return;
        }

        dbContext.Restaurants.AddRange(missing);
        await dbContext.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} restaurants", missing.Count);
    }

    private async Task<IReadOnlyDictionary<string, int>> SeedCategories()
    {
        var names = new[]
        {
            "Italian", "Chinese", "Mexican", "Indian", "French", "Japanese", "Middle Eastern", "Fast Food"
        };

        foreach (var name in names)
        {
            if (await dbContext.Categories.AnyAsync(c => c.Name == name))
            {
                continue;
            }

            dbContext.Categories.Add(new Category { Name = name });
        }

        await dbContext.SaveChangesAsync();

        return await dbContext.Categories
            .ToDictionaryAsync(c => c.Name, c => c.Id);
    }

    private async Task SeedRoles()
    {
        foreach (var role in new[] { UserRoles.Owner })
        {
            if (await roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new IdentityRole(role));
            if (result.Succeeded)
            {
                logger.LogInformation("Seeded role {Role}", role);
            }
            else
            {
                logger.LogError("Could not seed role {Role}: {Errors}", role, Describe(result));
            }
        }
    }

    private async Task<User?> SeedUser(string configKey, string defaultEmail, string defaultPassword, string role)
    {
        var email = configuration[$"Seed:{configKey}:Email"] ?? defaultEmail;
        var password = configuration[$"Seed:{configKey}:Password"] ?? defaultPassword;

        var user = await userManager.FindByEmailAsync(email)
            ?? await userManager.FindByNameAsync(email);

        if (user is null)
        {
            user = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var created = await userManager.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                logger.LogError("Could not seed {Role} account {Email}: {Errors}", role, email, Describe(created));
                return null;
            }

            logger.LogInformation("Seeded {Role} account {Email}", role, email);
        }
        else if (!await EnsureSeedLoginAsync(user, email, password, role))
        {
            return null;
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var assigned = await userManager.AddToRoleAsync(user, role);
            if (assigned.Succeeded)
            {
                logger.LogInformation("Assigned role {Role} to {Email}", role, email);
            }
            else
            {
                logger.LogError("Could not assign role {Role} to {Email}: {Errors}", role, email, Describe(assigned));
            }
        }

        return user;
    }

    /// <summary>
    /// Identity's /login looks up the username, not the email. Older seeds created
    /// owner@example.com without a password (or with a different username), which
    /// makes login return 401. Repair that so demo accounts can always sign in.
    /// </summary>
    private async Task<bool> EnsureSeedLoginAsync(User user, string email, string password, string role)
    {
        if (!string.Equals(user.UserName, email, StringComparison.OrdinalIgnoreCase))
        {
            var renamed = await userManager.SetUserNameAsync(user, email);
            if (!renamed.Succeeded)
            {
                logger.LogError("Could not set username for {Email}: {Errors}", email, Describe(renamed));
                return false;
            }
        }

        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            var emailResult = await userManager.SetEmailAsync(user, email);
            if (!emailResult.Succeeded)
            {
                logger.LogError("Could not set email for seed {Role}: {Errors}", role, Describe(emailResult));
                return false;
            }
        }

        if (!user.EmailConfirmed)
        {
            user.EmailConfirmed = true;
            await userManager.UpdateAsync(user);
        }

        if (await userManager.IsLockedOutAsync(user))
        {
            await userManager.SetLockoutEndDateAsync(user, null);
            await userManager.ResetAccessFailedCountAsync(user);
            logger.LogInformation("Cleared lockout for seed account {Email}", email);
        }

        if (!await userManager.HasPasswordAsync(user))
        {
            var added = await userManager.AddPasswordAsync(user, password);
            if (!added.Succeeded)
            {
                logger.LogError("Could not set password for {Email}: {Errors}", email, Describe(added));
                return false;
            }

            logger.LogInformation("Set missing password for seed account {Email}", email);
        }
        else if (!await userManager.CheckPasswordAsync(user, password))
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var reset = await userManager.ResetPasswordAsync(user, token, password);
            if (!reset.Succeeded)
            {
                logger.LogError("Could not reset password for {Email}: {Errors}", email, Describe(reset));
                return false;
            }

            logger.LogInformation("Reset password for seed account {Email}", email);
        }

        return true;
    }

    /// <summary>
    /// Demo restaurants must belong to the seeded Owner. Older Azure data often has
    /// null OwnerId, or an OwnerId from a previous user row (e.g. owner@example.com)
    /// that no longer matches the current login.
    /// </summary>
    private async Task ClaimOwnerlessRestaurants(User owner)
    {
        var claimed = await dbContext.Restaurants
            .Where(r => r.OwnerId == null || r.OwnerId != owner.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.OwnerId, owner.Id));

        if (claimed > 0)
        {
            logger.LogInformation("Assigned {Count} restaurants to seeded Owner {Email}", claimed, owner.Email);
        }
    }

    private static string Describe(IdentityResult result) =>
        string.Join("; ", result.Errors.Select(e => e.Description));

    private static IEnumerable<Restaurant> GetRestaurants(User owner, IReadOnlyDictionary<string, int> categories)
    {
        List<Restaurant> restaurants = [
            new()
            {
                OwnerId = owner.Id,
                Name = "KFC",
                CategoryId = categories["Fast Food"],
                Description =
                    "KFC (short for Kentucky Fried Chicken) is an American fast food restaurant chain headquartered in Louisville, Kentucky, that specializes in fried chicken.",
                ContactEmail = "contact@kfc.com",
                HasDelivery = true,
                Dishes =
                [
                    new ()
                    {
                        Name = "Nashville Hot Chicken",
                        Description = "Nashville Hot Chicken (10 pcs.)",
                        Price = 10.30M,
                    },

                    new ()
                    {
                        Name = "Chicken Nuggets",
                        Description = "Chicken Nuggets (5 pcs.)",
                        Price = 5.30M,
                    },
                ],
                Address = new ()
                {
                    City = "London",
                    Street = "Cork St 5",
                    PostalCode = "WC2N 5DU"
                },

            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "McDonald",
                CategoryId = categories["Fast Food"],
                Description =
                    "McDonald's Corporation (McDonald's), incorporated on December 21, 1964, operates and franchises McDonald's restaurants.",
                ContactEmail = "contact@mcdonald.com",
                HasDelivery = true,
                Address = new Address()
                {
                    City = "London",
                    Street = "Boots 193",
                    PostalCode = "W1F 8SR"
                }
            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "Trattoria Milano",
                CategoryId = categories["Italian"],
                Description = "Family-run trattoria serving hand-rolled pasta and wood-fired pizza from a century-old recipe book.",
                ContactEmail = "ciao@trattoriamilano.it",
                ContactNumber = "+390255512480",
                HasDelivery = true,
                Dishes =
                [
                    new () { Name = "Margherita Pizza", Description = "San Marzano tomato, fior di latte, basil", Price = 9.50M, KiloCalories = 850 },
                    new () { Name = "Tagliatelle al Ragu", Description = "Slow-cooked beef ragu, parmesan", Price = 13.20M, KiloCalories = 720 },
                    new () { Name = "Tiramisu", Description = "Mascarpone, espresso, cocoa", Price = 6.00M, KiloCalories = 450 }
                ],
                Address = new () { City = "Milan", Street = "Via Torino 24", PostalCode = "20123" }
            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "Sakura Sushi House",
                CategoryId = categories["Japanese"],
                Description = "Omakase counter with fish flown in daily and rice seasoned in the Edomae style.",
                ContactEmail = "book@sakurasushi.jp",
                ContactNumber = "+815055512900",
                HasDelivery = false,
                Dishes =
                [
                    new () { Name = "Salmon Nigiri Set", Description = "Eight pieces, wasabi and pickled ginger", Price = 18.90M, KiloCalories = 540 },
                    new () { Name = "Spicy Tuna Roll", Description = "Bluefin tuna, chilli mayo, cucumber", Price = 12.40M, KiloCalories = 480 },
                    new () { Name = "Miso Soup", Description = "White miso, tofu, spring onion", Price = 4.20M, KiloCalories = 90 }
                ],
                Address = new () { City = "Kyoto", Street = "Hanamikoji 3", PostalCode = "605-0074" }
            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "Le Petit Bistro",
                CategoryId = categories["French"],
                Description = "Twelve tables, a chalkboard menu, and a wine list that leans entirely on small Rhone growers.",
                ContactEmail = "bonjour@petitbistro.fr",
                ContactNumber = "+330478512244",
                HasDelivery = false,
                Dishes =
                [
                    new () { Name = "Coq au Vin", Description = "Braised chicken, lardons, pearl onions", Price = 21.00M, KiloCalories = 780 },
                    new () { Name = "Soupe a l'Oignon", Description = "Caramelised onion, gruyere crouton", Price = 7.80M, KiloCalories = 320 },
                    new () { Name = "Creme Brulee", Description = "Tahitian vanilla, burnt sugar crust", Price = 6.50M, KiloCalories = 410 }
                ],
                Address = new () { City = "Lyon", Street = "Rue Merciere 18", PostalCode = "69002" }
            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "Casa Maya",
                CategoryId = categories["Mexican"],
                Description = "Street-food kitchen built around a corn mill, pressing tortillas to order all day.",
                ContactEmail = "hola@casamaya.mx",
                ContactNumber = "+525555512077",
                HasDelivery = true,
                Dishes =
                [
                    new () { Name = "Tacos al Pastor", Description = "Three tacos, pineapple, onion, coriander", Price = 11.00M, KiloCalories = 620 },
                    new () { Name = "Chicken Quesadilla", Description = "Oaxaca cheese, poblano, crema", Price = 9.75M, KiloCalories = 700 },
                    new () { Name = "Guacamole and Chips", Description = "Hand-mashed avocado, lime, salsa macha", Price = 5.50M, KiloCalories = 380 }
                ],
                Address = new () { City = "Mexico City", Street = "Calle Colima 152", PostalCode = "06700" }
            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "Spice Route",
                CategoryId = categories["Indian"],
                Description = "Tandoor-led menu with spice blends ground in-house every morning.",
                ContactEmail = "table@spiceroute.in",
                ContactNumber = "+912233512611",
                HasDelivery = true,
                Dishes =
                [
                    new () { Name = "Butter Chicken", Description = "Charred thigh, tomato and cashew gravy", Price = 14.50M, KiloCalories = 810 },
                    new () { Name = "Vegetable Biryani", Description = "Sealed dum rice, saffron, fried onion", Price = 12.00M, KiloCalories = 690 },
                    new () { Name = "Garlic Naan", Description = "Tandoor flatbread, garlic butter", Price = 3.20M, KiloCalories = 210 }
                ],
                Address = new () { City = "Mumbai", Street = "Colaba Causeway 41", PostalCode = "400001" }
            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "Golden Dragon",
                CategoryId = categories["Chinese"],
                Description = "Sichuan and Cantonese classics from a kitchen with three dedicated wok stations.",
                ContactEmail = "orders@goldendragon.cn",
                ContactNumber = "+862163512808",
                HasDelivery = true,
                Dishes =
                [
                    new () { Name = "Kung Pao Chicken", Description = "Peanuts, dried chilli, Shaoxing wine", Price = 13.40M, KiloCalories = 720 },
                    new () { Name = "Steamed Dumplings", Description = "Six pork and chive dumplings", Price = 8.60M, KiloCalories = 430 },
                    new () { Name = "Egg Fried Rice", Description = "Wok-tossed with spring onion", Price = 6.90M, KiloCalories = 540 }
                ],
                Address = new () { City = "Shanghai", Street = "Nanjing Road 288", PostalCode = "200001" }
            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "Zaytoon Grill",
                CategoryId = categories["Middle Eastern"],
                Description = "Charcoal grill and mezze counter, with bread baked in a stone oven at the entrance.",
                ContactEmail = "hello@zaytoongrill.iq",
                ContactNumber = "+964770512345",
                HasDelivery = true,
                Dishes =
                [
                    new () { Name = "Lamb Kebab", Description = "Charcoal-grilled skewers, sumac onion", Price = 15.60M, KiloCalories = 780 },
                    new () { Name = "Falafel Wrap", Description = "Herb falafel, tahini, pickles", Price = 7.20M, KiloCalories = 560 },
                    new () { Name = "Hummus", Description = "Chickpea, tahini, olive oil, warm bread", Price = 4.80M, KiloCalories = 290 }
                ],
                Address = new () { City = "Baghdad", Street = "Karrada Street 9", PostalCode = "10001" }
            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "Osteria del Porto",
                CategoryId = categories["Italian"],
                Description = "Seafood osteria on the harbour, buying whatever the morning boats bring in.",
                ContactEmail = "porto@osteria.it",
                ContactNumber = "+390815512339",
                HasDelivery = false,
                Dishes =
                [
                    new () { Name = "Seafood Linguine", Description = "Clams, mussels, prawn, chilli", Price = 17.50M, KiloCalories = 690 },
                    new () { Name = "Caprese Salad", Description = "Buffalo mozzarella, tomato, basil", Price = 8.20M, KiloCalories = 300 }
                ],
                Address = new () { City = "Naples", Street = "Via Partenope 7", PostalCode = "80121" }
            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "Ramen Bar Osaka",
                CategoryId = categories["Japanese"],
                Description = "Counter-only ramen shop simmering pork bone broth for eighteen hours.",
                ContactEmail = "slurp@ramenbar.jp",
                ContactNumber = "+816066512781",
                HasDelivery = true,
                Dishes =
                [
                    new () { Name = "Tonkotsu Ramen", Description = "Pork belly, ajitama egg, black garlic", Price = 12.80M, KiloCalories = 860 },
                    new () { Name = "Gyoza", Description = "Five pan-fried pork dumplings", Price = 6.40M, KiloCalories = 380 }
                ],
                Address = new () { City = "Osaka", Street = "Dotonbori 1-6", PostalCode = "542-0071" }
            },
            new ()
            {
                OwnerId = owner.Id,
                Name = "Cafe de Paris",
                CategoryId = categories["French"],
                Description = "All-day cafe for pastries in the morning and croque monsieur well past midnight.",
                ContactEmail = "salut@cafedeparis.fr",
                ContactNumber = "+330145512190",
                HasDelivery = true,
                Dishes =
                [
                    new () { Name = "Croque Monsieur", Description = "Ham, gruyere, bechamel", Price = 9.90M, KiloCalories = 620 },
                    new () { Name = "Quiche Lorraine", Description = "Smoked bacon, cream, nutmeg", Price = 8.40M, KiloCalories = 540 }
                ],
                Address = new () { City = "Paris", Street = "Rue de Rivoli 112", PostalCode = "75001" }
            }
        ];

        return restaurants;
    }
}
