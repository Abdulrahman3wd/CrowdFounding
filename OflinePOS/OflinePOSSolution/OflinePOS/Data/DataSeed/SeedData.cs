using OflinePOS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OflinePOS.Data.DataSeed
{
    public static class SeedData
    {
        public static List<MenuCategory> GetMenuCategories()
        {
            return new List<MenuCategory>
            {
                new MenuCategory { Id = 1, Name = "Beverages", Icon = "drink.png" },
                new MenuCategory { Id = 2, Name = "Snacks", Icon = "snacks.png" },
                new MenuCategory { Id = 3, Name = "Main Course", Icon = "meal.png" },
                new MenuCategory { Id = 4, Name = "Desserts", Icon = "cake.png" },
                new MenuCategory { Id = 5, Name = "Fast Food", Icon = "fast_food.png" },
            };
            
        }

        public static List<Entities.MenuItem> GetMenuItems()
        {
            return new List<Entities.MenuItem>
            {
               new Entities.MenuItem { Id = 1, Name ="biryani", Description ="Aromatic rice with spices", Icon = "biryani.png", Price = 35},
               new Entities.MenuItem { Id = 2, Name ="buns", Description ="Soft and fluffy bread rolls", Icon = "buns.png", Price = 20},
               new Entities.MenuItem { Id = 3, Name ="burger_fries_combo", Description ="Burger served with crispy fries", Icon = "burger_fries_combo.png", Price = 65},
               new Entities.MenuItem { Id = 4, Name ="donut", Description ="Sweet, fried dough treat", Icon = "donut.png", Price = 50},
               new Entities.MenuItem { Id = 5, Name ="chocolate", Description ="Rich and smooth chocolate bar", Icon = "chocolate.png", Price = 15},
               new Entities.MenuItem { Id = 6, Name ="birycocktailani", Description ="Cocktail with biryani flavor", Icon = "cocktail.png", Price = 60},
               new Entities.MenuItem { Id = 7, Name ="coffee", Description ="Freshly brewed hot coffee", Icon = "coffee.png", Price = 15},
               new Entities.MenuItem { Id = 8, Name ="cupcake", Description ="Delicious, frosted cake treat", Icon = "cupcake.png", Price = 30},
               new Entities.MenuItem { Id = 9, Name ="energy_drink", Description ="Boosting drink for energy", Icon = "energy_drink.png", Price = 10},
               new Entities.MenuItem { Id = 10, Name ="fish", Description ="Freshly grilled fish fillet", Icon = "fish.png", Price = 22},
               new Entities.MenuItem { Id = 11, Name ="fish_and_chips", Description ="Crispy fish with fried potatoes", Icon = "fish_and_chips.png", Price = 31},
               new Entities.MenuItem { Id = 12, Name ="french_fries", Description ="Crispy fried potato strips", Icon = "french_fries.png", Price = 13},
               new Entities.MenuItem { Id = 13, Name ="fried_chicken", Description ="Crispy, golden fried chicken", Icon = "fried_chicken.png", Price = 70},
               new Entities.MenuItem { Id = 14, Name ="fried_egg", Description ="Perfectly fried sunny-side egg", Icon = "fried_egg.png", Price = 7},
               new Entities.MenuItem { Id = 15, Name ="fried_rice", Description ="Stir-fried rice with veggies", Icon = "fried_rice.png", Price = 17},
               new Entities.MenuItem { Id = 16, Name ="hamburger", Description ="Juicy beef patty in bun", Icon = "hamburger.png", Price = 55},
               new Entities.MenuItem { Id = 17, Name ="hotdog", Description ="Sausage served in soft bun", Icon = "hotdog.png", Price = 40},
               new Entities.MenuItem { Id = 18, Name ="ice_cream", Description ="Cold and creamy dessert treat", Icon = "ice_cream.png", Price = 10},
               new Entities.MenuItem { Id = 19, Name ="idli_platter", Description ="Soft steamed rice cakes", Icon = "idli_platter.png", Price = 30},
               new Entities.MenuItem { Id = 20, Name ="kimchi_jjiage", Description ="Spicy kimchi stew dish", Icon = "kimchi_jjiage.png", Price = 45},
               new Entities.MenuItem { Id = 21, Name ="laddu", Description ="Sweet flour and sugar balls", Icon = "laddu.png", Price = 20},
               new Entities.MenuItem { Id = 22, Name ="lobster", Description ="Freshly boiled lobster meat", Icon = "lobster.png", Price = 25},
               new Entities.MenuItem { Id = 23, Name ="mango", Description ="Sweet and ripe tropical fruit", Icon = "mango.png", Price = 20},
               new Entities.MenuItem { Id = 24, Name ="masala_dosa", Description ="Crispy crepe with spiced filling", Icon = "masala_dosa.png", Price = 27},
               new Entities.MenuItem { Id = 25, Name ="nachos", Description ="Crispy chips with toppings", Icon = "nachos.png", Price = 33},
               new Entities.MenuItem { Id = 26, Name ="noodles", Description ="Stir-fried noodles with veggies", Icon = "noodles.png", Price = 25},
               new Entities.MenuItem { Id = 27, Name ="orange_juice", Description ="Freshly squeezed orange juice", Icon = "orange_juice.png", Price = 16},
               new Entities.MenuItem { Id = 28, Name ="pancakes", Description ="Fluffy pancakes with syrup", Icon = "pancakes.png", Price = 20},
               new Entities.MenuItem { Id = 29, Name ="pasta", Description ="Pasta with creamy sauce", Icon = "pasta.png", Price = 30},
               new Entities.MenuItem { Id = 30, Name ="pie", Description ="Flaky crust with sweet filling", Icon = "pie.png", Price = 60},
               new Entities.MenuItem { Id = 31, Name ="ramen", Description ="Hot ramen noodles in broth", Icon = "ramen.png", Price = 70},
               new Entities.MenuItem { Id = 32, Name ="pizza", Description ="Cheesy pizza with toppings", Icon = "pizza.png", Price = 80},
               new Entities.MenuItem { Id = 33, Name ="rice", Description ="Steamed white rice dish", Icon = "rice.png", Price = 25},
               new Entities.MenuItem { Id = 34, Name ="roasted_chicken", Description ="Juicy roasted whole chicken", Icon = "roasted_chicken.png", Price = 80},
               new Entities.MenuItem { Id = 35, Name ="salad_bowl", Description ="Mixed greens with dressing", Icon = "salad_bowl.png", Price = 15},
               new Entities.MenuItem { Id = 36, Name ="samosa", Description ="Spicy potato-filled pastry", Icon = "samosa.png", Price = 85},
               new Entities.MenuItem { Id = 37, Name ="sandwich", Description ="Bread filled with fillings", Icon = "sandwich.png", Price = 13},
               new Entities.MenuItem { Id = 38, Name ="soda", Description ="Refreshing fizzy soft drink", Icon = "soda.png", Price = 10},
               new Entities.MenuItem { Id = 39, Name ="soju", Description ="Korean rice liquor drink", Icon = "soju.png", Price = 85},
               new Entities.MenuItem { Id = 40, Name ="spaghetti", Description ="Italian pasta with sauce", Icon = "spaghetti.png", Price = 85},
            };
        }

        public static List<MenuItemCategoryMapping> GetMenuItemCategoryMappings()
        {
            return new List<MenuItemCategoryMapping>
            {

    new MenuItemCategoryMapping { MenuCategoryId = 1, MenuItemId = 1 }, // biryani
    new MenuItemCategoryMapping { MenuCategoryId = 4, MenuItemId = 2 }, // buns
    new MenuItemCategoryMapping { MenuCategoryId = 1, MenuItemId = 3 }, // burger_fries_combo
    new MenuItemCategoryMapping { MenuCategoryId = 4, MenuItemId = 4 }, // donut
    new MenuItemCategoryMapping { MenuCategoryId = 4, MenuItemId = 5 }, // chocolate
   
    new MenuItemCategoryMapping { MenuCategoryId = 4, MenuItemId = 8 }, // cupcake
    new MenuItemCategoryMapping { MenuCategoryId = 1, MenuItemId = 9 }, // energy_drink
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 10 }, // fish
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 11 }, // fish_and_chips
    new MenuItemCategoryMapping { MenuCategoryId = 2, MenuItemId = 12 }, // french_fries
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 13 }, // fried_chicken
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 14 }, // fried_egg

    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 15 }, // fried_rice
    new MenuItemCategoryMapping { MenuCategoryId = 5, MenuItemId = 16 }, // hamburger
    new MenuItemCategoryMapping { MenuCategoryId = 5, MenuItemId = 17 }, // hotdog
    new MenuItemCategoryMapping { MenuCategoryId = 4, MenuItemId = 18 }, // ice_cream
    new MenuItemCategoryMapping { MenuCategoryId = 2, MenuItemId = 19 }, // idli_platter
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 20 }, // kimchi_jjiage
    new MenuItemCategoryMapping { MenuCategoryId = 2, MenuItemId = 21 }, // laddu
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 22 }, // lobster
    new MenuItemCategoryMapping { MenuCategoryId = 1, MenuItemId = 23 }, // mango
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 24 }, // masala_dosa
    new MenuItemCategoryMapping { MenuCategoryId = 4, MenuItemId = 25 }, // nachos
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 26 }, // noodles
    new MenuItemCategoryMapping { MenuCategoryId = 1, MenuItemId = 27 }, // orange_juice
    new MenuItemCategoryMapping { MenuCategoryId = 4, MenuItemId = 28 }, // pancakes
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 29 }, // pasta
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 30 }, // pie

    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 31 }, // ramen
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 32 }, // pizza
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 33 }, // rice
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 34 }, // roasted_chicken
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 35 }, // salad_bowl
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 36 }, // samosa
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 37 }, // sandwich
    new MenuItemCategoryMapping { MenuCategoryId = 1, MenuItemId = 38 }, // soda
    new MenuItemCategoryMapping { MenuCategoryId = 1, MenuItemId = 39 }, // soju
    new MenuItemCategoryMapping { MenuCategoryId = 3, MenuItemId = 40 }, // spaghetti

            };
        }


    }
}
