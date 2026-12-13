using CracanaAndreeaLab7.Data;
using CracanaAndreeaLab7.Models;

namespace CracanaAndreeaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Se executa de fiecare data cand pagina devine vizibila,
    // deci si la revenirea din pagina ListPage.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        collectionView.ItemsSource = await database.SearchShopListsAsync(searchBar.Text ?? string.Empty);
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        collectionView.ItemsSource = await database.SearchShopListsAsync(e.NewTextValue ?? string.Empty);
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        // deselectam elementul, ca aceeasi lista sa poata fi aleasa din nou
        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}