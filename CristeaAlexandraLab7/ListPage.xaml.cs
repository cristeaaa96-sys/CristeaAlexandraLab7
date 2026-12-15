using CristeaAlexandraLab7.Models;
using CristeaAlexandraLab7.Services;

namespace CristeaAlexandraLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly RestService restService;

    public ListPage(RestService restService)
    {
        InitializeComponent();
        this.restService = restService;
    }

    // Primeste lista transmisa prin navigare.
    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value)
            && value is ShopList slist)
        {
            BindingContext = slist;
        }
        else
        {
            BindingContext = new ShopList();
        }
    }

    // Salveaza lista prin REST API.
    async void OnSaveButtonClicked(
        object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync(
                "Date incomplete",
                "Introduceti descrierea listei de cumparaturi.",
                "OK");
            return;
        }

        if (slist.Budget <= 0)
        {
            await DisplayAlertAsync(
                "Buget invalid",
                "Introduceti un buget mai mare decat zero.",
                "OK");
            return;
        }

        if (slist.ID == 0)
        {
            slist.Date = DateTime.Now;
        }

        try
        {
            await restService.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Nu s-a putut salva lista: " + ex.Message,
                "OK");
        }
    }

    // Sterge lista prin REST API.
    async void OnDeleteButtonClicked(
        object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync(
                "Confirmare",
                $"Stergeti lista \"{slist.Description}\"?",
                "Da",
                "Nu");

            if (!confirm)
                return;

            try
            {
                await restService.DeleteShopListAsync(slist);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Eroare",
                    "Nu s-a putut sterge lista: " + ex.Message,
                    "OK");
                return;
            }
        }

        await Shell.Current.GoToAsync("..");
    }
}