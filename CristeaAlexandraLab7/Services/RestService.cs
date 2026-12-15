using System.Net.Http.Json;
using CristeaAlexandraLab7.Data;
using CristeaAlexandraLab7.Models;

namespace CristeaAlexandraLab7.Services;

public class RestService
{
    private readonly HttpClient client = new();

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>(
            Constants.RestUrl) ?? new List<ShopList>();
    }
    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return await GetShopListsAsync();
        }

        string url = $"{Constants.RestUrl}/search?text={Uri.EscapeDataString(text)}";

        return await client.GetFromJsonAsync<List<ShopList>>(url)
               ?? new List<ShopList>();
    }

    public async Task SaveShopListAsync(ShopList list)
    {
        HttpResponseMessage response;

        if (list.ID == 0)
        {
            response = await client.PostAsJsonAsync(
                Constants.RestUrl, list);
        }
        else
        {
            response = await client.PutAsJsonAsync(
                $"{Constants.RestUrl}/{list.ID}", list);
        }

        using (response)
        {
            if (response.StatusCode ==
                System.Net.HttpStatusCode.Conflict)
            {
                throw new InvalidOperationException(
                    "Există deja o listă cu această descriere.");
            }

            response.EnsureSuccessStatusCode();
        }
    }

    public async Task DeleteShopListAsync(ShopList list)
    {
        var response = await client.DeleteAsync(
            $"{Constants.RestUrl}/{list.ID}");

        response.EnsureSuccessStatusCode();
    }
}