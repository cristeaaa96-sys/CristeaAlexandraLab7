using SQLite;
using CristeaAlexandraLab7.Models;

namespace CristeaAlexandraLab7.Data;

public class ShoppingListDatabase
{
    SQLiteAsyncConnection? database;

    // Creeaza conexiunea si tabelul la prima utilizare.
    async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (database is not null)
            return database;

        database = new SQLiteAsyncConnection(
            Constants.DatabasePath, Constants.Flags);

        await database.CreateTableAsync<ShopList>();
        return database;
    }

    // Citeste toate listele, ordonate descrescator dupa data.
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
                       .OrderByDescending(s => s.Date)
                       .ToListAsync();
    }

    // Citeste o singura lista dupa ID.
    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
                       .Where(s => s.ID == id)
                       .FirstOrDefaultAsync();
    }

    // Adauga o lista noua sau actualizeaza una existenta.
    public async Task<int> SaveShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();

        return slist.ID != 0
            ? await db.UpdateAsync(slist)
            : await db.InsertAsync(slist);
    }

    // Sterge o lista din baza de date.
    public async Task<int> DeleteShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();

        return await db.DeleteAsync(slist);
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
                       .Where(s => s.Description.Contains(text))
                       .OrderByDescending(s => s.Date)
                       .ToListAsync();
    }
}