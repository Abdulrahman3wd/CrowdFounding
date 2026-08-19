using OflinePOS.Data.DataSeed;
using OflinePOS.Data.Entities;
using SQLite;
using MenuItems = OflinePOS.Data.Entities.MenuItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OflinePOS.Data.Helpers
{
    public  class DatabaseServices : IAsyncDisposable
    {
        private readonly SQLiteAsyncConnection _connection;
        public DatabaseServices()
        {
            var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "restpos.db3");

            _connection= new SQLiteAsyncConnection(dbPath,
                SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.SharedCache);

        }

        public async Task IntializeDatabaseAsync()
        {
            await _connection.CreateTableAsync<MenuCategory>();
            await _connection.CreateTableAsync<MenuItems>();
            await _connection.CreateTableAsync<MenuItemCategoryMapping>();
            await _connection.CreateTableAsync<Order>();
            await _connection.CreateTableAsync<OrderItem>();

            await SeedDataAsync();

            var menuItems = await GetMenuItemsByCategoryAsync(1);


        }

        private async Task SeedDataAsync()
        {

            var firstCategory = await _connection.Table<MenuCategory>().FirstOrDefaultAsync();

            if (firstCategory != null)
                return; // Databasr already seeded

            

           var categories =  SeedData.GetMenuCategories();
           var menuItem = SeedData.GetMenuItems();
           var mappings = SeedData.GetMenuItemCategoryMappings();

           await _connection.InsertAllAsync(categories);
           await _connection.InsertAllAsync(menuItem);
           await _connection.InsertAllAsync(mappings);



         }

        public async Task<MenuCategory[]> GetMenuCategoriesAsync() =>
            await _connection.Table<MenuCategory>().ToArrayAsync();

        public async Task<MenuItems[]> GetMenuItemsByCategoryAsync(int categoryId)
        {
            var query = @"

                       SELECT menu.* 
                       FROM MenuItem AS menu
                       INNER JOIN MenuItemCategoryMapping AS mapping
                         ON menu.Id = mapping.MenuItemId
                       WHERE mapping.MenuCategoryId = ?

                    ";

            var menuItems = await _connection.QueryAsync<MenuItems>(query,categoryId);
            return [..menuItems];

     
        }


        public async ValueTask DisposeAsync()
        {
            if (_connection is not null)
               await _connection.CloseAsync();

        }
    }
}
