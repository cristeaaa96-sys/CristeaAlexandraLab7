using CristeaAlexandraLab7.Models;
using CristeaAlexandraLab7.Services;

namespace CristeaAlexandraLab7;

public partial class ListEntryPage : ContentPage
{
    readonly RestService restService;

    public ListEntryPage(RestService restService)
    {
        InitializeComponent();
        this.restService = restService;
    }

    // Se executa de fiecare data cand pagina devine vizibila.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            collectionView.ItemsSource =
                await restService.GetShopListsAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Nu s-au putut incarca listele: " + ex.Message,
                "OK");
        }
    }

    // Deschide pagina pentru adaugarea unei liste noi.
    async void OnShopListAddedClicked(
        object? sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    // Deschide lista selectata pentru modificare.
    async void OnSelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault()
            is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = slist
            });
    }

    async void OnSearchTextChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        string text = e.NewTextValue ?? string.Empty;

        try
        {
            collectionView.ItemsSource =
                await restService.SearchShopListsAsync(text);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Nu s-a putut efectua cautarea: " + ex.Message,
                "OK");
        }
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        try
        {
            string text = searchBar.Text ?? string.Empty;

            collectionView.ItemsSource =
                await restService.SearchShopListsAsync(text);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Nu s-au putut actualiza listele: " + ex.Message,
                "OK");
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }
    private void OnRefreshButtonClicked(object sender, EventArgs e)
    {
        refreshView.IsRefreshing = true;
        OnRefreshing(sender, e);
    }

}