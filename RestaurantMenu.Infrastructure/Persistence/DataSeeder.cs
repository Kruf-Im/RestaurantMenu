using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Application.Common.Interfaces;
using RestaurantMenu.Domain.Entities;

namespace RestaurantMenu.Infrastructure.Persistence;

public class DataSeeder
{
    private readonly AppDbContext _dbContext;
    public DataSeeder(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _dbContext.Menus.AnyAsync(cancellationToken))
            return;
        var ingredients = CreateIngredients();
        var menus = CreateMenus(ingredients);
        
        _dbContext.Menus.AddRange(menus);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Dictionary<string, Ingredient> CreateIngredients()
    {
        string[] ingredientNames =
        [
            // Kitchen
            "Rice", "Cream cheese", "Cucumber", "Shrimp", "Avocado", "Pasta", "Cabbage", "Potato",
            "Beef", "Sour cream", "Garlic", "Chicken", "Tomato", "Parmesan", "Bread", "Lime",
            "Orange", "Beetroot", "Carrot", "Onion", "Mozzarella", "Ham", "Porcini mushrooms",
            "Olive", "Lettuce", "Egg", "Butter", "Salmon", "Bell pepper", "Dill", "Cream",
            // Bar
            "Rum", "Vodka", "Tequila", "Triple sec", "Mint", "Soda water", "Sugar syrup",
            "Lemon", "Tomato juice", "Milk", "Ice cream", "Strawberry", "Banana", "Chocolate",
            "Coffee", "Black tea", "Ginger", "Honey", "Apple"
        ];
        return ingredientNames.ToDictionary(
            name => name,
            name => new Ingredient()
            {
                Name = name,
                NormalizedName = name.Trim().ToLowerInvariant(),
            });
    }

    private static List<Menu> CreateMenus(Dictionary<string, Ingredient> i)
    {
        return
        [
            new Menu
            {
                Name = "MENU",
                Description = "Kitchen",
                Categories =
                [
                    new Category
                    {
                        Name = "First Course",
                        Dishes =
                        [
                            CreateDish("Borscht", "Traditional beetroot soup served with sour cream and garlic bread",
                                145m, 350, i["Beetroot"], i["Cabbage"], i["Potato"], i["Beef"], i["Carrot"],
                                i["Onion"], i["Sour cream"], i["Garlic"]),
                            CreateDish("Mushroom cream soup", "Creamy porcini mushroom soup with croutons",
                                160m, 300, i["Porcini mushrooms"], i["Potato"], i["Onion"], i["Cream"],
                                i["Butter"], i["Bread"]),
                            CreateDish("Chicken noodle soup", "Light chicken broth with homemade noodles",
                                120m, 350, i["Chicken"], i["Pasta"], i["Carrot"], i["Onion"], i["Dill"])
                        ]
                    },
                    new Category
                    {
                        Name = "Main Course",
                        Dishes =
                        [
                            CreateDish("Beef steak", "Grilled beef steak with garlic butter",
                                420m, 250, i["Beef"], i["Butter"], i["Garlic"]),
                            CreateDish("Shrimp pasta", "Pasta in creamy sauce with shrimp and parmesan",
                                290m, 320, i["Pasta"], i["Shrimp"], i["Cream"], i["Parmesan"], i["Garlic"]),
                            CreateDish("Baked salmon", "Oven-baked salmon fillet with lemon and dill",
                                380m, 220, i["Salmon"], i["Lemon"], i["Dill"], i["Butter"]),
                            CreateDish("Chicken in cream sauce", "Chicken breast with porcini mushroom cream sauce",
                                260m, 300, i["Chicken"], i["Porcini mushrooms"], i["Cream"], i["Onion"])
                        ]
                    },
                    new Category
                    {
                        Name = "Side Dishes",
                        Dishes =
                        [
                            CreateDish("Mashed potatoes", "Creamy mashed potatoes with butter",
                                70m, 200, i["Potato"], i["Butter"], i["Milk"]),
                            CreateDish("Steamed rice", "Fluffy steamed rice",
                                60m, 200, i["Rice"]),
                            CreateDish("Grilled vegetables", "Seasonal vegetables from the grill",
                                95m, 200, i["Bell pepper"], i["Tomato"], i["Onion"], i["Carrot"])
                        ]
                    },
                    new Category
                    {
                        Name = "Appetizers",
                        Dishes =
                        [
                            CreateDish("Bruschetta with tomatoes", "Toasted bread with tomatoes, garlic and olive",
                                110m, 180, i["Bread"], i["Tomato"], i["Garlic"], i["Olive"]),
                            CreateDish("Salmon rolls", "Rice rolls with salmon, cream cheese and cucumber",
                                240m, 220, i["Rice"], i["Salmon"], i["Cream cheese"], i["Cucumber"]),
                            CreateDish("Cheese plate", "Mozzarella and parmesan with olives",
                                210m, 200, i["Mozzarella"], i["Parmesan"], i["Olive"])
                        ]
                    },
                    new Category
                    {
                        Name = "Meat Salads",
                        Dishes =
                        [
                            CreateDish("Caesar with chicken", "Lettuce, grilled chicken, parmesan and croutons",
                                195m, 250, i["Lettuce"], i["Chicken"], i["Parmesan"], i["Bread"], i["Egg"]),
                            CreateDish("Olivier", "Classic salad with ham, potato, egg and vegetables",
                                140m, 220, i["Ham"], i["Potato"], i["Egg"], i["Carrot"], i["Cucumber"])
                        ]
                    },
                    new Category
                    {
                        Name = "Veggie Salads",
                        Dishes =
                        [
                            CreateDish("Greek salad", "Fresh vegetables with mozzarella and olives",
                                160m, 250, i["Tomato"], i["Cucumber"], i["Bell pepper"], i["Onion"],
                                i["Olive"], i["Mozzarella"]),
                            CreateDish("Vegetable salad with sour cream", "Tomatoes, cucumbers, dill and sour cream",
                                110m, 220, i["Tomato"], i["Cucumber"], i["Dill"], i["Sour cream"])
                        ]
                    },
                    new Category
                    {
                        Name = "Seafood Salads",
                        Dishes =
                        [
                            CreateDish("Shrimp and avocado salad", "Shrimp, avocado and lettuce with lime dressing",
                                250m, 230, i["Shrimp"], i["Avocado"], i["Lettuce"], i["Lime"], i["Tomato"]),
                            CreateDish("Salmon salad", "Lightly salted salmon with cucumber and egg",
                                230m, 220, i["Salmon"], i["Cucumber"], i["Egg"], i["Lettuce"], i["Dill"])
                        ]
                    }
                ]
            },
            new Menu
            {
                Name = "BAR MENU",
                Description = "Drinks",
                Categories =
                [
                    new Category
                    {
                        Name = "Alcohol Cocktails",
                        Dishes =
                        [
                            CreateDish("Mojito", "Rum, lime, mint and soda",
                                190m, null, i["Rum"], i["Lime"], i["Mint"], i["Sugar syrup"], i["Soda water"]),
                            CreateDish("Margarita", "Tequila, triple sec and lime",
                                210m, null, i["Tequila"], i["Triple sec"], i["Lime"]),
                            CreateDish("Bloody Mary", "Vodka with tomato juice and lemon",
                                200m, null, i["Vodka"], i["Tomato juice"], i["Lemon"])
                        ]
                    },
                    new Category
                    {
                        Name = "Non-Alcohol Cocktails",
                        Dishes =
                        [
                            CreateDish("Virgin Mojito", "Lime, mint and soda without alcohol",
                                120m, null, i["Lime"], i["Mint"], i["Sugar syrup"], i["Soda water"]),
                            CreateDish("Strawberry lemonade", "Fresh strawberries, lemon and soda",
                                110m, null, i["Strawberry"], i["Lemon"], i["Sugar syrup"], i["Soda water"])
                        ]
                    },
                    new Category
                    {
                        Name = "Milkshakes",
                        Dishes =
                        [
                            CreateDish("Strawberry milkshake", "Milk, ice cream and fresh strawberries",
                                130m, null, i["Milk"], i["Ice cream"], i["Strawberry"]),
                            CreateDish("Banana chocolate milkshake", "Milk, ice cream, banana and chocolate",
                                140m, null, i["Milk"], i["Ice cream"], i["Banana"], i["Chocolate"])
                        ]
                    },
                    new Category
                    {
                        Name = "Hot Drinks",
                        Dishes =
                        [
                            CreateDish("Espresso", "Double shot of espresso", 60m, null, i["Coffee"]),
                            CreateDish("Cappuccino", "Espresso with steamed milk foam", 80m, null, i["Coffee"], i["Milk"]),
                            CreateDish("Ginger tea", "Black tea with ginger, lemon and honey",
                                90m, null, i["Black tea"], i["Ginger"], i["Lemon"], i["Honey"])
                        ]
                    },
                    new Category
                    {
                        Name = "Non-Alcohol Drinks",
                        Dishes =
                        [
                            CreateDish("Fresh orange juice", "Freshly squeezed orange juice", 100m, null, i["Orange"]),
                            CreateDish("Fresh apple juice", "Freshly squeezed apple juice", 95m, null, i["Apple"]),
                            CreateDish("Sparkling water", "0.5 l", 45m, null, i["Soda water"])
                        ]
                    },
                    new Category
                    {
                        Name = "Wine",
                        Dishes =
                        [
                            CreateDish("House red wine", "Dry red, glass 150 ml", 130m, null),
                            CreateDish("House white wine", "Dry white, glass 150 ml", 130m, null)
                        ]
                    },
                    new Category
                    {
                        Name = "Champagne",
                        Dishes =
                        [
                            CreateDish("Prosecco", "Glass 150 ml", 160m, null),
                            CreateDish("Brut", "Bottle 750 ml", 950m, null)
                        ]
                    }
                ]
            }
        ];
    }
    private static Dish CreateDish(string name, string description, decimal price, int? weightGrams,
        params Ingredient[] ingredients)
    {
        return new Dish
        {
            Name = name,
            Description = description,
            Price = price,
            WeightGrams = weightGrams,
            Ingredients = ingredients.ToList()
        };
    }
}