namespace CracanaAndreeaLab7.Data;

public static class Constants
{
    public const string DatabaseFilename = "ShoppingList.db3";

    public const SQLite.SQLiteOpenFlags Flags =
        // deschide baza de date pentru citire si scriere
        SQLite.SQLiteOpenFlags.ReadWrite |
        // creeaza baza de date daca nu exista
        SQLite.SQLiteOpenFlags.Create |
        // permite accesul din mai multe fire de executie
        SQLite.SQLiteOpenFlags.SharedCache;

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}