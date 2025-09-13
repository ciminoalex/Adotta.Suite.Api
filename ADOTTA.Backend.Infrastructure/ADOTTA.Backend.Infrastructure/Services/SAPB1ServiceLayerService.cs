using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.SAP;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace ADOTTA.Backend.Infrastructure.Services;

public class SAPB1ServiceLayerService : ISAPB1ServiceLayerService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private SAPB1SessionDto? _currentSession;

    public SAPB1ServiceLayerService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        ConfigureHttpClient();
    }

    private void ConfigureHttpClient()
    {
        var baseUrl = _configuration["SAPB1:BaseUrl"] ?? "http://localhost:50000/b1s/v1";
        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.Timeout = TimeSpan.FromMilliseconds(_configuration.GetValue<int>("SAPB1:Timeout", 30000));
    }

    public async Task<SAPB1SessionDto> AuthenticateAsync()
    {
        var loginData = new
        {
            CompanyDB = _configuration["SAPB1:CompanyDB"],
            UserName = _configuration["SAPB1:Username"],
            Password = _configuration["SAPB1:Password"]
        };

        var json = JsonSerializer.Serialize(loginData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("/Login", content);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync();
        var sessionData = JsonSerializer.Deserialize<Dictionary<string, object>>(responseContent);

        _currentSession = new SAPB1SessionDto
        {
            SessionId = sessionData?["SessionId"]?.ToString() ?? string.Empty,
            RouteId = sessionData?["RouteId"]?.ToString() ?? string.Empty,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30), // Default session timeout
            CompanyDB = loginData.CompanyDB
        };

        // Set session cookies
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Cookie", $"B1SESSION={_currentSession.SessionId}; ROUTEID={_currentSession.RouteId}");

        return _currentSession;
    }

    public async Task<T> GetAsync<T>(string endpoint, Dictionary<string, string>? queryParams = null)
    {
        await EnsureAuthenticatedAsync();

        var url = endpoint;
        if (queryParams != null && queryParams.Count > 0)
        {
            var queryString = string.Join("&", queryParams.Select(kvp => $"{kvp.Key}={kvp.Value}"));
            url += $"?{queryString}";
        }

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(content) ?? throw new InvalidOperationException("Failed to deserialize response");
    }

    public async Task<T> PostAsync<T>(string endpoint, object data)
    {
        await EnsureAuthenticatedAsync();

        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(endpoint, content);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(responseContent) ?? throw new InvalidOperationException("Failed to deserialize response");
    }

    public async Task<T> PutAsync<T>(string endpoint, object data)
    {
        await EnsureAuthenticatedAsync();

        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PutAsync(endpoint, content);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(responseContent) ?? throw new InvalidOperationException("Failed to deserialize response");
    }

    public async Task<T> PatchAsync<T>(string endpoint, object data)
    {
        await EnsureAuthenticatedAsync();

        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PatchAsync(endpoint, content);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(responseContent) ?? throw new InvalidOperationException("Failed to deserialize response");
    }

    public async Task DeleteAsync(string endpoint)
    {
        await EnsureAuthenticatedAsync();

        var response = await _httpClient.DeleteAsync(endpoint);
        response.EnsureSuccessStatusCode();
    }

    public async Task LogoutAsync()
    {
        if (_currentSession != null)
        {
            try
            {
                await _httpClient.PostAsync("/Logout", null);
            }
            catch
            {
                // Ignore logout errors
            }
            finally
            {
                _currentSession = null;
                _httpClient.DefaultRequestHeaders.Clear();
            }
        }
    }

    private async Task EnsureAuthenticatedAsync()
    {
        if (_currentSession == null || _currentSession.ExpiresAt <= DateTime.UtcNow.AddMinutes(5))
        {
            await AuthenticateAsync();
        }
    }
}
