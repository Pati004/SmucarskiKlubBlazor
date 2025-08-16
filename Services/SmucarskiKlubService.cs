using System.Net.Http.Json;
using SmucarskiKlubBlazor.Models;

namespace SmucarskiKlubBlazor.Services;

public class SmucarskiKlubService
{
    private readonly HttpClient _httpClient;

    public SmucarskiKlubService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    public async Task<List<Smucar>> GetSmucarjiAsync(string? ime = null, string? priimek = null)
    {
        return await _httpClient.GetFromJsonAsync<List<Smucar>>($"api/smucarji?ime={ime}&priimek={priimek}") ?? new List<Smucar>();
    }

    public async Task<Smucar> CreateSmucarAsync(Smucar smucar)
    {
        var response = await _httpClient.PostAsJsonAsync("api/smucarji", smucar);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Smucar>() ?? throw new Exception("Failed to create skier");
    }

    public async Task UpdateSmucarAsync(int id, Smucar smucar)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/smucarji/{id}", smucar);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteSmucarAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/smucarji/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<Klub>> GetKlubiAsync(string? ime = null)
    {
        return await _httpClient.GetFromJsonAsync<List<Klub>>($"api/klubi?ime={ime}") ?? new List<Klub>();
    }

    public async Task<Klub> CreateKlubAsync(Klub klub)
    {
        var response = await _httpClient.PostAsJsonAsync("api/klubi", klub);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Klub>() ?? throw new Exception("Failed to create klub");
    }

    public async Task UpdateKlubAsync(int id, Klub klub)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/klubi/{id}", klub);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteKlubAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/klubi/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<SmucarVKlubu>> GetSmucarjiVKlubuAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<SmucarVKlubu>>("api/smucarji-v-klubu") ?? new List<SmucarVKlubu>();
    }

    public async Task<SmucarVKlubu> AddSmucarVKlubuAsync(SmucarVKlubu membership)
    {
        var response = await _httpClient.PostAsJsonAsync("api/smucarji-v-klubu", membership);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SmucarVKlubu>() ?? throw new Exception("Failed to create membership");
    }

    public async Task UpdateSmucarVKlubuAsync(int id, SmucarVKlubu membership)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/smucarji-v-klubu/{id}", membership);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteSmucarVKlubuAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/smucarji-v-klubu/{id}");
        response.EnsureSuccessStatusCode();
    }
}