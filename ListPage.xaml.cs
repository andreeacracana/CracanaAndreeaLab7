using SQLite;
using CracanaAndreeaLab7.Data;
using CracanaAndreeaLab7.Models;
using System.Globalization;

namespace CracanaAndreeaLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Primeste parametrii transmisi prin GoToAsync
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete",
                "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        var text = budgetEntry.Text?.Trim() ?? string.Empty;
        if (!(decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var budget) ||
              decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out budget))
            || budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid",
                "Bugetul trebuie să fie un număr pozitiv.", "OK");
            return;
        }
        slist.Budget = budget;
        slist.Date = DateTime.Now;
        try
        {
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            // descrierea trebuie sa fie unica (atributul [Unique])
            await DisplayAlertAsync("Eroare",
                "Există deja o listă cu această descriere.", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        // o lista noua, nesalvata (ID = 0), nu exista inca in baza de date
        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;

            await database.DeleteShopListAsync(slist);
        }

        await Shell.Current.GoToAsync("..");
    }
}