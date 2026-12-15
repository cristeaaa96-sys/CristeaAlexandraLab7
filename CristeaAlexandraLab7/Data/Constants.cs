namespace CristeaAlexandraLab7.Data;

public static class Constants
{
    public const string DatabaseFilename = "ShoppingList.db3";
    public const string RestUrl = "https://localhost:7238/api/ShopLists";
    public const SQLite.SQLiteOpenFlags Flags =
        SQLite.SQLiteOpenFlags.ReadWrite |
        SQLite.SQLiteOpenFlags.Create |
        SQLite.SQLiteOpenFlags.SharedCache;

    public static string DatabasePath =>
        Path.Combine(
            FileSystem.AppDataDirectory,
            DatabaseFilename);
}